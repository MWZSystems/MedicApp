---
paths:
  - "**/Views/**"
  - "**/wwwroot/js/**"
  - "**/wwwroot/css/**"
---

# Reglas de pantallas

Punto de partida para una aplicación nueva. En una que ya existe, manda lo que diga su `AGENTS.md`.

## Botones

- El color dice la acción: azul guardar, agregar o enviar; verde aprobar, activar o exportar a Excel; celeste ayuda y ver;
  amarillo editar; rojo borrar, quitar, cancelar o desactivar; gris volver. «Aceptar» nunca va en rojo.
- Texto oscuro sobre amarillo y celeste; blanco sobre los demás. Contraste mínimo 4.5 a 1.
- Todo botón con texto lleva un icono que represente su acción.
- Con más de tres botones en una fila, o más de uno por renglón de tabla, se agrupan en un menú ⋮.

## Formularios

- Agregar y editar van en su propio formulario; la tabla solo lista.
- Una lista sin dato asignado aparece vacía («Selecciona…») y con `required` si es necesaria. El servidor tampoco supone el
  primer elemento.
- Cada ventana que captura datos tiene al pie, a la derecha, su botón «Guardar …», que dice qué guarda.

## Tablas y listas

- Toda tabla tiene buscador; un listado paginado busca en el servidor.
- Se muestra solo lo activo. Lo inactivo se ve con un selector aparte y tiene «Activar».

## Borrar y desactivar

- «Borrar» es permanente y su confirmación lo dice. «Desactivar» conserva el registro y se revierte con «Activar».
- Si el registro está en uso, se avisa cuántos lo usan y no se borra.

## Siempre

- El permiso se valida en el servidor, además de ocultar el botón.
- Textos cortos y sin tecnicismos. Sin flechas de texto decorativas.
- Reutilizar `MWZSystem.Ui` y lo que ya tenga el proyecto antes de crear una pieza.
- Revisar en escritorio y a 375 px: nada cortado, sin desplazamiento lateral y sin errores en la consola.
