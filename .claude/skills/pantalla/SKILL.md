---
name: pantalla
description: Crea o cambia una pantalla MVC (vista Razor, formulario, listado, botón, campo o estilo) siguiendo las reglas del proyecto, con prueba y revisión visual. Úsala cuando el usuario pida un cambio visual o una pantalla nueva.
argument-hint: "[qué pantalla y qué cambio]"
---

# Pantalla

## Solicitud

$ARGUMENTS

Si falta un dato de negocio (quién la ve, qué campos son obligatorios), preguntar antes de escribir código.

## 1. Entender

1. Leer `AGENTS.md` y `.claude/rules/pantallas.md`.
2. Buscar en `CONTEXTO.md` lo ya decidido sobre esa pantalla.
3. Abrir la vista, su controlador y su prueba. Si es nueva, buscar la más parecida y usarla como modelo.
4. Explicar qué cambia y en qué archivos. Si es una pantalla nueva o cambia un flujo, esperar el visto bueno.

## 2. Hacer

- Reutilizar vistas parciales, estilos y scripts existentes. No agregar librerías.
- Validar permiso y datos en el servidor.
- Una pantalla nueva lleva también su permiso y su opción de menú.
- Agregar o ajustar la prueba del comportamiento nuevo.
- Si hace falta cambiar la base, detenerse y explicarlo.

## 3. Comprobar

1. Compilar y ejecutar las pruebas.
2. Ver la pantalla en local, con LocalDB y datos ficticios; nunca con STG ni PRD. Antes de iniciar la aplicación, comprobar a
   qué base se conecta.
3. Revisar en escritorio y a 375 px: botones, listas vacías, mensajes de error y consola sin errores.
4. Si no se pudo ver, decirlo. Las pruebas no sustituyen verla.

## 4. Entregar

Informar qué cambió, qué se comprobó y qué falta. El commit se hace con `cerrar-cambio`.
