---
name: migracion
description: Prepara un cambio de base de datos (migración de EF Core o script SQL), lo revisa y lo prueba en LocalDB. No lo aplica en STG ni en PRD.
argument-hint: "[qué debe cambiar en la base]"
disable-model-invocation: true
---

# Cambio de base de datos

## Solicitud

$ARGUMENTS

## 1. Antes de escribir

1. Leer `AGENTS.md` y `.claude/rules/datos.md`: herramienta de cambios, estilo de nombres y dueño del esquema.
2. Si el esquema es de otra aplicación, detenerse: el cambio se coordina ahí.
3. Leer las entidades y tablas afectadas y buscar quién más las usa.
4. Explicar el cambio, a qué datos existentes afecta y cómo se revierte. Esperar el visto bueno.

## 2. Preparar

- Cambio aditivo. Quitar o renombrar se hace en dos entregas: primero agregar y mover, después quitar.
- Una columna obligatoria nueva necesita valor para los registros que ya existen.
- No editar migraciones anteriores. Revisar el archivo generado: que no traiga cambios ajenos ni borre datos.
- Generar también el script SQL para revisarlo.

## 3. Probar solo en LocalDB

1. Comprobar que el destino es `(localdb)` antes de ejecutar.
2. Aplicar sobre una base con el esquema anterior y datos ficticios, incluidos valores nulos y repetidos.
3. Comprobar que los datos siguen ahí, ejecutar las pruebas y probar la reversión.

## 4. Entregar

Archivos, resultado real de la prueba, permisos SQL que necesita el sitio y pasos para STG y PRD. Terminar diciendo que **no se
aplicó en STG ni en PRD**: cada uno necesita su autorización.
