# DEC-016 — Precios solo en USD

- **Estado:** Reemplazada por [DEC-020](DEC-020-personalizacion-moneda-whatsapp-filtros.md)
- **Fecha:** 2026-12-09
- **Aprobada por:** dueño (contexto v5)

## Contexto
La tienda fija los precios de los iPhones en dólares.

## Decisión
Un único precio por equipo, en **USD**, mostrado como `{precio} USD`.

## Razón / detalle
- Así trabaja la tienda; evita mantener tipos de cambio.
- Simplifica el modelo de datos (`precio_usd`) y los filtros.

## Alternativas descartadas
- **Moneda local o doble precio:** requiere actualizar un tipo de cambio; fuera de alcance.

## Consecuencias
- Si en el futuro se quiere mostrar moneda local, será una decisión nueva.
