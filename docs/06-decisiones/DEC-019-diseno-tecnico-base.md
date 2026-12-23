# DEC-019 — Diseño técnico base (cierre de P-17)

- **Estado:** Aceptada
- **Fecha:** 2026-12-10
- **Aprobada por:** dueño, 2026-12-10

## Contexto
Al establecer la documentación base se propusieron detalles técnicos concretos (estructura de carpetas, endpoints, tipos de base de datos, política de contraseñas, caché, herramientas y CI) agrupados en el pendiente `P-17`. Para iniciar la Fase 1 de implementación era necesario aprobarlos explícitamente.

## Decisión
Se aprueba el diseño técnico base en 11 bloques:

1. **Estructura de carpetas:** backend organizado por cortes verticales (`Dominio/`, `Datos/`, `Funcionalidades/*`, `Comun/`, `pruebas/`); frontend en Next.js App Router (`src/app/(publico)`, `src/app/panel`, `src/componentes/{catalogo,panel,navegacion,ui}`, `src/lib/`, `src/contratos/`, `src/estilos/`, `pruebas/`).
2. **Endpoints y DTOs:** rutas `/api/publico/*`, `/api/autenticacion/*` y `/api/panel/*`, errores `ProblemDetails` en español y DTOs separados (`TarjetaEquipoDto`, `EquipoPublicoDto`, `EquipoPanelDto`).
3. **Esquema de datos:** tipos, longitudes e índices de [modelo-de-datos.md](../04-backend/modelo-de-datos.md), incluyendo validación de 15 dígitos con dígito de control **Luhn** para el IMEI cuando se informa.
4. **Contraseñas:** hash con `PasswordHasher` de ASP.NET Core Identity (PBKDF2 con sal) y longitud mínima de 8 caracteres.
5. **Migraciones:** aplicadas automáticamente al iniciar la API (`MigrateAsync()`).
6. **Caché y filtros:** páginas públicas con revalidación de 60 s; filtros de búsqueda reflejados en la URL (`?q=&capacidad=...`).
7. **Gestión de modelos:** acceso mediante botón secundario "Modelos" en la pestaña **Equipos** que lleva a `/panel/modelos`.
8. **Filtro de precio máximo:** `Sin límite`, `400`, `600`, `800`, `1000`, `1200`, `1500` y `1800` USD (ampliado sobre el prototipo para cubrir modelos Pro Max recientes).
9. **Herramientas UI y dev:** iconos con **Lucide**, formato/lint en frontend con **ESLint + Prettier**, y exploración de OpenAPI en desarrollo con **Scalar**.
10. **Encabezados de seguridad en Next.js:** `X-Content-Type-Options: nosniff`, `Referrer-Policy: strict-origin-when-cross-origin` y `X-Frame-Options: DENY`.
11. **CI con GitHub Actions:** ejecución automática de pruebas (backend y frontend) y verificación de sincronización entre `contratos/openapi.json` y `frontend/src/contratos/api.d.ts`.

## Razón / detalle
- Cortes verticales en .NET reducen la fricción al agregar funcionalidades y mantienen cada endpoint cerca de sus DTOs y validadores.
- Separar `*PublicoDto` y `*PanelDto` garantiza por compilación que `imei` y `codigoInterno` nunca se filtren.
- `PasswordHasher` viene integrado en ASP.NET Core sin dependencias externas.
- Validar Luhn evita errores de tipeo al registrar un IMEI real.
- Revalidar cada 60 s equilibra frescura del catálogo y consumo mínimo en Vercel/Render.
- Lucide coincide con el estilo de trazo lineal (1,8 px) del prototipo.
- GitHub Actions evita fusionar cambios con contratos desactualizados o pruebas rotas.

## Alternativas descartadas
- **Arquitectura en capas tradicionales (Controllers/Services/Repositories):** más ceremonia para una API pequeña con minimal APIs.
- **Tope de 1200 USD en el filtro de precio:** dejaría fuera opciones útiles para iPhone 16/17 Pro Max.
- **Swagger UI clásico:** Scalar ofrece una interfaz más moderna y ligera para OpenAPI en .NET 10.

## Consecuencias
- Queda cerrado el pendiente `P-17` y despejada la definición técnica para la Fase 1 (`feature/estructura-base`).
- Al aprobarse `DEC-019` seguían abiertos `P-01` a `P-16`, `P-18` y `P-19`; posteriormente fueron cerrados y actualmente solo queda abierto `P-03` (ver [pendientes.md](../07-pendientes/pendientes.md)).
