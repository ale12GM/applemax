# AGENTS.md — Manzana Shop

Instrucciones para asistentes de IA (Antigravity, Copilot, Cursor, Claude, etc.) y para cualquier persona que trabaje en este repositorio. **Leer completo antes de hacer cambios.**

> Última actualización: 2026-12-22

## 1. Qué es el proyecto

Catálogo web de iPhones (nuevos y usados) para **un único vendedor**. Catálogo público + panel privado. La venta se cierra por WhatsApp. Detalle en [docs/01-producto/vision-y-alcance.md](docs/01-producto/vision-y-alcance.md).

## 2. Reglas que nunca se rompen

1. **No implementar nada marcado con ⚠️** (propuesta o pendiente) sin autorización explícita del dueño. Ver [pendientes](docs/07-pendientes/pendientes.md).
2. **El IMEI nunca sale en la API pública** ni en el HTML público. Solo existe en endpoints `/api/panel/*` protegidos.
3. **Los equipos vendidos nunca aparecen en el catálogo público.**
4. **Las decisiones las aprueba el dueño.** Si propones una decisión nueva, créala en `docs/06-decisiones/` con estado `⚠️ Propuesta`. Solo el dueño la pasa a `Aceptada`.
5. **Fuera de alcance (v1):** carrito, pagos, registro de clientes, múltiples vendedores o administradores, otras marcas. No los agregues.
6. **Nunca subir secretos** (contraseñas, `ApiSecret` de Cloudinary, cadenas de conexión) al repositorio.

## 3. Stack

- `frontend/`: Next.js 16, React 19, TypeScript, Tailwind CSS 4. Node 24 LTS.
- `backend/`: .NET 10, C# 14, ASP.NET Core minimal APIs, EF Core 10 + Npgsql.
- PostgreSQL 17. Cloudinary para imágenes.

## 4. Idioma y nombres

**Todo en español**, incluido el código. Sin tildes ni ñ en identificadores (`Contrasena`, `Bateria`, `Anio`).

| Dónde | Convención | Ejemplo |
|---|---|---|
| C# (clases, propiedades, métodos) | PascalCase | `Equipo.PrecioUsd`, `ObtenerEquiposPublicos()` |
| C# variables locales / parámetros | camelCase | `equipoActual` |
| TypeScript / JSON | camelCase | `precioUsd`, `mostrarEnBs` |
| Componentes React | PascalCase | `TarjetaEquipo.tsx` |
| PostgreSQL (tablas, columnas) | snake_case, tablas en plural | `equipos.precio_usd` |
| Endpoints | kebab-case, recursos en plural | `/api/panel/equipos/{id}/fotos` |
| Rutas web | kebab-case | `/panel/mi-tienda` |

Lo que pertenece al framework o a librerías se queda en inglés (`DbContext`, `useState`, `Program.cs`, `page.tsx`, `layout.tsx`). Textos de interfaz, mensajes de error y commits: español.

Detalle: [docs/08-desarrollo/convenciones-codigo.md](docs/08-desarrollo/convenciones-codigo.md).

## 5. Contratos compartidos (DTOs)

- El backend es la **fuente de verdad**. Genera `contratos/openapi.json`.
- El frontend genera `frontend/src/contratos/api.d.ts` con `openapi-typescript`. **Ese archivo no se edita a mano.**
- Si cambias un DTO o endpoint: regenera el contrato y los tipos **en el mismo commit**, y actualiza [docs/04-backend/api.md](docs/04-backend/api.md).

Detalle: [docs/08-desarrollo/contratos-compartidos.md](docs/08-desarrollo/contratos-compartidos.md).

## 6. Git

- Ramas: `main` (producción) · `develop` (integración) · `feature/<nombre>` · `hotfix/<nombre>`.
- Commits en español con prefijo: `feat:`, `fix:`, `docs:`, `refactor:`, `chore:`, `test:`.
- Ejemplo: `feat: agregar filtro por capacidad en el catálogo`.

Detalle: [docs/08-desarrollo/flujo-git.md](docs/08-desarrollo/flujo-git.md).

## 7. Documentación y flujo de trabajo

- **Al iniciar sesión:** leer [docs/ESTADO.md](docs/ESTADO.md) (memoria rápida del proyecto).
- **Al cerrar cada tarea:** actualizar [docs/ESTADO.md](docs/ESTADO.md) y todo documento afectado **en el mismo commit**. Usar el skill `cerrar-tarea`.
- **Cambios en la base de datos:** cada vez que se agregue, edite o elimine una tabla, columna, tipo de datos, obligatoriedad, clave, índice o regla, actualizar **en el mismo commit** [docs/04-backend/modelo-de-datos.md](docs/04-backend/modelo-de-datos.md) y [docs/09-diagramas/diagrama-er.html](docs/09-diagramas/diagrama-er.html).
- **Pantallas nuevas o cambios visuales grandes:** validar primero en mockup HTML dentro de `docs/02-diseno/prototipo/` (skill `prototipo-pantalla`) antes de implementar en Next.js. El prototipo es **referencia visual**; si difiere de los documentos de diseño, mandan los documentos.
- **Dependencias de código:** cuando exista código indexado, usar **Graphify** para ver archivos conectados y medir impacto antes de abrir archivos en masa.
- Reglas de mantenimiento: [docs/README.md](docs/README.md#reglas-de-mantenimiento).

## 8. Mapa de contexto (leer bajo demanda)

No leas todo `docs/` al inicio. Abre solo lo que necesite la tarea actual:

| Cuándo | Qué leer / usar |
|---|---|
| Al iniciar sesión | [docs/ESTADO.md](docs/ESTADO.md) |
| Dudas de alcance, RF o RNF | [docs/01-producto/](docs/01-producto/) |
| UI, estilos, pantallas o mockups | [docs/02-diseno/](docs/02-diseno/) y `docs/02-diseno/prototipo/` |
| Seguridad, Cloudinary o despliegue | [docs/03-arquitectura/](docs/03-arquitectura/) |
| Endpoints, DTOs o base de datos | [docs/04-backend/](docs/04-backend/) y [docs/09-diagramas/](docs/09-diagramas/README.md) |
| Rutas y estructura de Next.js | [docs/05-frontend/estructura-y-rutas.md](docs/05-frontend/estructura-y-rutas.md) |
| Decisiones (`DEC-xxx`) o pendientes ⚠️ | [docs/06-decisiones/](docs/06-decisiones/README.md) · [docs/07-pendientes/pendientes.md](docs/07-pendientes/pendientes.md) |
| Entorno, convenciones, contratos, Git, pruebas | [docs/08-desarrollo/](docs/08-desarrollo/) |
| Flujos repetitivos (endpoint, migración, mockup, cierre) | `.agents/skills/` (`nuevo-endpoint`, `nueva-migracion`, `prototipo-pantalla`, `cerrar-tarea`) |

## 9. Instrucciones específicas

- Backend: [backend/AGENTS.md](backend/AGENTS.md)
- Frontend: [frontend/AGENTS.md](frontend/AGENTS.md)
