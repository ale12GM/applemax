# Estado del proyecto — Manzana Shop

> Última actualización: 2026-12-24 · Rama actual: `feature/backend-panel` · Fase: **1 — Backend (Parte 2 de 3)**

Archivo de memoria rápida del proyecto. Leer al inicio de cada sesión y actualizar al cerrar cada tarea (ver [AGENTS.md](../AGENTS.md)). Mantener corto (< 80 líneas): dejar solo el estado actual y las últimas tareas.

## Estado actual

- **Código implementado:** Backend **Partes 1 y 2** (en `feature/backend-panel`, con Parte 1 ya integrada en `develop`): base .NET 10, migración `EsquemaInicial` + semilla, JWT en cookie `HttpOnly`, bloqueo 5 intentos/3 min, CSRF, filtro `403` por cambio obligatorio, `PUT /api/panel/cuenta` y los 13 endpoints del panel (**Tienda**, **Modelos** con `cantidadEquipos` y **Equipos** con IMEI Luhn). Validado con **0 advertencias / 0 errores**, **64/64 pruebas pasadas** contra `manzana_shop_pruebas` y `contratos/openapi.json` sincronizado. Frontend aún sin código.
- **Documentación y diseño:** base completa y aprobada (`DEC-001` a `DEC-022`).
- **Pendientes:** solo **1 abierto** en [pendientes.md](07-pendientes/pendientes.md) (`P-03`: probar fotos HEIC reales cuando exista código).

## Próximos pasos

1. Revisar/hacer commit de `feature/backend-panel` e integrarla en `develop`.
2. Abrir `feature/backend-publico-fotos` para **Backend Parte 3** (Cloudinary + fotos + catálogo público + prueba obligatoria sin `imei`).

## Bloqueos / pendientes clave

- Lista completa en [docs/07-pendientes/pendientes.md](07-pendientes/pendientes.md).
- Abiertos: solo `P-03` (probar fotos HEIC reales en la Fase de fotos).
- No implementar ningún punto marcado con ⚠️ sin autorización explícita del dueño.

## Registro reciente

| Fecha | Commit / estado | Resumen |
|---|---|---|
| 2026-12-24 | `feature/backend-panel` | Backend Parte 2: 13 endpoints de Tienda, Modelos (`cantidadEquipos`) y Equipos (IMEI Luhn), validadores compartidos, `openapi.json` y pruebas. |
| 2026-12-24 | `develop` (merge) | Se integra `feature/backend-base` (`6555361`) en `develop`. |
| 2026-12-22 | `bcbe226` | Limpieza de marcas `⚠️` residuales y referencias a Railway; cierre de Fase 0 en `develop`. |
| 2026-12-22 | incluido arriba | Se cierran `P-10` (link legible) y `P-12` (fórmula de colores derivados). Solo queda `P-03` para cuando exista código. |
| 2026-12-22 | incluido arriba | Cierre masivo de pendientes (`P-01`→Render `DEC-022`, `P-02`, `P-04`..`P-09`, `P-11`, `P-13`..`P-16`, `P-18`, `P-19` Node `v26.15.0`). |
