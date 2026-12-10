# Entorno local

> Última actualización: 2026-12-10

## 1. Requisitos

| Herramienta | Versión | Verificar |
|---|---|---|
| Node.js | **24 LTS** (mínimo aceptado 22) — ver `.nvmrc` | `node --version` |
| .NET SDK | **10** | `dotnet --list-sdks` |
| PostgreSQL | **17**, corriendo localmente | `psql --version` |
| Git | 2.4x o superior | `git --version` |
| Docker | No necesario por ahora ⚠️ [P-05](../07-pendientes/pendientes.md#p-05) | — |

Herramientas globales:
```powershell
dotnet tool install --global dotnet-ef
```

## 2. Base de datos (PostgreSQL local)

Se usa el PostgreSQL que ya corre en tu PC. **No se necesita `docker-compose`.**

```sql
-- Ejecutar una sola vez con psql como superusuario
CREATE USER manzana WITH PASSWORD '<elige-una-contrasena>';
CREATE DATABASE manzana_shop OWNER manzana;          -- desarrollo
CREATE DATABASE manzana_shop_pruebas OWNER manzana;  -- pruebas de integración (se recrea en cada ejecución)
```

## 3. Backend

Secretos con **user-secrets** (nunca en `appsettings.json` ni en Git):

```powershell
cd backend/src/ManzanaShop.Api
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:Principal" "Host=localhost;Port=5432;Database=manzana_shop;Username=manzana;Password=<...>"
dotnet user-secrets set "ConnectionStrings:Pruebas"   "Host=localhost;Port=5432;Database=manzana_shop_pruebas;Username=manzana;Password=<...>"
dotnet user-secrets set "Cloudinary:CloudName" "<...>"
dotnet user-secrets set "Cloudinary:ApiKey"    "<...>"
dotnet user-secrets set "Cloudinary:ApiSecret" "<...>"
```

Ejecutar:
```powershell
cd backend
dotnet ef database update --project src/ManzanaShop.Api
dotnet run --project src/ManzanaShop.Api        # http://localhost:5080
```

## 4. Frontend

Archivo `frontend/.env.local` (ignorado por Git; habrá un `.env.ejemplo` versionado):
```
API_URL=http://localhost:5080
NEXT_PUBLIC_SITIO_URL=http://localhost:3000
NEXT_PUBLIC_CLOUDINARY_CLOUD_NAME=<...>
```

Ejecutar:
```powershell
cd frontend
npm install
npm run dev        # http://localhost:3000
```

## 5. Orden habitual de trabajo

1. PostgreSQL corriendo (ya lo está en tu PC).
2. `dotnet run` en `backend/`.
3. `npm run dev` en `frontend/`.
4. Si cambiaste DTOs: `npm run contratos` ([contratos-compartidos.md](contratos-compartidos.md)).
