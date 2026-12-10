# DEC-017 — IMEI y código interno privados

- **Estado:** Aceptada
- **Fecha:** 2026-12-09
- **Aprobada por:** dueño (contexto v5)

## Contexto
El vendedor necesita identificar equipos parecidos (código interno, ej. `MS-015`) y registrar el IMEI. Publicar el IMEI permitiría clonarlo o hacer reportes fraudulentos.

## Decisión
`codigo_interno` e `imei` son **opcionales y privados**: solo se ven en el panel (el IMEI solo en el formulario de agregar/editar). **Nunca** salen en la API pública ni en el HTML público.

## Razón / detalle
- Protege al vendedor y al futuro comprador.
- DTOs públicos **sin** esas propiedades (no basta con dejarlas en `null`) y una **prueba automática** que lo verifica.

## Alternativas descartadas
- **Mostrar el IMEI parcialmente al cliente:** no lo pidió el dueño; se puede proponer en el futuro.

## Consecuencias
- Dos familias de DTOs (`*PublicoDto` / `*PanelDto`).
- Regla incluida en todos los `AGENTS.md`.
