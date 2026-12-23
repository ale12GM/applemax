# DEC-021 — Eliminar código interno de equipos

- **Estado:** Aceptada
- **Fecha:** 2026-12-22
- **Aprobada por:** dueño (revisión del prototipo y diagrama ER)
- **Modifica:** [DEC-017](DEC-017-datos-privados.md) (mantiene `imei` como único dato privado opcional del equipo)

## Contexto
Durante la revisión del prototipo y del diagrama ER, el dueño decidió simplificar la gestión de equipos y no usar códigos internos (`MS-015`, etc.).

## Decisión
Se **elimina** la columna `codigo_interno` de la tabla `equipos` (junto con su índice único parcial), de los DTOs del panel, del formulario Agregar/Editar, de la lista de equipos en el panel y de las reglas de validación.

`imei` se mantiene como **opcional y privado** (solo en el formulario del panel; nunca en la API pública ni en el HTML público).

## Consecuencias
- `equipos` pasa a tener 13 columnas en lugar de 14.
- Las pruebas de privacidad en `/api/publico/*` validan que nunca se exponga `imei` (ni equipos con estado `vendido`).
- El conflicto `409` en `POST`/`PUT` de equipos por código repetido ya no aplica (solo queda `409` al intentar eliminar un modelo con equipos asociados).
