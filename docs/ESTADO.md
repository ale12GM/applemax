# Estado del proyecto — Manzana Shop

> Última actualización: 2026-12-22 · Rama actual: `develop` · Fase: **0 — Definición y documentación**

Archivo de memoria rápida del proyecto. Leer al inicio de cada sesión y actualizar al cerrar cada tarea (ver [AGENTS.md](../AGENTS.md)). Mantener corto (< 80 líneas): dejar solo el estado actual y las últimas tareas.

## Estado actual

- **Código implementado:** ninguno todavía (`backend/`, `frontend/` y `contratos/` solo tienen su `README.md` y `AGENTS.md`).
- **Documentación y diseño:** base completa y aprobada (`DEC-001` a `DEC-022`), incluyendo `DEC-020`, `DEC-021` (sin código interno) y `DEC-022` (Render). Marcas `⚠️` residuales y referencias antiguas a Railway limpiadas.
- **Pendientes:** solo **1 abierto** en [pendientes.md](07-pendientes/pendientes.md) (`P-03`: probar fotos HEIC reales cuando exista código). **Fase 0 cerrada y lista para Fase 1.**
- **Flujo con agentes:** estructura lista con `AGENTS.md` (raíz, `backend/`, `frontend/`), `docs/ESTADO.md` y 4 skills en `.agents/skills/`.
- **Prototipo visual:** prototipo multipantalla completo, navegable y responsive en [docs/02-diseno/prototipo/index.html](02-diseno/prototipo/index.html) (15 vistas alineadas con `DEC-019` / `DEC-020` / `RF-23`). Se conserva [prototipo.html](02-diseno/prototipo/prototipo.html) como referencia original.

## Próximos pasos

1. Hacer `git push` del commit de cierre de Fase 0 en `develop`.
2. Cuando el dueño lo indique, crear rama `feature/estructura-base` y arrancar **Fase 1** (esqueleto .NET 10 + Next.js 16 + contratos OpenAPI iniciales + indexado con `graphify`).

## Bloqueos / pendientes clave

- Lista completa en [docs/07-pendientes/pendientes.md](07-pendientes/pendientes.md).
- Abiertos: solo `P-03` (probar fotos HEIC reales en la Fase de fotos).
- No implementar ningún punto marcado con ⚠️ sin autorización explícita del dueño.

## Registro reciente

| Fecha | Commit / estado | Resumen |
|---|---|---|
| 2026-12-22 | cierre Fase 0 | Limpieza de marcas `⚠️` residuales y referencias a Railway; commit de cierre de Fase 0 en `develop` (`DEC-020`/`DEC-021`/`DEC-022`, pendientes cerrados, prototipo multipantalla, `docs/09-diagramas/` y skills). |
| 2026-12-22 | incluido arriba | Se cierran `P-10` (link legible) y `P-12` (fórmula de colores derivados). Solo queda `P-03` para cuando exista código. |
| 2026-12-22 | incluido arriba | Cierre masivo de pendientes (`P-01`→Render `DEC-022`, `P-02`, `P-04`..`P-09`, `P-11`, `P-13`..`P-16`, `P-18`, `P-19` Node `v26.15.0`). |
| 2026-12-22 | incluido arriba | `DEC-021`: se elimina `codigo_interno` de `equipos`, API/DTOs, diagrama ER, prototipo multipantalla y reglas/docs afectados. |
| 2026-12-22 | incluido arriba | Se crea `docs/09-diagramas/` (`diagrama-er.html` offline + `README.md`) y regla de sincronización con `modelo-de-datos.md`. |
| 2026-12-10 | `b503541` | `DEC-019`: diseño técnico base aprobado (cierre de `P-17`). |
