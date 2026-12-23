---
name: nuevo-endpoint
description: >-
  Procedimiento para crear o modificar un endpoint y sus DTOs en el backend .NET 10
  de Manzana Shop, manteniendo sincronizados contratos OpenAPI, tipos de TypeScript,
  documentación de la API y pruebas obligatorias. Usar cada vez que se agregue o
  cambie una ruta o DTO en backend/.
---

# Nuevo o cambio de endpoint

Seguir este flujo completo para no romper contratos ni reglas de privacidad.

## Pasos

1. **Leer solo el contexto necesario:** [docs/04-backend/api.md](../../../docs/04-backend/api.md) y [backend/AGENTS.md](../../../backend/AGENTS.md). Si cambia el esquema de BD, revisar también [docs/04-backend/modelo-de-datos.md](../../../docs/04-backend/modelo-de-datos.md).
2. **Implementar el corte vertical** en `backend/src/ManzanaShop.Api/Funcionalidades/`:
   - Nombres en español (rutas kebab-case en plural; C# PascalCase/camelCase; sin tildes ni ñ en identificadores).
   - Mantener separadas las familias `*PublicoDto` y `*PanelDto`. **Nunca** devolver entidades de EF directamente.
   - Si es `/api/publico/*`: jamás incluir `imei` ni equipos `vendido`.
   - Si es `/api/panel/*`: exigir autorización (`RequireAuthorization()`). Validar datos de entrada en el servidor y devolver `ProblemDetails` en español.
3. **Regenerar contratos compartidos** (fuente de verdad en el backend):
   ```powershell
   cd backend
   dotnet build        # actualiza contratos/openapi.json
   cd ../frontend
   npm run contratos   # regenera frontend/src/contratos/api.d.ts
   ```
   No editar `contratos/openapi.json` ni `frontend/src/contratos/api.d.ts` a mano.
4. **Actualizar [docs/04-backend/api.md](../../../docs/04-backend/api.md)** en el mismo commit (ruta, parámetros, respuesta, DTO y códigos HTTP).
5. **Agregar y correr pruebas:**
   - Si es `/api/publico/*`: verificar que no salga `imei` (`RNF-05`) y que equipos `vendido` no aparezcan / devuelvan 404.
   - Si es `/api/panel/*`: verificar `401` sin sesión y `403` cuando `debeCambiarContrasena = true` (salvo `PUT /api/panel/cuenta`).
   - Ejecutar `dotnet test` en `backend/` y `npm run build` en `frontend/`.

## Validación final

- `dotnet build` y `dotnet test` pasan sin errores.
- `frontend/src/contratos/api.d.ts` está sincronizado con `contratos/openapi.json` (si ya existe el proyecto frontend).
- `docs/04-backend/api.md` refleja exactamente el nuevo endpoint/DTO.
