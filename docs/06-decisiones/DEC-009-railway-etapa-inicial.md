# DEC-009 — Railway para backend y base de datos en la etapa inicial

- **Estado:** Aceptada (para la etapa inicial; producción definitiva ⚠️ [P-01](../07-pendientes/pendientes.md#p-01))
- **Fecha:** 2026-12-10
- **Aprobada por:** dueño, 2026-12-10

## Contexto
El backend .NET y PostgreSQL necesitan hosting. El contexto v5 lo dejaba pendiente con Railway como propuesta.

## Decisión
Usar **Railway por el momento** para la API (desde el Dockerfile de `backend/`) y PostgreSQL. Al pasar a producción se evaluará otra plataforma o un plan pago.

## Razón / detalle
- Despliega desde el repositorio con Dockerfile, sin Docker local.
- PostgreSQL gestionado en el mismo proyecto.
- Costo bajo: plan gratis para empezar; Hobby USD 5 al mes.
- El Dockerfile mantiene la portabilidad si se cambia de plataforma.

## Alternativas descartadas (por ahora)
- **Render, Fly.io, Azure App Service:** viables; se evaluarán al decidir el hosting de producción.

## Consecuencias
- En el plan gratis el servicio **se duerme** sin tráfico: la primera visita puede tardar varios segundos.
- Crédito gratis limitado: vigilar el consumo.
