# Estado del proyecto — Manzana Shop

> Última actualización: 2026-12-24 · Rama actual: `feature/backend-publico-fotos` · Fase: **1 — Backend (Parte 3 de 3 — completo)**

Archivo de memoria rápida del proyecto. Leer al inicio de cada sesión y actualizar al cerrar cada tarea (ver [AGENTS.md](../AGENTS.md)). Mantener corto (< 80 líneas): dejar solo el estado actual y las últimas tareas.

## Estado actual

- **Código implementado:** Backend **v1 completo** en `feature/backend-publico-fotos` (basada en `feature/backend-panel`, ya que `develop` aún no la tenía fusionada): Partes 1 y 2 + **Parte 3** (`IServicioCloudinary`/`ServicioCloudinary`, 5 endpoints de fotos/Cloudinary con borrado automático en `DELETE /api/panel/equipos/{id}`, borrado del logo anterior al cambiar/quitar en `PUT /api/panel/tienda`, validación estricta de `publicId` por carpeta + `409` en fotos duplicadas por equipo, y 4 endpoints públicos `/api/publico/*` con `slug-idCorto` de `P-10` y enum `EstadoEquipoPublico` sin `vendido`). Validado con **0 advertencias / 0 errores**, **108/108 pruebas pasadas** contra `manzana_shop_pruebas` (`localhost:5433`) — incluidas RNF-05 (sin `imei` ni UUID completo) y vendidos ocultos — y `contratos/openapi.json` regenerado. Frontend aún sin código.
- **Documentación y diseño:** base completa y aprobada (`DEC-001` a `DEC-022`).
- **Pendientes:** solo **1 abierto** en [pendientes.md](07-pendientes/pendientes.md) (`P-03`: probar fotos HEIC reales cuando exista UI de subida).

## Próximos pasos

1. Confirmar commit/push de `feature/backend-publico-fotos`, fusionar `feature/backend-panel` y `feature/backend-publico-fotos` en `develop`, y refrescar el índice de **Graphify**.
2. Iniciar **Fase 2 — Frontend** (Next.js 16 + `npm run contratos` desde `contratos/openapi.json`).

## Bloqueos / pendientes clave

- Lista completa en [docs/07-pendientes/pendientes.md](07-pendientes/pendientes.md).
- Abiertos: solo `P-03` (probar fotos HEIC reales con Cloudinary).
- No implementar ningún punto marcado con ⚠️ sin autorización explícita del dueño.

## Registro reciente

| Fecha | Commit / estado | Resumen |
|---|---|---|
| 2026-12-24 | `feature/backend-publico-fotos` | Backend Parte 3: `ServicioCloudinary` (SHA-1 + destroy + usage), 5 endpoints de fotos/Cloudinary, borrado en cascada al eliminar equipo y logo anterior en `PUT /api/panel/tienda`, validación estricta de `publicId` por carpeta + `409` duplicados, 4 endpoints `/api/publico/*` con `slug-idCorto` (`P-10`), `openapi.json` y 108/108 pruebas. |
| 2026-12-24 | `e87d178` (`feature/backend-panel`) | Backend Parte 2: 13 endpoints de Tienda, Modelos (`cantidadEquipos`) y Equipos (IMEI Luhn), validadores compartidos, `openapi.json` y 64/64 pruebas. |
| 2026-12-24 | `dbaa700` (`develop`) | Se integra `feature/backend-base` (`6555361`) en `develop`. |
| 2026-12-22 | `bcbe226` | Limpieza de marcas `⚠️` residuales y referencias a Railway; cierre de Fase 0 en `develop`. |
| 2026-12-22 | incluido arriba | Se cierran `P-10` (link legible) y `P-12` (fórmula de colores derivados). Solo queda `P-03` para cuando exista código. |
