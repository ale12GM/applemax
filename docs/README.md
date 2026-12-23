# Documentación — Manzana Shop

> Última actualización: 2026-12-22

Índice general de la documentación. Cada carpeta agrupa un tipo de documento.

## Convención de marcas

| Marca | Significado |
|---|---|
| *(sin marca)* | Confirmado por el dueño. |
| ⚠️ | Propuesta o pendiente. **No se implementa sin autorización del dueño.** Cada ⚠️ tiene su ficha en [pendientes.md](07-pendientes/pendientes.md) o es una decisión `⚠️ Propuesta` en [06-decisiones](06-decisiones/README.md). |

## Índice

### Estado vivo (empezar aquí)
- [ESTADO.md](ESTADO.md) — fase actual, cambios recientes, bloqueos y próximos pasos.

### 00 · Fuente
- [contexto-original-v5.md](00-fuente/contexto-original-v5.md) — documento de contexto original del dueño (v5). **No se edita**: es el registro histórico. Las decisiones posteriores viven en `06-decisiones/`.

### 01 · Producto
- [vision-y-alcance.md](01-producto/vision-y-alcance.md) — qué es, para quién, qué entra y qué no.
- [requisitos-funcionales.md](01-producto/requisitos-funcionales.md) — RF-xx.
- [requisitos-no-funcionales.md](01-producto/requisitos-no-funcionales.md) — RNF-xx.
- [glosario.md](01-producto/glosario.md) — términos del negocio y su nombre en el código.

### 02 · Diseño
- [sistema-visual.md](02-diseno/sistema-visual.md) — colores claro/oscuro, tipografía, sombras, radios, espaciado.
- [componentes.md](02-diseno/componentes.md) — tarjeta, píldora, chips, navegación, botones, modales.
- [pantallas.md](02-diseno/pantallas.md) — catálogo, buscar, detalle, tienda y panel.
- [prototipo/](02-diseno/prototipo/README.md) — prototipo HTML (referencia visual).

### 03 · Arquitectura
- [vision-general.md](03-arquitectura/vision-general.md) — componentes y flujos con diagramas.
- [despliegue.md](03-arquitectura/despliegue.md) — Vercel, Render, variables de entorno.
- [seguridad.md](03-arquitectura/seguridad.md) — sesión, contraseñas, datos privados.
- [imagenes-cloudinary.md](03-arquitectura/imagenes-cloudinary.md) — subida firmada y entrega.

### 04 · Backend
- [modelo-de-datos.md](04-backend/modelo-de-datos.md) — tablas, campos, validaciones, datos iniciales.
- [api.md](04-backend/api.md) — endpoints públicos y del panel.

### 05 · Frontend
- [estructura-y-rutas.md](05-frontend/estructura-y-rutas.md) — rutas, carpetas, tema y datos.

### 06 · Decisiones
- [README.md](06-decisiones/README.md) — índice y formato de las decisiones (`DEC-xxx`).

### 07 · Pendientes
- [pendientes.md](07-pendientes/pendientes.md) — todo lo que está ⚠️ en un solo lugar.

### 08 · Desarrollo
- [entorno-local.md](08-desarrollo/entorno-local.md) — instalar y ejecutar en tu PC.
- [convenciones-codigo.md](08-desarrollo/convenciones-codigo.md) — nombres en español y estilo.
- [contratos-compartidos.md](08-desarrollo/contratos-compartidos.md) — OpenAPI → TypeScript.
- [flujo-git.md](08-desarrollo/flujo-git.md) — ramas y commits.
- [pruebas.md](08-desarrollo/pruebas.md) — estrategia de pruebas.

### 09 · Diagramas
- [09-diagramas/](09-diagramas/README.md) — diagramas visuales interactivos (ER de PostgreSQL en [diagrama-er.html](09-diagramas/diagrama-er.html)).

### Agentes y skills (en la raíz del repo)
- [AGENTS.md](../AGENTS.md) — reglas globales, comandos y mapa de contexto bajo demanda.
- [backend/AGENTS.md](../backend/AGENTS.md) · [frontend/AGENTS.md](../frontend/AGENTS.md) — reglas por capa.
- `.agents/skills/` — procedimientos paso a paso descubiertos automáticamente por Antigravity (`nuevo-endpoint`, `nueva-migracion`, `prototipo-pantalla`, `cerrar-tarea`).

## Reglas de mantenimiento

1. **Mismo commit:** todo cambio de comportamiento actualiza su documento en el mismo commit que el código.
2. **Decisiones:**
   - Toda decisión nueva o cambiada se registra como `DEC-xxx` en `06-decisiones/`.
   - Las decisiones nuevas nacen como `⚠️ Propuesta`. **Solo el dueño las aprueba** y pasan a `Aceptada`.
   - Las decisiones antiguas **no se borran**: se marcan `Reemplazada por DEC-yyy`.
3. **Cerrar un ⚠️:** quitar la marca en todos los documentos donde aparezca, mover la ficha a "Cerrados" en [pendientes.md](07-pendientes/pendientes.md) indicando cómo se resolvió y, si corresponde, crear su `DEC-xxx`.
4. **Fecha:** cada documento muestra al inicio `Última actualización: AAAA-MM-DD`. Se actualiza al editarlo.
5. **Contratos y base de datos:** cualquier cambio de endpoint o DTO se refleja en [api.md](04-backend/api.md) y en `contratos/openapi.json` (regenerado), en el mismo commit. Cualquier cambio de esquema de base de datos (tablas, columnas, tipos de datos, obligatoriedad, claves, índices o reglas) se refleja en [modelo-de-datos.md](04-backend/modelo-de-datos.md) y en [diagrama-er.html](09-diagramas/diagrama-er.html), en el mismo commit.
6. **Prototipo:** es referencia visual. Si un documento de diseño y el prototipo difieren, **manda el documento**. No es obligatorio actualizar el prototipo.
7. **Fuente original:** `00-fuente/` no se edita nunca.
8. **AGENTS.md:** si cambia una regla general (stack, convenciones, Git), actualizar también los `AGENTS.md` afectados.
9. **Commits de documentación** usan el prefijo `docs:`.
10. **Estado vivo:** al cerrar cada tarea relevante, actualizar [ESTADO.md](ESTADO.md) manteniéndolo corto (< 80 líneas).
