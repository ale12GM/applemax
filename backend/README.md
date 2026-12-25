# backend/ — API de Manzana Shop

API REST en **.NET 10** (C# 14, ASP.NET Core minimal APIs, EF Core 10 + Npgsql) sobre **PostgreSQL 17**.

> Última actualización: 2026-12-24 · Estado: 🟢 Backend v1 completo (Partes 1, 2 y 3: autenticación/cuenta, panel completo, Cloudinary/fotos y catálogo público).

## Estructura prevista

```
backend/
├─ ManzanaShop.slnx
├─ Dockerfile                       Imagen para Render
├─ src/
│  └─ ManzanaShop.Api/
│     ├─ Program.cs
│     ├─ Dominio/                   Entidades y enumeraciones (Equipo, FotoEquipo, Modelo, Tienda, Usuario)
│     ├─ Datos/                     ContextoBd (DbContext), configuraciones EF y Migraciones/
│     ├─ Funcionalidades/           Un subdirectorio por área (cortes verticales)
│     │  ├─ Publico/                Endpoints públicos (catálogo, detalle, tienda)
│     │  ├─ Autenticacion/
│     │  ├─ Equipos/
│     │  ├─ Fotos/
│     │  ├─ Modelos/
│     │  ├─ Tienda/
│     │  └─ Cuenta/
│     └─ Comun/                     Validación, errores, utilidades
└─ pruebas/
   └─ ManzanaShop.Api.Pruebas/      xUnit + WebApplicationFactory contra PostgreSQL local
```

## Cómo se ejecuta

```powershell
cd backend
dotnet build                                  # compila y regenera ../contratos/openapi.json
dotnet run --project src/ManzanaShop.Api      # http://localhost:5080
dotnet run --project src/ManzanaShop.Api -- generar-hash
dotnet test                                   # usa la base manzana_shop_pruebas
```

Configuración y secretos: [docs/08-desarrollo/entorno-local.md](../docs/08-desarrollo/entorno-local.md).

## Documentos relacionados

- [Modelo de datos](../docs/04-backend/modelo-de-datos.md)
- [API](../docs/04-backend/api.md)
- [Seguridad](../docs/03-arquitectura/seguridad.md)
- [Pruebas](../docs/08-desarrollo/pruebas.md)
