---
name: nueva-migracion
description: >-
  Procedimiento para modificar el esquema de PostgreSQL con EF Core en Manzana Shop,
  validar convenciones de nombres y mantener actualizados docs/04-backend/modelo-de-datos.md
  y docs/09-diagramas/diagrama-er.html. Usar cada vez que se agreguen, editen o eliminen
  tablas, columnas, tipos de datos, claves, índices o datos semilla.
---

# Nueva migración de base de datos

Todo cambio de esquema se hace mediante migraciones de EF Core. Nunca modificar tablas a mano.

## Pasos

1. **Leer el esquema actual:** [docs/04-backend/modelo-de-datos.md](../../../docs/04-backend/modelo-de-datos.md) y revisar que el cambio esté autorizado (sin puntos ⚠️ abiertos sin aprobar).
2. **Actualizar entidades y configuración de EF Core** en `backend/src/ManzanaShop.Api/`:
   - Tablas y columnas en `snake_case`, tablas en plural, sin tildes ni ñ (`tipo_cambio_bs`, `mostrar_en_bs`, `piezas_cambiadas`).
   - Propiedades C# en PascalCase.
   - Conservar índices y restricciones clave (ej. `imei` de 15 dígitos con Luhn, `equipos.precio_usd` siempre en USD).
3. **Crear y aplicar la migración:**
   ```powershell
   cd backend
   dotnet ef migrations add <NombreEnPascalCase> --project src/ManzanaShop.Api
   dotnet ef database update --project src/ManzanaShop.Api
   ```
   Revisar el archivo de migración generado antes de aplicarlo (evitar borrados accidentales de columnas o datos).
4. **Actualizar [docs/04-backend/modelo-de-datos.md](../../../docs/04-backend/modelo-de-datos.md) y [docs/09-diagramas/diagrama-er.html](../../../docs/09-diagramas/diagrama-er.html) en el mismo commit:**
   - Tabla de columnas, tipos de datos, obligatoriedad, claves, índices y reglas.
   - Diagrama `mermaid` (`erDiagram`) en `modelo-de-datos.md`.
   - Objeto `TABLAS` (columnas, tipos, claves, índices y reglas) y fecha en `docs/09-diagramas/diagrama-er.html`.
   - Fecha de `Última actualización` en ambos archivos (y en `docs/09-diagramas/README.md` si cambia la estructura de diagramas).
5. **Si el cambio afecta DTOs o endpoints**, continuar con el skill `nuevo-endpoint`.

## Validación final

- `dotnet build` y `dotnet test` pasan contra la base de pruebas local (`manzana_shop_pruebas`).
- La migración sube limpio desde cero y refleja exactamente lo documentado en `modelo-de-datos.md` y en `docs/09-diagramas/diagrama-er.html`.
