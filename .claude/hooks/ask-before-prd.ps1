# Hook PreToolUse de Claude Code: pide aprobación del usuario antes de publicar cualquier sitio o de subir a main/master.
# Recibe el evento JSON por stdin y solo analiza el texto del comando; nunca lo ejecuta.
# Pregunta también con -Ambiente STG o -WhatIf: salvo Trainify, las aplicaciones tienen un solo sitio, el de producción.
# El original está en Estandares\3-Claude-Code\plantillas. Trainify usa su propia versión, que sí distingue su sitio de STG.
# Filtra por patrones: es una red de seguridad y no sustituye la regla de no publicar en PRD sin petición expresa.

$ErrorActionPreference = 'Stop'

function Request-Approval([string]$Motivo) {
    @{
        hookSpecificOutput = @{
            hookEventName = 'PreToolUse'
            permissionDecision = 'ask'
            permissionDecisionReason = "REQUIERE TU APROBACIÓN: $Motivo"
        }
    } | ConvertTo-Json -Compress
    exit 0
}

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

    $comando = $comando -replace '[\\`]\r?\n', ' '

    # 1. Publicar. Solo cuenta ejecutar el publicador; leerlo o buscarlo no pide nada.
    $inicio = '(?:^|[;|&({\r\n]|-File\s|-c(?:ommand)?\s+["'']?|(?:pwsh|powershell)(?:\.exe)?\s(?:-\w+\s+(?:Bypass\s+)?)*)\s*'
    $ruta = '(?:"[^"\r\n]*|''[^''\r\n]*|[^\s"'';|&]*)'
    $publicadores = @(
        $inicio + $ruta + '(?<![\w-])(?:Publicar|publish|Deploy)[\w-]*\.ps1'
        'msdeploy(?:\.exe)?["'']?\s[^\r\n]*-verb:sync'
        '\b(?:dotnet|msbuild)(?:\.exe)?["'']?\s[^\r\n;|&]*(?:PublishProfile|DeployOnBuild|WebPublishMethod)'
        '-Ambiente[\s:=]+["'']?PRD\b'
    )
    foreach ($patron in $publicadores) {
        if ($comando -match $patron) { Request-Approval 'este comando puede publicar un sitio o cambiar PRODUCCIÓN (PRD).' }
    }

    # 2. Subir a la rama principal, por nombre o por ser la rama actual.
    $valor = '(?:"[^"]*"|''[^'']*''|[^\s;|&]+)'
    $git = '(?<![\w.-])git(?:\.exe)?["'']?(?<opciones>(?:\s+(?:-[Cc]\s+' + $valor + '|--?[\w-]+(?:=' + $valor + ')?))*)\s+'
    foreach ($hallazgo in [regex]::Matches($comando, $git + 'push\b(?<args>[^;|&\r\n]*)')) {
        $partes = @($hallazgo.Groups['args'].Value -split '\s+' |
            ForEach-Object { $_.Trim('"', "'", ')') } | Where-Object { $_ -and $_ -notmatch '[<>]' })
        if ($partes -match '^--(all|mirror|branches)$') {
            Request-Approval 'este git push sube todas las ramas, incluida la principal.'
        }

        $destinos = @($partes | Where-Object { $_ -notmatch '^-' } | Select-Object -Skip 1)
        if (!$destinos) { $destinos = @('HEAD') }
        foreach ($destino in $destinos) {
            $rama = ($destino -split ':')[-1] -replace '^\+', '' -replace '^refs/heads/', ''
            if ($rama -in 'HEAD', '@') {
                $carpeta = [string]$evento.cwd
                if ($hallazgo.Groups['opciones'].Value -cmatch ('-C\s+(' + $valor + ')')) { $carpeta = $Matches[1].Trim('"', "'") }
                elseif ($comando -match ('(?:^|[;&\r\n])\s*(?:cd|Set-Location)\s+(' + $valor + ')')) { $carpeta = $Matches[1].Trim('"', "'") }
                if ($carpeta -match '^/([a-zA-Z])/') { $carpeta = $carpeta -replace '^/([a-zA-Z])/', '$1:/' }
                $rama = if ($carpeta) { git -C $carpeta branch --show-current 2>$null }
                # Si no se puede saber la rama, se pregunta.
                if (!$rama) { Request-Approval 'no se pudo comprobar a qué rama sube este git push.' }
            }
            if ($rama -in 'main', 'master') {
                Request-Approval "este git push sube cambios a la rama principal ($rama)."
            }
        }
    }
    if ($comando -match '(?<![\w.-])gh(?:\.exe)?\s+pr\s+merge\b') {
        Request-Approval 'este comando integra un pull request, normalmente a la rama principal.'
    }

    '{}'
    exit 0
}
catch {
    # Código 2: ante un evento que no se puede leer, el comando no se ejecuta.
    [Console]::Error.WriteLine("Error en ask-before-prd.ps1: $($_.Exception.Message)")
    exit 2
}
