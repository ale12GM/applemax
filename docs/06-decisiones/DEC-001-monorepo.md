# DEC-001 — Un solo repositorio (monorepo)

- **Estado:** Aceptada
- **Fecha:** 2026-12-09
- **Aprobada por:** dueño (contexto v5)

## Contexto
El proyecto tiene frontend (Next.js) y backend (.NET) que comparten contratos y evolucionan juntos. Lo mantiene una sola persona.

## Decisión
Un único repositorio con `frontend/`, `backend/`, `contratos/` y `docs/`. Vercel usa `frontend` como Root Directory y Render usa `backend` con su Dockerfile ([DEC-022](DEC-022-render-backend.md)).

## Razón / detalle
- Un cambio de DTO, sus tipos generados y su documentación viajan **en el mismo commit**: imposible desincronizarlos entre repositorios.
- Un solo lugar para documentación, issues e historial.
- Vercel y Render soportan subcarpetas sin configuración especial.

## Alternativas descartadas
- **Dos repositorios** (frontend y backend): duplica gestión y obliga a publicar paquetes de contratos o copiarlos a mano.

## Consecuencias
- Cada plataforma debe configurarse con su carpeta raíz.
- Un push a `main` puede disparar ambos despliegues aunque solo cambie uno (aceptable; se puede filtrar por rutas más adelante).
