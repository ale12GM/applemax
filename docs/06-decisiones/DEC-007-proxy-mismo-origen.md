# DEC-007 — Mismo origen con rewrites `/backend/*`

- **Estado:** Aceptada
- **Fecha:** 2026-12-09
- **Aprobada por:** dueño (contexto v5)

## Contexto
El frontend (Vercel) y la API (Railway) viven en dominios distintos. Llamar a la API desde el navegador implicaría CORS y cookies de terceros, que Safari bloquea.

## Decisión
El navegador llama siempre a `/backend/...` en el dominio de Vercel; un **rewrite** de Next.js lo reenvía a la API. La cookie de sesión queda en el dominio de Vercel.

## Razón / detalle
- Las cookies son de **primera parte** (`SameSite=Lax`, `HttpOnly`): funcionan en Safari/iOS sin trucos.
- Sin configuración de CORS.
- La URL real de la API no se expone en el código del navegador.

## Alternativas descartadas
- **Llamadas directas con CORS y cookies cross-site:** Safari las bloquea por defecto.
- **Token JWT en `localStorage`:** expuesto a XSS y más complejo de renovar.
- **Dominio propio con subdominios:** posible, pero hoy no hay dominio propio ([DEC-006](DEC-006-vercel-plan-gratis.md)).

## Consecuencias
- Cada petición del panel pasa por Vercel (latencia mínima extra; consumo bajo).
- Las fotos no pasan por el rewrite (van directo a Cloudinary).
