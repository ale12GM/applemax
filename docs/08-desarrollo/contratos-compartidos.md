# Contratos compartidos (DTOs)

> Última actualización: 2026-12-22 · Decisión: [DEC-011](../06-decisiones/DEC-011-contratos-compartidos.md)

## 1. Objetivo

Que un cambio en un DTO del backend **no rompa en silencio** el frontend. Si los tipos no coinciden, el frontend **no compila**.

## 2. Flujo

```mermaid
flowchart LR
    A["DTOs en C#<br/>backend/"] -- "Microsoft.AspNetCore.OpenApi" --> B["contratos/openapi.json"]
    B -- "openapi-typescript" --> C["frontend/src/contratos/api.d.ts"]
    C --> D["Cliente HTTP tipado<br/>frontend/src/lib/api"]
```

| Pieza | Dónde | ¿Se edita a mano? |
|---|---|---|
| DTOs (`record`) | `backend/src/ManzanaShop.Api/Funcionalidades/**` | ✅ Sí (fuente de verdad) |
| `openapi.json` | `contratos/` | ❌ Generado |
| `api.d.ts` | `frontend/src/contratos/` | ❌ Generado |

## 3. Comandos

*(Ajustar si cambia la estructura final al crear los proyectos.)*

```powershell
# 1. Backend: generar el contrato (al compilar, con Microsoft.Extensions.ApiDescription.Server)
cd backend
dotnet build        # escribe ../contratos/openapi.json

# 2. Frontend: generar los tipos
cd ../frontend
npm run contratos   # openapi-typescript ../contratos/openapi.json -o src/contratos/api.d.ts

# 3. Verificar
npm run build
```

## 4. Reglas

1. Cambiaste un DTO o endpoint → **regeneras `openapi.json` y `api.d.ts` en el mismo commit**.
2. Actualizas [api.md](../04-backend/api.md) en el mismo commit.
3. Nunca se duplican tipos de la API a mano en el frontend.
4. Los nombres de los esquemas OpenAPI son los de los DTOs en C# (`EquipoPublicoDto`), así se reconocen en ambos lados.
5. Verificación automática en CI (GitHub Actions) que regenera el contrato y falla si hay diferencias con el versionado ([DEC-019](../06-decisiones/DEC-019-diseno-tecnico-base.md)).
