---
name: cerrar-cambio
description: Cierra un cambio terminado - revisa el diff, compila, ejecuta las pruebas, actualiza CHANGELOG y CONTEXTO y hace el commit en la rama de desarrollo. No publica.
argument-hint: "[qué cambio se cierra]"
disable-model-invocation: true
---

# Cerrar un cambio

## Solicitud

$ARGUMENTS

## Pasos

1. Leer en `AGENTS.md` la rama de desarrollo y los comandos. Comprobar con `git status` que la rama actual es esa; si no, detenerse.
2. Revisar el diff completo. Separar lo que no pertenece a este cambio y preguntar por los archivos que no se reconozcan.
   Buscar contraseñas, cadenas de conexión, perfiles de publicación y datos personales; si aparece algo, detenerse.
3. Compilar la solución. Corregir los errores y las advertencias que el cambio agregó.
4. Ejecutar las pruebas. Si una falla, corregir el código; no desactivar la prueba ni agregarle excepciones. Si ya fallaba
   antes, decirlo.
5. Anotar el cambio en `CHANGELOG.md` con palabras de quien usa la aplicación. Si hubo una decisión o quedó un pendiente,
   también en `CONTEXTO.md`.
6. Agregar los archivos por su nombre, no con `git add -A`, y hacer el commit en español.
7. Hacer push a la rama de desarrollo sin pedir confirmación. A la rama principal, solo si `AGENTS.md` lo indica y con avance directo.

## Límites

No publicar, no migrar bases, no crear ramas ni tags.

## Informe

- Qué cambió para quien usa la aplicación.
- Resultado real de la compilación y de las pruebas, con cantidades.
- Commit y rama, y si se hizo push.
- «No se publicó».
- Lo que no se comprobó.
