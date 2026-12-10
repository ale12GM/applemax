# Manzana Shop

Catálogo web de iPhones nuevos y usados para la tienda **Manzana Shop**. Un único vendedor administra los equipos desde un panel privado y comparte un catálogo público por link. La venta se cierra por **WhatsApp** (no hay carrito ni pagos en línea).

> Última actualización: 2026-12-10

## Estado del proyecto

🟡 **Etapa de bases**: documentación y estructura del repositorio. Todavía no hay código de aplicación.

## Stack

| Capa | Tecnología |
|---|---|
| Frontend | Next.js 16 + React 19 + TypeScript + Tailwind CSS 4 (hosting: Vercel) |
| Backend | .NET 10 (C# 14), ASP.NET Core minimal APIs, EF Core 10 + Npgsql (hosting: Railway, Docker) |
| Base de datos | PostgreSQL 17 |
| Imágenes | Cloudinary (subida firmada desde el navegador) |
| Contratos | OpenAPI generado por el backend → tipos TypeScript con openapi-typescript |
| Pruebas | xUnit (backend) · Vitest y Playwright (frontend) |

## Estructura del repositorio (monorepo)

```
applemax/
├─ AGENTS.md          Reglas para asistentes de IA (leer primero)
├─ README.md          Este archivo
├─ .nvmrc             Versión de Node (24 LTS)
├─ backend/           API .NET 10 (ver backend/README.md)
├─ frontend/          Aplicación Next.js (ver frontend/README.md)
├─ contratos/         openapi.json generado por el backend (fuente de los tipos del frontend)
└─ docs/              Documentación completa (empezar por docs/README.md)
```

## Documentación

Toda la documentación está en [`docs/`](docs/README.md). Puntos de entrada:

- [Visión y alcance](docs/01-producto/vision-y-alcance.md)
- [Requisitos funcionales](docs/01-producto/requisitos-funcionales.md)
- [Arquitectura](docs/03-arquitectura/vision-general.md)
- [Decisiones](docs/06-decisiones/README.md)
- [Pendientes](docs/07-pendientes/pendientes.md)
- [Entorno local](docs/08-desarrollo/entorno-local.md)

## Requisitos de desarrollo

- Node.js **24 LTS** (mínimo aceptado 22)
- .NET SDK **10**
- PostgreSQL **17** corriendo localmente
- Git

Detalle en [entorno-local.md](docs/08-desarrollo/entorno-local.md).

## Convención de marcas

- Sin marca: **confirmado** por el dueño.
- ⚠️: **propuesta o pendiente**. No se implementa sin autorización del dueño. Ver [pendientes](docs/07-pendientes/pendientes.md).
