# DEC-022 — Render para el backend en reemplazo de Railway

- **Estado:** Aceptada
- **Fecha:** 2026-12-22
- **Aprobada por:** dueño (cierre de P-01)
- **Reemplaza:** [DEC-009](DEC-009-railway-etapa-inicial.md)

## Contexto
El backend .NET 10 y PostgreSQL necesitan hosting económico para la etapa inicial y producción. Tras revisar opciones al cerrar [P-01](../07-pendientes/pendientes.md#p-01), el dueño eligió **Render**.

## Decisión
Alojar el backend (.NET 10 con `Dockerfile` desde `backend/`) en **Render**.

## Consideraciones
- En el plan gratis de Render el servicio web **se duerme** tras inactividad (la primera visita puede tardar unos segundos).
- En Render, la base **PostgreSQL gratis** tiene expiración temporal (30 días en plan gratuito); evaluar un plan pago de Render o un PostgreSQL gestionado persistente al publicar en producción.
- El `Dockerfile` conserva la portabilidad para cambiar de proveedor si hiciera falta.
