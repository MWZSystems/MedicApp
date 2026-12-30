# Hook PreToolUse de Claude Code: rechaza comandos Git que pierden trabajo o reescriben el historial.
# Recibe el evento JSON por stdin y solo analiza el texto del comando; nunca lo ejecuta.
# Filtra por patrones: es una red de seguridad y no sustituye las reglas de AGENTS.md.

$ErrorActionPreference = 'Stop'

try {
    [Console]::InputEncoding = [Text.UTF8Encoding]::new($false)
    [Console]::OutputEncoding = [Text.UTF8Encoding]::new($false)

    $evento = [Console]::In.ReadToEnd() | ConvertFrom-Json
    if ($evento.tool_name -notin 'Bash', 'PowerShell') {
        '{}'
        exit 0
    }

    $comando = [string]$evento.tool_input.command
    if ([string]::IsNullOrWhiteSpace($comando)) {
        throw 'El evento no trae tool_input.command.'
    }

    # Una línea continuada con \ o ` es el mismo comando.
    $comando = $comando -replace '[\\`]\r?\n', ' '

    # «git» o «git.exe», con ruta y opciones globales opcionales (-C ruta, -c clave=valor, --no-pager).
    $valor = '(?:"[^"]*"|''[^'']*''|[^\s;|&]+)'
    $git = '(?<![\w.-])git(?:\.exe)?["'']?(?:\s+(?:-[Cc]\s+' + $valor + '|--?[\w-]+(?:=' + $valor + ')?))*\s+'
    # Argumentos del mismo comando: termina en ; | & o salto de línea, salvo entre comillas.
    $argumentos = '(?:"[^"]*"|''[^'']*''|[^;|&\r\n"''])*?'

    $reglas = @(
        @{
            Patron = $git + 'reset\b' + $argumentos + '\s--hard\b'
            Motivo = 'git reset --hard borra cambios sin guardar.'
        }
        @{
            Patron = $git + 'clean\b' + $argumentos + '\s(?:--force\b|-[a-zA-Z]*f)'
            Motivo = 'git clean -f borra archivos que Git todavía no controla.'
        }
        @{
            Patron = $git + 'push\b' + $argumentos + '\s(?:--force|-[a-zA-Z]*f|["'']?\+[\w/])'
            Motivo = 'git push forzado reescribe el historial del repositorio remoto.'
        }
    )

    foreach ($regla in $reglas) {
        if ($comando -cmatch $regla.Patron) {
            @{
                hookSpecificOutput = @{
                    hookEventName = 'PreToolUse'
                    permissionDecision = 'deny'
                    permissionDecisionReason = "Bloqueado por el estándar de MWZSystem: $($regla.Motivo) " +
                        'No buscar otra forma de ejecutarlo; explicar al usuario qué se necesita y por qué.'
                }
            } | ConvertTo-Json -Compress
            exit 0
        }
    }

    '{}'
    exit 0
}
catch {
    # Código 2: ante un evento que no se puede leer, el comando no se ejecuta.
    [Console]::Error.WriteLine("Error en block-destructive-git.ps1: $($_.Exception.Message)")
    exit 2
}
