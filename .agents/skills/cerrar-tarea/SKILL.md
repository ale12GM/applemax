---
name: cerrar-tarea
description: >-
  Checklist de cierre al finalizar cualquier tarea de código o documentación en
  Manzana Shop: ejecutar verificaciones, actualizar docs/ESTADO.md y docs afectados,
  refrescar el grafo de graphify si cambió código y proponer el commit en español.
  Usar antes de dar por terminada una tarea.
---

# Cerrar tarea

Garantizar que el repositorio, los docs y la memoria rápida (`docs/ESTADO.md`) queden sincronizados.

## Pasos

1. **Verificar cambios reales** con `git status -s` y `git diff --stat`.
2. **Correr validaciones según lo tocado:**
   - `backend/`: `dotnet build` y `dotnet test`.
   - `frontend/`: `npm run lint`, `npm run test` y/o `npm run build` (cuando existan los proyectos).
   - Si cambió el esquema de la base de datos (tablas, columnas, tipos, obligatoriedad, claves, índices o reglas): confirmar que se actualizaron `docs/04-backend/modelo-de-datos.md` y `docs/09-diagramas/diagrama-er.html` en el mismo commit.
   - Si cambiaron DTOs o endpoints: confirmar que `contratos/openapi.json` y `frontend/src/contratos/api.d.ts` se regeneraron.
3. **Sincronizar documentación afectada:**
   - Actualizar `Última actualización: AAAA-MM-DD` en cada doc editado.
   - Si se cerró o abrió un pendiente ⚠️, actualizar `docs/07-pendientes/pendientes.md`.
   - Si se tomó una decisión nueva, crear `docs/06-decisiones/DEC-xxx-*.md` como `⚠️ Propuesta` (solo el dueño la pasa a `Aceptada`).
   - **Nunca** editar `docs/00-fuente/`.
4. **Actualizar [docs/ESTADO.md](../../../docs/ESTADO.md):**
   - Mantenerlo corto (< 80 líneas): actualizar fase/rama si cambió, estado actual, próximos pasos y la tabla de registro reciente (conservando solo las últimas ~5 entradas).
5. **Actualizar Graphify (si hubo cambios de código o estructura):**
   - Cuando `backend/` o `frontend/` ya tengan código e índice activo, ejecutar la actualización incremental de Graphify para mantener el mapa de dependencias al día.
   - No es necesario re-indexar por cambios menores de texto en docs.
6. **Confirmar que no haya secretos ni archivos temporales** en `git status` (`.env`, `ApiSecret`, contraseñas, `graphify-out/`).
7. **Proponer o crear el mensaje de commit en español** con prefijo convencional: `feat:`, `fix:`, `docs:`, `refactor:`, `chore:`, `test:`.

## Validación final

- `git status -s` solo muestra los archivos esperados de la tarea.
- Las pruebas/builds correspondientes pasan (o se reporta explícitamente qué no se pudo ejecutar).
- `docs/ESTADO.md` refleja con exactitud el estado actual del repositorio.
