# DEC-014 — Pruebas de integración con PostgreSQL local

- **Estado:** Aceptada ([P-05](../07-pendientes/pendientes.md#p-05) cerrado: se mantiene PostgreSQL local sin Docker)
- **Fecha:** 2026-12-10
- **Aprobada por:** dueño, 2026-12-10

## Contexto
El contexto v5 planteaba xUnit + **Testcontainers**, que necesita Docker. En la PC del dueño no hay Docker, pero sí PostgreSQL 17 siempre en ejecución.

## Decisión
Las pruebas de integración del backend usan una base dedicada **`manzana_shop_pruebas`** en el PostgreSQL local, que se recrea en cada ejecución. No se usa `docker-compose` en desarrollo.

## Razón / detalle
- Prueba contra PostgreSQL real (mismo motor que producción), no contra una base en memoria.
- Sin instalar Docker.
- Suficiente para un único desarrollador.

## Alternativas descartadas
- **Instalar Docker Desktop + Testcontainers:** más aislado, pero instalación extra; queda para más adelante.
- **Base en memoria / SQLite:** comportamiento distinto a PostgreSQL.

## Consecuencias
- Las pruebas dependen de que PostgreSQL local esté corriendo.
- En CI (si se agrega) se usará un servicio PostgreSQL del propio CI.
