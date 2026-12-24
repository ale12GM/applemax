# DEC-004 — Base de datos PostgreSQL 17

- **Estado:** Aceptada ([P-15](../07-pendientes/pendientes.md#p-15) cerrado: PostgreSQL 17 si está disponible; si no, versión compatible con Npgsql)
- **Fecha:** 2026-12-09
- **Aprobada por:** dueño (contexto v5)

## Contexto
Los datos son relacionales y pequeños: equipos, fotos, modelos, tienda y un usuario.

## Decisión
**PostgreSQL 17** (o la versión que ofrezca el hosting). En desarrollo, el PostgreSQL 17.4 ya instalado en la PC del dueño.

## Razón / detalle
- Relacional, robusto, gratuito y disponible en casi todos los hostings (Render incluido).
- Proveedor Npgsql maduro para EF Core.
- El dueño ya lo tiene instalado y funcionando.

## Alternativas descartadas
- **SQLite:** muy simple, pero mala opción en contenedores sin disco persistente.
- **SQL Server:** sin planes gratuitos razonables fuera de Azure.
- **MongoDB / documentos:** sin ventaja para datos tan estructurados.

## Consecuencias
- Respaldos según lo que ofrezca el hosting (a revisar al pasar a producción).
