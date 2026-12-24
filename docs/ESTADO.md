# Estado del proyecto — Manzana Shop

> Última actualización: 2026-12-24 · Rama actual: `feature/backend-base` · Fase: **1 — Backend (Parte 1 de 3)**

Archivo de memoria rápida del proyecto. Leer al inicio de cada sesión y actualizar al cerrar cada tarea (ver [AGENTS.md](../AGENTS.md)). Mantener corto (< 80 líneas): dejar solo el estado actual y las últimas tareas.

## Estado actual

- **Código implementado:** Backend **Parte 1** completada en `feature/backend-base` (`ManzanaShop.slnx`, `ManzanaShop.Api`, `ManzanaShop.Api.Pruebas`, `Dockerfile`, EF Core + migración `EsquemaInicial` + semilla de tienda/modelos/usuario, JWT en cookie `HttpOnly`, bloqueo 5 intentos/3 min, CSRF, filtro `403` por cambio obligatorio, `PUT /api/panel/cuenta`, `generar-hash`, Scalar en dev y `contratos/openapi.json` autogenerado). Validado con **0 advertencias / 0 errores** (`Microsoft.Bcl.Cryptography` actualizado a `11.0.1`) y **19/19 pruebas pasadas** contra `manzana_shop_pruebas` local (`localhost:5433`). Frontend aún sin código.
- **Documentación y diseño:** base completa y aprobada (`DEC-001` a `DEC-022`).
- **Pendientes:** solo **1 abierto** en [pendientes.md](07-pendientes/pendientes.md) (`P-03`: probar fotos HEIC reales cuando exista código).

## Próximos pasos

1. Hacer `git push` de `feature/backend-base` y fusionarla en `develop`.
2. Abrir `feature/backend-panel` para **Backend Parte 2** (Tienda, Modelos y Equipos del panel).

## Bloqueos / pendientes clave

- Lista completa en [docs/07-pendientes/pendientes.md](07-pendientes/pendientes.md).
- Abiertos: solo `P-03` (probar fotos HEIC reales en la Fase de fotos).
- No implementar ningún punto marcado con ⚠️ sin autorización explícita del dueño.

## Registro reciente

| Fecha | Commit / estado | Resumen |
|---|---|---|
| 2026-12-24 | `feature/backend-base` | Backend Parte 1 cerrada: estructura .NET 10, migración `EsquemaInicial` + semilla, JWT en cookie, bloqueo 5 intentos/3 min, CSRF, `PUT /api/panel/cuenta`, `generar-hash`, `Dockerfile`, OpenAPI, `NU1903` limpiado (`Microsoft.Bcl.Cryptography` `11.0.1`) y 19/19 pruebas reales contra `manzana_shop_pruebas`. |
| 2026-12-22 | `bcbe226` | Limpieza de marcas `⚠️` residuales y referencias a Railway; cierre de Fase 0 en `develop`. |
| 2026-12-22 | incluido arriba | Se cierran `P-10` (link legible) y `P-12` (fórmula de colores derivados). Solo queda `P-03` para cuando exista código. |
| 2026-12-22 | incluido arriba | Cierre masivo de pendientes (`P-01`→Render `DEC-022`, `P-02`, `P-04`..`P-09`, `P-11`, `P-13`..`P-16`, `P-18`, `P-19` Node `v26.15.0`). |
| 2026-12-22 | incluido arriba | `DEC-021`: se elimina `codigo_interno` de `equipos`, API/DTOs, diagrama ER, prototipo multipantalla y reglas/docs afectados. |
