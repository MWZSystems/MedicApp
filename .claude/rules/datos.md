---
paths:
  - "**/Data/**"
  - "**/Migrations/**"
  - "**/database/**"
  - "**/Database/**"
  - "**/*.sql"
---

# Reglas de datos

- Respetar el estilo de nombres que ya tiene la base (`CT_`, `SY_`, `SC_`… o esquemas). No mezclar ni renombrar.
- No generar ni aplicar una migración sin que el usuario lo pida. Una ya aplicada no se edita.
- Cambios aditivos, que se puedan volver a ejecutar y con nota de cómo revertirlos.
- Orden: LocalDB, STG y PRD. STG y PRD necesitan autorización expresa, una por una.
- Sin `SELECT *`, `NOLOCK`, `GETDATE()` para guardar ni SQL concatenado. `INSERT` con su lista de columnas.
- Filtros por rango (`>=` y `<`), sin funciones sobre la columna filtrada.
- Lecturas con `AsNoTracking()` o `Select`. `RowVersion` donde dos personas puedan editar lo mismo.
- Fechas guardadas en UTC. Lo desconocido es `NULL`.
- T-SQL que cambia datos: `SET XACT_ABORT ON`, `TRY…CATCH` y `THROW`.
