# DEC-005 — Imágenes en Cloudinary con subida firmada desde el navegador

- **Estado:** Aceptada
- **Fecha:** 2026-12-09
- **Aprobada por:** dueño (contexto v5)

## Contexto
Cada equipo puede tener fotos ilimitadas tomadas con el celular (pesadas, a veces HEIC). Vercel y Render gratis tienen límites de ancho de banda y tamaño de petición.

## Decisión
Las fotos se guardan en **Cloudinary**. El navegador sube los archivos **directamente** a Cloudinary con una **firma** generada por el backend; el backend solo guarda el `public_id`. La entrega usa formato y calidad automáticos y un conjunto fijo de tamaños.

## Razón / detalle
- Las fotos **no pasan por Vercel ni por el servidor**: no consumen su ancho de banda ni su tiempo de ejecución.
- La firma impide que terceros suban a la cuenta (el `ApiSecret` nunca sale del backend).
- Cloudinary convierte formatos (HEIC → WebP/AVIF) y redimensiona al vuelo.
- Plan gratis de 25 créditos al mes, suficiente para un catálogo de una tienda.

## Alternativas descartadas
- **Subir a la API y guardar en disco o en la BD:** consume recursos del servidor y requiere disco persistente.
- **Optimización de imágenes de Vercel:** límite bajo en el plan gratis.
- **Subida sin firma (unsigned preset):** cualquiera con el preset podría subir archivos.

## Consecuencias
- Dependencia de un servicio externo; si cambia el plan gratuito habría que migrar.
- ⚠️ Probar HEIC real ([P-03](../07-pendientes/pendientes.md#p-03)). Límite de tamaño ([P-07](../07-pendientes/pendientes.md#p-07)) y borrado definitivo ([P-09](../07-pendientes/pendientes.md#p-09)) cerrados.
