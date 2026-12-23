# Diagramas — Manzana Shop

> Última actualización: 2026-12-22

Carpeta de diagramas visuales del proyecto. Se abren directamente en el navegador (doble clic, sin servidor ni internet).

## Contenido

| Archivo | Qué muestra | Sincronizar con |
|---|---|---|
| [`diagrama-er.html`](diagrama-er.html) | Diagrama Entidad-Relación interactivo de PostgreSQL (5 tablas normalizadas en 3FN, relaciones `1 : N`, claves `PK/FK/UK`, índices, campos privados y reglas). | [modelo-de-datos.md](../04-backend/modelo-de-datos.md) y migraciones de EF Core |

## Regla de mantenimiento obligatorio

Cada vez que se agregue, edite o elimine una **tabla, columna, tipo de datos, obligatoriedad (`NULL`/`NOT NULL`), clave (`PK`/`FK`/`UK`), índice o regla de integridad** en la base de datos:

1. Actualizar el código/migración de EF Core (cuando exista `backend/`).
2. Actualizar [docs/04-backend/modelo-de-datos.md](../04-backend/modelo-de-datos.md) (tabla de columnas + diagrama Mermaid).
3. Actualizar [docs/09-diagramas/diagrama-er.html](diagrama-er.html) **en el mismo commit**.
