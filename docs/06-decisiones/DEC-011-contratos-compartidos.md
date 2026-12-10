# DEC-011 — Contratos compartidos con OpenAPI

- **Estado:** Aceptada
- **Fecha:** 2026-12-10
- **Aprobada por:** dueño, 2026-12-10

## Contexto
Backend en C# y frontend en TypeScript. Si se escriben los tipos de los DTOs a mano en ambos lados, tarde o temprano se desincronizan y fallan en producción sin aviso.

## Decisión
El backend es la **fuente de verdad**: genera `contratos/openapi.json` (versionado). El frontend genera `src/contratos/api.d.ts` con **openapi-typescript**. Un cambio de DTO se acompaña de la regeneración de ambos archivos **en el mismo commit**.

## Razón / detalle
- Si el contrato cambia y el frontend no se adapta, **TypeScript no compila**: el error aparece antes de desplegar.
- OpenAPI viene integrado en .NET 10.
- Versionar `openapi.json` deja ver en cada commit qué cambió en la API.
- Posible verificación en CI más adelante.

## Alternativas descartadas
- **Tipos escritos a mano en ambos lados:** se desincronizan.
- **Generadores de cliente completo (NSwag, Kiota):** más pesados; con tipos más un cliente `fetch` liviano alcanza.

## Consecuencias
- Disciplina: recordar `npm run contratos` tras cambiar DTOs (documentado en los `AGENTS.md`).
- Procedimiento: [contratos-compartidos.md](../08-desarrollo/contratos-compartidos.md).
