# Estado del proyecto — Manzana Shop

> Última actualización: 2026-12-26 · Rama actual: `develop` · Fase: **2 — Frontend (Parte 2 de 4 — integrada)**

Archivo de memoria rápida del proyecto. Leer al inicio de cada sesión y actualizar al cerrar cada tarea (ver [AGENTS.md](../AGENTS.md)). Mantener corto (< 80 líneas): dejar solo el estado actual y las últimas tareas.

## Estado actual

- **Backend:** v1 completo e integrado en `develop` (`069f4e4`) y `main` (`3865072`). 108/108 pruebas pasadas en PostgreSQL local (`localhost:5433`).
- **Frontend:**
  - **Parte 1 de 4** integrada en `develop` (`7691c1e`, `feature/frontend-base`): Next.js 16.5.3, React 19, TypeScript estricto, Tailwind CSS 4, `proxy.ts`, `api.d.ts`, cliente HTTP tipado, utilidades puras, tokens claro/oscuro, layout raíz y componentes `ui/` + `navegacion/`.
  - **Parte 2 de 4** integrada en `develop` (`feature/frontend-catalogo`): utilidades `catalogo.ts` y `sitio.ts`, componentes `src/componentes/catalogo/` (`TarjetaEquipo`, `PildoraPrecio`, `GrillaEquipos`, `FiltroChips`, `Galeria`, `CatalogoInicio`, `VistaBuscar`) y las 4 pantallas públicas (`/`, `/buscar`, `/equipo/[slug]` con `not-found.tsx`, `/tienda`) con `revalidate = 60`, `loading.tsx`, Open Graph (`P-08`/`P-10`), WhatsApp condicional (`DEC-020`) y estados `RF-23`. Validado con `contratos`, `format:check`, `lint`, `typecheck`, `build` y **38/38 pruebas (9/9 archivos)**.
  - Documentación [estructura-y-rutas.md](05-frontend/estructura-y-rutas.md), [pantallas.md](02-diseno/pantallas.md) y el prototipo [panel-cambiar-credenciales.html](02-diseno/prototipo/panel-cambiar-credenciales.html) sincronizados con el backend (`contrasenaActual` y mínimo 8 caracteres).
- **Pendientes:** **0 abiertos** en [pendientes.md](07-pendientes/pendientes.md) (`P-03` cerrado el 2026-12-26).

## Próximos pasos

1. Crear `feature/frontend-panel-equipos` desde `develop` e iniciar **Parte 3 del frontend — Panel: sesión, equipos y fotos (Cloudinary)** (`/panel/iniciar-sesion`, `/panel/cambiar-credenciales`, `/panel`, `/panel/equipos`, `FilaEquipo`, `FormularioEquipo`, `ComboboxColor`, `ZonaFotos`).
2. Parte 4: `/panel/modelos`, `/panel/mi-tienda`, `/panel/cuenta` y suite E2E con Playwright.

## Bloqueos / pendientes clave

- Ninguno abierto. Ver historial cerrado en [docs/07-pendientes/pendientes.md](07-pendientes/pendientes.md).
- No implementar ningún punto marcado con ⚠️ sin autorización explícita del dueño.

## Registro reciente

| Fecha | Commit / estado | Resumen |
|---|---|---|
| 2026-12-26 | `feature/frontend-catalogo` → `develop` | Frontend Parte 2: catálogo público completo (`/`, `/buscar`, `/equipo/[slug]`, `/tienda`), `catalogo/`, Open Graph (`P-08`/`P-10`), cierre de `P-03`, ajuste de `panel-cambiar-credenciales` (contraseña actual + mín. 8) y 38/38 pruebas. |
| 2026-12-26 | `7691c1e` (`develop`) | Se integra Frontend Parte 1 (`feature/frontend-base`) en `develop`. |
| 2026-12-24 | `3865072` (`main`) | Se integra backend v1 completo en `main` (`069f4e4` en `develop`). |
| 2026-12-24 | `18ea7d1` (`feature/backend-publico-fotos`) | Backend Parte 3: `ServicioCloudinary`, 5 endpoints de fotos/Cloudinary, 4 endpoints `/api/publico/*` (`P-10`), `openapi.json` y 108/108 pruebas. |
| 2026-12-24 | `e87d178` (`feature/backend-panel`) | Backend Parte 2: 13 endpoints de Tienda, Modelos y Equipos (IMEI Luhn), `openapi.json` y 64/64 pruebas. |
