# Trabajo en MedicApp

## Publicar: solo con petición expresa del usuario
Instrucción del usuario, 2026-12-29. Sustituye a toda indicación anterior de este archivo de publicar al cerrar un cambio.
- No publicar hasta que el usuario lo pida expresamente. Una autorización vale solo para esa vez, y no incluye migraciones ni cambios de datos.
- MedicApp tiene un solo sitio, `mwzsystems-001-site9`. Instrucción del usuario, 2026-12-30: se publica ahí con la base STG (antes era el sitio de producción).
- Base compartida de trabajo: STG, `sql1001.site4now.net` / `db_acaa35_trainifystg2`. No apuntar a la base de PRD (`db_acaa35_trainify`).
- El publicador compara `Publish:Ambiente` con la base de la conexión y, si es la de PRD, exige además `-AprobadoPRD`. No quitar esas comprobaciones ni ponerles un valor por omisión.
- `.claude/hooks/ask-before-prd.ps1` pide aprobación antes de publicar o de subir a `main`, y `.claude/hooks/block-destructive-git.ps1` rechaza los comandos de Git que pierden trabajo. No desactivarlos ni buscar otra forma de hacerlo.

## Reglas generales
- Instrucción permanente del usuario, 30 de octubre de 2026: al cerrar cambios hacer commit y push de MedicApp, sin volver a pedir confirmación; publicar solo con petición expresa. Verificar cada paso e informar el resultado real.
- Repositorio propio: https://github.com/MWZSystems/MedicApp. Conservar el trabajo remoto y local; no forzar ni sobrescribir historiales ajenos.
- Publicar exclusivamente MedicApp en su sitio site9 con `scripts/Publicar-MedicApp.ps1`; comprobar la raíz, /Account/Login y /health. No usar los sitios de WFMCore o Trainify.
- No guardar conexiones, contraseñas, perfiles privados, claves de sesión, datos ni respaldos en Git o en assets de Releases.
- Instrucción permanente del usuario, 1 de noviembre de 2026: MedicApp sigue en desarrollo y permanece en v1.0.0. Mantener Version en 1.0.0 y acumular los cambios de desarrollo sin incrementar versiones ni crear tags, ramas o Releases por cada cambio. Continuar commit y push. Solo cambiar la versión o crear otra entrega cuando el usuario lo solicite. Los commits identifican cada actualización; las entregas ya publicadas quedan como historial, sin reescribir tags ni borrar assets.
- Ejecutar compilación y pruebas pertinentes antes de publicar. Documentar con claridad lo que está implementado, verificado y pendiente.
- No modificar ni publicar WFMCore o Trainify como efecto implícito de cambios de MedicApp. El contrato laboral está preparado; su integración efectiva requiere cambios coordinados y probados en WFMCore.
- Publicar no autoriza por sí solo restauraciones, borrados, restablecimientos de cuentas ni migraciones destructivas de la base compartida.

- Conexión del sitio, 10 de noviembre de 2026: por instrucción del usuario, Claude separó la conexión del sitio (`ConnectionStrings:WorkforceSite`) de la de despliegue, con Codex detenido. Cuando exista la conexión del sitio, el sitio nunca debe recibir la de despliegue; migraciones, catálogo y datos DEMO siguen con la de despliegue desde este equipo. El usuario SQL de cada sitio se crea en el panel de SmarterASP y recibe sus roles con `database/seguridad/RolesPorAplicacion.sql` de Trainify (`USUARIOS_SQL_POR_APLICACION.md`).

## Rama de desarrollo — Releases/v1.0.0
Instrucción del usuario, 2026-11-10: `main` es la rama principal. Todas las aplicaciones siguen en desarrollo en la versión 1.0.0 y todavía no se libera ninguna, así que:
- Cada cambio se hace primero en `Releases/v1.0.0`: commit y push.
- Después se lleva el mismo commit a `main` y se hace push. Solo avance directo (`git push origin Releases/v1.0.0:main`), sin forzar; si no es avance directo, detenerse y avisar.
- Cuando el usuario indique que la versión salió a producción, las versiones nuevas tendrán su propia rama `Releases/vX.Y.Z`.
- No crear ramas ni tags de otras versiones ni borrar los existentes sin que el usuario lo pida.

## Commit y push sin pedir confirmación

Instrucción del usuario, 2026-12-30, para todas las aplicaciones.

- Al cerrar un cambio con sus pruebas correctas: commit y push a la rama de desarrollo, sin preguntar. A la rama principal, solo con avance directo; si no lo es, detenerse y avisar.
- La cuenta de GitHub es `MWZSystems`. En cada equipo se indica una vez, para que no aparezca la ventana de elegir cuenta: `git config --local credential.https://github.com.username MWZSystems`.
- Esto no autoriza publicar sitios, migrar o cambiar bases, `push --force` ni comandos que pierdan trabajo.
