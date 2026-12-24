# Entorno local

> Última actualización: 2026-12-24

## 1. Requisitos

| Herramienta | Versión | Verificar |
|---|---|---|
| Node.js | **24 LTS** (mínimo aceptado 22) — ver `.nvmrc` | `node --version` |
| .NET SDK | **10** | `dotnet --list-sdks` |
| PostgreSQL | **17**, corriendo localmente | `psql --version` |
| Git | 2.4x o superior | `git --version` |
| Docker | No necesario ([P-05](../07-pendientes/pendientes.md#p-05) cerrado) | — |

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
# El UserSecretsId (manzana-shop-api-local) ya está en el .csproj
dotnet user-secrets set "ConnectionStrings:Principal" "Host=localhost;Port=5433;Database=manzana_shop;Username=manzana;Password=<tu-contrasena>"
dotnet user-secrets set "ConnectionStrings:Pruebas"   "Host=localhost;Port=5433;Database=manzana_shop_pruebas;Username=manzana;Password=<tu-contrasena>"
dotnet user-secrets set "Jwt:ClaveSecreta" "<clave-aleatoria-minimo-32-caracteres>"
dotnet user-secrets set "Cloudinary:CloudName" "<...>"
dotnet user-secrets set "Cloudinary:ApiKey"    "<...>"
dotnet user-secrets set "Cloudinary:ApiSecret" "<...>"
```

> Nota: en esta PC PostgreSQL 17 escucha en el puerto **`5433`** (si en otra máquina usa el puerto por defecto, cambiar a `Port=5432`).

Activar la contraseña del usuario inicial `admin` (la migración guarda el marcador `PENDIENTE_CONFIGURAR`, sin contraseñas en el repo):
```powershell
dotnet run --project backend/src/ManzanaShop.Api -- generar-hash
# luego ejecutar en PostgreSQL:
# UPDATE usuarios SET hash_contrasena = '<hash>', debe_cambiar_contrasena = true WHERE id = 1;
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
