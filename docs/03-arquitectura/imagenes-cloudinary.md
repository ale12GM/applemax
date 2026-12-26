# Imágenes — Cloudinary

> Última actualización: 2026-12-26

## 1. Decisión

Fotos en **Cloudinary** con **subida firmada desde el navegador**. El backend solo firma y guarda el `public_id`. Así las fotos no pasan por Vercel ni por el servidor ([DEC-005](../06-decisiones/DEC-005-cloudinary-subida-firmada.md)).

## 2. Subida

1. El panel pide una firma: `POST /backend/api/panel/fotos/firma`.
2. La API responde `{ cloudName, apiKey, timestamp, firma, carpeta }`. La firma se calcula con `ApiSecret` sobre `folder` y `timestamp` (y los demás parámetros firmados).
3. El navegador sube cada archivo directamente a `https://api.cloudinary.com/v1_1/{cloudName}/image/upload`.
4. Cloudinary responde con `public_id`, `width`, `height`, `format`.
5. El panel registra la foto: `POST /backend/api/panel/equipos/{id}/fotos` con `{ publicId, ancho, alto }`.

- Carpeta: `manzana-shop/equipos` (fotos) y `manzana-shop/tienda` (logo).
- **Sin límite de fotos** por equipo. La de orden 0 es la portada.
- Subida de varias fotos en paralelo con barra de progreso.
- Límite máximo: **15 MB por archivo**. Sin compresión previa en el navegador (Cloudinary optimiza la entrega con `f_auto,q_auto`).
- Validado con subida, asociación a equipo y eliminación en Cloudinary (cierre de [P-03](../07-pendientes/pendientes.md#cerrados)).

## 3. Entrega

Siempre con `f_auto,q_auto` (formato y calidad automáticos). Tamaños:

| Uso | Transformación | Notas |
|---|---|---|
| Miniatura (panel, galería) | `c_fill,w_160,h_160` | |
| Tarjeta | `c_limit,w_400` | Se pide `w_800` en pantallas de alta densidad. |
| Detalle | `c_limit,w_1200` | |
| Vista previa al compartir (Open Graph) | `c_pad,w_1200,h_630,b_white` | Imagen de la portada. |
| Logo | `c_limit,w_144` | |

Ejemplo:
```
https://res.cloudinary.com/{cloudName}/image/upload/f_auto,q_auto,c_limit,w_400/{public_id}
```

En Next.js se usa un **loader propio de Cloudinary** para `next/image` (o `<img>` con `srcset`), para no consumir la optimización de imágenes de Vercel.

## 4. Plan gratis

- 25 créditos al mes. 1 crédito = 1 GB de almacenamiento **o** 1 GB de transferencia **o** 1.000 transformaciones.
- Para ahorrar transformaciones se usa un conjunto **fijo** de tamaños (tabla anterior).
- El uso del plan (créditos consumidos y disponibles) se muestra en la pestaña **Cuenta** del panel, consultado por el backend vía la Admin API de Cloudinary (`GET /api/panel/cloudinary/uso`).

## 5. Eliminación

Al eliminar una foto o un equipo, el borrado es **definitivo** (previa confirmación en el panel) y el backend también elimina las imágenes correspondientes en **Cloudinary** mediante la API de administración para no consumir almacenamiento innecesario.
