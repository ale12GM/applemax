# Estado del proyecto — Manzana Shop

> Última actualización: 2026-12-25 · Rama actual: `feature/frontend-base` · Fase: **2 — Frontend (Parte 1 de 4 — completo)**

Archivo de memoria rápida del proyecto. Leer al inicio de cada sesión y actualizar al cerrar cada tarea (ver [AGENTS.md](../AGENTS.md)). Mantener corto (< 80 líneas): dejar solo el estado actual y las últimas tareas.

## Estado actual

- **Backend:** v1 completo e integrado en `develop` (`069f4e4`) y `main` (`3865072`). 108/108 pruebas pasadas en PostgreSQL local (`localhost:5433`).
- **Frontend:** **Parte 1 de 4 completa** en `feature/frontend-base`: Next.js 16.5.3 + React 19 + TypeScript estricto + Tailwind CSS 4 + Lucide + ESLint/Prettier + Vitest. Incluye `next.config.ts` (rewrite `/backend/*`, encabezados de seguridad y loader propio de Cloudinary), `src/proxy.ts` (`manzana_sesion`), tipos generados `src/contratos/api.d.ts` (`npm run contratos`), cliente HTTP tipado (`src/lib/api/`), utilidades puras (`colores.ts`, `formato.ts`, `whatsapp.ts`, `cloudinary.ts`, `tema.ts`), `globals.css` con tokens claro/oscuro, layout raíz con inyección de colores y script anti-parpadeo, componentes base (`ui/`) y navegación (`Encabezado`, `BarraInferior`, `PestanasEncabezado`, `BotonTema`). Validado con `lint`, `typecheck`, `format:check`, `build` y **28/28 pruebas unitarias**.
- **Documentación y diseño:** base completa y aprobada (`DEC-001` a `DEC-022`).
- **Pendientes:** solo **1 abierto** en [pendientes.md](07-pendientes/pendientes.md) (`P-03`: probar fotos HEIC reales cuando exista UI de subida en la Parte 3 del frontend).

## Próximos pasos

1. Revisar/confirmar commit de `feature/frontend-base` y fusionar en `develop` (o continuar encadenando Parte 2).
2. Iniciar **Parte 2 del frontend — Catálogo público** (`/`, `/buscar`, `/equipo/[slug]`, `/tienda` y componentes `TarjetaEquipo`, `PildoraPrecio`, `GrillaEquipos`, `FiltroChips`, `Galeria`).
3. Parte 3 (panel sesión, equipos y fotos Cloudinary — cerrar `P-03`) y Parte 4 (modelos, mi tienda, cuenta y E2E Playwright).

## Bloqueos / pendientes clave

- Lista completa en [docs/07-pendientes/pendientes.md](07-pendientes/pendientes.md).
- Abiertos: solo `P-03` (probar fotos HEIC reales con Cloudinary).
- No implementar ningún punto marcado con ⚠️ sin autorización explícita del dueño.

## Registro reciente

| Fecha | Commit / estado | Resumen |
|---|---|---|
| 2026-12-25 | `feature/frontend-base` | Frontend Parte 1: Next.js 16, contratos `api.d.ts`, cliente HTTP tipado, utilidades (`colores`, `formato`, `whatsapp`, `cloudinary`, `tema`), `proxy.ts`, tokens claro/oscuro, layout raíz, componentes `ui/` y `navegacion/`, y 28/28 pruebas unitarias. |
| 2026-12-24 | `3865072` (`main`) | Se integra backend v1 completo en `main` (`069f4e4` en `develop`). |
| 2026-12-24 | `18ea7d1` (`feature/backend-publico-fotos`) | Backend Parte 3: `ServicioCloudinary`, 5 endpoints de fotos/Cloudinary, 4 endpoints `/api/publico/*` (`P-10`), `openapi.json` y 108/108 pruebas. |
| 2026-12-24 | `e87d178` (`feature/backend-panel`) | Backend Parte 2: 13 endpoints de Tienda, Modelos y Equipos (IMEI Luhn), `openapi.json` y 64/64 pruebas. |
| 2026-12-24 | `dbaa700` (`develop`) | Se integra `feature/backend-base` (`6555361`) en `develop`. |
