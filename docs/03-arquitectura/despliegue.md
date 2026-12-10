# Despliegue

> Última actualización: 2026-12-10

## 1. Entornos

| Entorno | Frontend | Backend + BD | Rama |
|---|---|---|---|
| Local | `npm run dev` (localhost:3000) | `dotnet run` (localhost:5080) + PostgreSQL local | cualquiera |
| Vista previa | Vercel Preview (URL automática) | ⚠️ Railway, servicio de desarrollo o el mismo de producción ([P-01](../07-pendientes/pendientes.md#p-01)) | `develop` y `feature/*` |
| Producción | Vercel Production (dominio `*.vercel.app`) | Railway | `main` |

## 2. Frontend — Vercel

- Proyecto conectado al repositorio. **Root Directory: `frontend`**.
- Plan **Hobby (gratis)**. El dueño asume el riesgo por uso comercial; si hay problemas se cambia el hosting del frontend ([DEC-006](../06-decisiones/DEC-006-vercel-plan-gratis.md)).
- Dominio: el que entregue Vercel.
- Node: 24 (configurado en el proyecto de Vercel y en `frontend/package.json` → `engines`).
- Rewrite en `next.config.ts`:

```ts
// Propuesta ⚠️ — forma final al crear el proyecto
async rewrites() {
  return [{ source: "/backend/:ruta*", destination: `${process.env.API_URL}/:ruta*` }];
}
```

### Variables de entorno (Vercel)

| Variable | Ejemplo | Uso |
|---|---|---|
| `API_URL` | `https://manzana-api.up.railway.app` | Destino del rewrite y llamadas desde el servidor. **No** es pública. |
| `NEXT_PUBLIC_SITIO_URL` | `https://manzana-shop.vercel.app` | URLs absolutas (Open Graph, link del catálogo, mensaje de WhatsApp). |
| `NEXT_PUBLIC_CLOUDINARY_CLOUD_NAME` | `manzana-shop` | Construir URLs de imágenes. |

## 3. Backend y base de datos — Railway

- **Railway por el momento** para la etapa inicial; para producción se volverá a evaluar otra plataforma o un plan pago ([DEC-009](../06-decisiones/DEC-009-railway-etapa-inicial.md), [P-01](../07-pendientes/pendientes.md#p-01)).
- Servicio desde el repositorio con **Root Directory `backend`** y su `Dockerfile` (Railway construye la imagen en sus servidores; no se necesita Docker local).
- PostgreSQL gestionado por Railway. ⚠️ Versión según lo que ofrezca ([P-15](../07-pendientes/pendientes.md#p-15)).
- Plan gratis: poco crédito y el servicio se duerme sin tráfico (la primera visita tras un rato puede tardar). Plan Hobby: USD 5 al mes.
- Las migraciones de EF Core se aplican automáticamente al iniciar la API ([DEC-019](../06-decisiones/DEC-019-diseno-tecnico-base.md)).

### Variables de entorno (Railway)

| Variable | Uso |
|---|---|
| `ConnectionStrings__Principal` | Cadena de conexión a PostgreSQL. |
| `Cloudinary__CloudName` | Nombre de la cuenta de Cloudinary. |
| `Cloudinary__ApiKey` | Clave pública de Cloudinary. |
| `Cloudinary__ApiSecret` | **Secreta.** Solo para firmar subidas. |
| `ASPNETCORE_ENVIRONMENT` | `Production`. |
| `ASPNETCORE_HTTP_PORTS` | Puerto que asigna Railway (`PORT`). |

## 4. Cloudinary

Cuenta en plan gratis (25 créditos al mes). Carpeta `manzana-shop/`. Ver [imagenes-cloudinary.md](imagenes-cloudinary.md).

## 5. Flujo de publicación

```mermaid
flowchart LR
    F["feature/*"] -- "merge" --> D["develop"]
    D -- "Vercel Preview" --> PV["URL de vista previa"]
    D -- "merge cuando está estable" --> M["main"]
    M -- "Vercel Production + Railway" --> PR["Producción"]
    H["hotfix/*"] -- "merge" --> M
    H -- "merge" --> D
```

Detalle de ramas en [flujo-git.md](../08-desarrollo/flujo-git.md).
