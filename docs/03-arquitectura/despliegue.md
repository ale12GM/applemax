# Despliegue

> Última actualización: 2026-12-22

## 1. Entornos

| Entorno | Frontend | Backend + BD | Rama |
|---|---|---|---|
| Local | `npm run dev` (localhost:3000) | `dotnet run` (localhost:5080) + PostgreSQL local | cualquiera |
| Vista previa | Vercel Preview (URL automática) | Render (servicio de desarrollo o el mismo de producción) | `develop` y `feature/*` |
| Producción | Vercel Production (dominio `*.vercel.app`) | Render | `main` |

## 2. Frontend — Vercel

- Proyecto conectado al repositorio. **Root Directory: `frontend`**.
- Plan **Hobby (gratis)**. El dueño asume el riesgo por uso comercial; si hay problemas se cambia el hosting del frontend ([DEC-006](../06-decisiones/DEC-006-vercel-plan-gratis.md)).
- Dominio: el que entregue Vercel.
- Node: 24 (configurado en el proyecto de Vercel y en `frontend/package.json` → `engines`).
- Rewrite en `next.config.ts`:

```ts
// Forma de referencia — ajustar al crear el proyecto
async rewrites() {
  return [{ source: "/backend/:ruta*", destination: `${process.env.API_URL}/:ruta*` }];
}
```

### Variables de entorno (Vercel)

| Variable | Ejemplo | Uso |
|---|---|---|
| `API_URL` | `https://manzana-api.onrender.com` | Destino del rewrite y llamadas desde el servidor. **No** es pública. |
| `NEXT_PUBLIC_SITIO_URL` | `https://manzana-shop.vercel.app` | URLs absolutas (Open Graph, link del catálogo, mensaje de WhatsApp). |
| `NEXT_PUBLIC_CLOUDINARY_CLOUD_NAME` | `manzana-shop` | Construir URLs de imágenes. |

## 3. Backend y base de datos — Render

- **Render** para el backend ([DEC-022](../06-decisiones/DEC-022-render-backend.md), reemplaza [DEC-009](../06-decisiones/DEC-009-railway-etapa-inicial.md)).
- Servicio web desde el repositorio con **Root Directory `backend`** y su `Dockerfile` (Render construye la imagen en sus servidores; no se necesita Docker local).
- PostgreSQL gestionado: usar versión **17** si está disponible; si no, la versión compatible con Npgsql. *(Nota: el plan gratuito de PostgreSQL en Render expira a los 30 días; para producción evaluar un plan pago o una base persistente externa.)*
- En el plan gratis el servicio web se duerme sin tráfico (la primera visita tras un rato puede tardar unos segundos).
- Las migraciones de EF Core se aplican automáticamente al iniciar la API ([DEC-019](../06-decisiones/DEC-019-diseno-tecnico-base.md)).

### Variables de entorno (Render)

| Variable | Uso |
|---|---|
| `ConnectionStrings__Principal` | Cadena de conexión a PostgreSQL. |
| `Cloudinary__CloudName` | Nombre de la cuenta de Cloudinary. |
| `Cloudinary__ApiKey` | Clave pública de Cloudinary. |
| `Cloudinary__ApiSecret` | **Secreta.** Solo para firmar subidas, borrar fotos y consultar uso. |
| `Jwt__ClaveSecreta` | **Secreta.** Clave de firma para tokens JWT (mínimo 32 caracteres aleatorios). |
| `ASPNETCORE_ENVIRONMENT` | `Production`. |
| `ASPNETCORE_HTTP_PORTS` | Puerto que asigna Render (`PORT`). |

## 4. Cloudinary

Cuenta en plan gratis (25 créditos al mes). Carpeta `manzana-shop/`. Ver [imagenes-cloudinary.md](imagenes-cloudinary.md).

## 5. Flujo de publicación

```mermaid
flowchart LR
    F["feature/*"] -- "merge" --> D["develop"]
    D -- "Vercel Preview" --> PV["URL de vista previa"]
    D -- "merge cuando está estable" --> M["main"]
    M -- "Vercel Production + Render" --> PR["Producción"]
    H["hotfix/*"] -- "merge" --> M
    H -- "merge" --> D
```

Detalle de ramas en [flujo-git.md](../08-desarrollo/flujo-git.md).
