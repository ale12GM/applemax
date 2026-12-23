# AGENTS.md — backend/

Complementa el [AGENTS.md de la raíz](../AGENTS.md). Leer ambos.

> Última actualización: 2026-12-22

## Reglas

1. **Español en el código** (PascalCase en C#, snake_case en PostgreSQL). Sin tildes ni ñ en identificadores.
2. **Dos familias de DTOs, nunca mezcladas:**
   - `*PublicoDto` (endpoints `/api/publico/*`): **jamás** incluyen `Imei` ni equipos con estado `Vendido`.
   - `*PanelDto` (endpoints `/api/panel/*`): requieren sesión iniciada.
   - Nunca devolver entidades de EF directamente; siempre mapear a DTO.
3. **Toda ruta `/api/panel/*` exige autorización** (grupo de endpoints con `RequireAuthorization()`).
4. **Errores** con `ProblemDetails` y mensajes en español.
5. **Validación** en el servidor de todos los datos de entrada (no confiar en el frontend). Reglas en [modelo-de-datos.md](../docs/04-backend/modelo-de-datos.md).
6. **Migraciones EF Core** para todo cambio de esquema. Nunca modificar la base a mano en producción (salvo el procedimiento documentado de restablecer contraseña). Al agregar, editar o quitar tablas, columnas, tipos de datos, claves o índices, actualizar **en el mismo commit** [modelo-de-datos.md](../docs/04-backend/modelo-de-datos.md) y [diagrama-er.html](../docs/09-diagramas/diagrama-er.html).
7. **Contratos:** después de cambiar un DTO o endpoint, regenerar `contratos/openapi.json` y los tipos del frontend en el mismo commit. Ver [contratos-compartidos.md](../docs/08-desarrollo/contratos-compartidos.md).
8. **Contraseñas** siempre con hash (nunca texto plano, ni en logs).
9. **Cloudinary:** el backend solo firma la subida y guarda `public_id`. Las fotos no pasan por el servidor. El `ApiSecret` jamás se envía al navegador.
10. **Pruebas:** toda funcionalidad nueva lleva pruebas de integración. Existe una prueba obligatoria que verifica que la API pública no expone `imei`.

## Comandos

```powershell
dotnet build
dotnet test
dotnet ef migrations add <NombreEnPascalCase> --project src/ManzanaShop.Api
dotnet ef database update --project src/ManzanaShop.Api
```
