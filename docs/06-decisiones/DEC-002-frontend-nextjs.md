# DEC-002 — Frontend con Next.js 16, React 19, TypeScript y Tailwind CSS 4

- **Estado:** Aceptada
- **Fecha:** 2026-12-09
- **Aprobada por:** dueño (contexto v5; Node 24 confirmado el 2026-12-10)

## Contexto
Se necesita un catálogo público rápido, que se vea bien al compartirlo en WhatsApp (vista previa con foto), y un panel interactivo.

## Decisión
**Next.js 16** (App Router, línea LTS activa) + **React 19** + **TypeScript** + **Tailwind CSS 4**, sobre **Node 24 LTS** (mínimo aceptado: 22).

## Razón / detalle
- Renderizado en servidor: el HTML del catálogo y del detalle llega listo, con metadatos Open Graph para la vista previa en WhatsApp.
- Despliegue nativo en Vercel.
- TypeScript permite usar los tipos generados del contrato OpenAPI y detectar desincronizaciones al compilar.
- Tailwind 4 con variables CSS facilita los colores personalizables por la tienda.
- Elegidas por estabilidad y soporte largo.

## Alternativas descartadas
- **SPA pura (Vite + React):** sin renderizado en servidor; peor vista previa al compartir y peor primera carga.
- **Blazor (.NET):** unificaría el lenguaje, pero con peor ecosistema de UI, mayor peso inicial y sin el hosting gratuito de Vercel.

## Consecuencias
- Hay que mantener Node 24 en local y en Vercel (`.nvmrc`, `engines`).
- Se evita la optimización de imágenes de Vercel (límite del plan gratis); se usa Cloudinary ([DEC-005](DEC-005-cloudinary-subida-firmada.md)).
