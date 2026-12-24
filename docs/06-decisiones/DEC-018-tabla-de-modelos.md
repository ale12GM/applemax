# DEC-018 — Tabla de modelos editable desde iPhone 11

- **Estado:** Aceptada ([P-18](../07-pendientes/pendientes.md#p-18) cerrado: lista inicial aprobada)
- **Fecha:** 2026-12-10
- **Aprobada por:** dueño, 2026-12-10

## Contexto
El contexto v5 marcaba como pendiente la "lista predefinida de modelos". Apple lanza modelos nuevos cada año.

## Decisión
Los modelos viven en la tabla **`modelos`**, cargada con datos iniciales **desde el iPhone 11** (incluye mini, Plus, Pro, Pro Max, SE, "e" y Air). El vendedor puede **agregar, renombrar, ordenar y desactivar** modelos desde el panel. Un modelo con equipos no se elimina, solo se desactiva.

## Razón / detalle
- Elegir de una lista evita errores de escritura ("iphone 15pro") y permite chips y filtros consistentes.
- Editable: cuando salga un iPhone nuevo, el vendedor lo agrega sin pedir cambios de código.
- Desde el iPhone 11: modelos más antiguos casi no se venden.

## Alternativas descartadas
- **Lista fija en el código:** cada modelo nuevo requeriría un despliegue.
- **Texto libre:** errores de escritura y filtros inconsistentes.

## Consecuencias
- Pantalla extra en el panel ([RF-22](../01-producto/requisitos-funcionales.md)).
- Lista inicial en [modelo-de-datos.md](../04-backend/modelo-de-datos.md#4-datos-iniciales-migraciones).
