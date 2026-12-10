# DEC-006 — Frontend en Vercel plan gratis

- **Estado:** Aceptada
- **Fecha:** 2026-12-09
- **Aprobada por:** dueño (contexto v5)

## Contexto
Se busca costo cero para el frontend y despliegue simple de Next.js.

## Decisión
Desplegar el frontend en **Vercel, plan Hobby (gratis)**, con el dominio `*.vercel.app` que entregue Vercel.

## Razón / detalle
- Vercel es la plataforma nativa de Next.js: despliegue automático por rama y vistas previas por cada push.
- Costo cero.
- Si hay problemas, el frontend es Next.js estándar y se puede mover a otro hosting.

## Alternativas descartadas
- **Vercel Pro (USD 20/mes):** innecesario por ahora.
- **Netlify / Cloudflare Pages:** viables, pero con soporte de Next.js menos directo.

## Consecuencias
- ⚠️ **Riesgo asumido por el dueño:** los términos del plan Hobby restringen el uso comercial. Si Vercel lo objeta, se cambia el hosting del frontend o se pasa a un plan pago.
- Sin dominio propio por ahora.
