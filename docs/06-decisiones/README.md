# Decisiones

> Última actualización: 2026-12-22

Registro de decisiones del proyecto. Cada decisión es un archivo `DEC-xxx-titulo.md`.

## Estados

| Estado | Significado |
|---|---|
| ⚠️ Propuesta | Planteada, **pendiente de aprobación del dueño**. No se implementa. |
| Aceptada | Aprobada por el dueño. |
| Reemplazada por DEC-yyy | Ya no rige; se conserva como historial. |
| Rechazada | El dueño la descartó; se conserva para no volver a discutirla. |

**Solo el dueño** cambia una decisión de `⚠️ Propuesta` a `Aceptada`.

## Plantilla

```markdown
# DEC-xxx — Título

- **Estado:** ⚠️ Propuesta | Aceptada | Reemplazada por DEC-yyy | Rechazada
- **Fecha:** AAAA-MM-DD
- **Aprobada por:** (dueño, fecha)

## Contexto
Qué problema o necesidad origina la decisión.

## Decisión
Qué se decidió, en una o dos frases.

## Razón / detalle
Por qué se eligió esta opción. Datos, comparaciones, criterios.

## Alternativas descartadas
- Opción A — por qué no.

## Consecuencias
Lo que implica: ventajas, costos, riesgos asumidos y trabajo que genera.
```

## Índice

| ID | Decisión | Estado |
|---|---|---|
| [DEC-001](DEC-001-monorepo.md) | Un solo repositorio (monorepo) | Aceptada |
| [DEC-002](DEC-002-frontend-nextjs.md) | Frontend con Next.js 16, React 19, TypeScript y Tailwind 4 | Aceptada |
| [DEC-003](DEC-003-backend-dotnet.md) | Backend con .NET 10 y minimal APIs | Aceptada |
| [DEC-004](DEC-004-postgresql.md) | Base de datos PostgreSQL 17 | Aceptada |
| [DEC-005](DEC-005-cloudinary-subida-firmada.md) | Imágenes en Cloudinary con subida firmada | Aceptada |
| [DEC-006](DEC-006-vercel-plan-gratis.md) | Frontend en Vercel plan gratis | Aceptada |
| [DEC-007](DEC-007-proxy-mismo-origen.md) | Mismo origen con rewrites `/backend/*` | Aceptada |
| [DEC-008](DEC-008-venta-por-whatsapp.md) | Venta por WhatsApp, sin carrito ni pagos | Aceptada |
| [DEC-009](DEC-009-railway-etapa-inicial.md) | Railway para backend y BD en la etapa inicial | Reemplazada por DEC-022 |
| [DEC-022](DEC-022-render-backend.md) | Render para el backend en reemplazo de Railway | Aceptada |
| [DEC-010](DEC-010-todo-en-espanol.md) | Todo en español, incluido el código | Aceptada |
| [DEC-011](DEC-011-contratos-compartidos.md) | Contratos compartidos con OpenAPI | Aceptada |
| [DEC-012](DEC-012-usuario-inicial.md) | Usuario inicial por migración con cambio obligatorio | Aceptada |
| [DEC-013](DEC-013-flujo-de-ramas.md) | Ramas main, develop, feature y hotfix | Aceptada |
| [DEC-014](DEC-014-pruebas-con-postgresql-local.md) | Pruebas de integración con PostgreSQL local | Aceptada |
| [DEC-015](DEC-015-colores-personalizables-por-modo.md) | Colores personalizables por modo y ajustes de paleta | Aceptada |
| [DEC-016](DEC-016-precios-solo-usd.md) | Precios solo en USD | Reemplazada por DEC-020 |
| [DEC-017](DEC-017-datos-privados.md) | IMEI y código interno privados | Aceptada (actualizada por DEC-021) |
| [DEC-021](DEC-021-eliminar-codigo-interno.md) | Eliminar código interno de equipos | Aceptada |
| [DEC-018](DEC-018-tabla-de-modelos.md) | Tabla de modelos editable desde iPhone 11 | Aceptada |
| [DEC-019](DEC-019-diseno-tecnico-base.md) | Diseño técnico base (cierre de P-17) | Aceptada |
| [DEC-020](DEC-020-personalizacion-moneda-whatsapp-filtros.md) | Personalización de WhatsApp, visualización opcional en Bs., filtros avanzados y mensajes genéricos | Aceptada |
