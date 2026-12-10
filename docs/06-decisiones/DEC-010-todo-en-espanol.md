# DEC-010 — Todo en español, incluido el código

- **Estado:** Aceptada
- **Fecha:** 2026-12-10
- **Aprobada por:** dueño, 2026-12-10

## Contexto
Hay que elegir el idioma de la documentación, la interfaz y los identificadores del código.

## Decisión
**Todo en español**: documentación, interfaz, mensajes, commits **y código** (clases, propiedades, tablas, columnas, endpoints, rutas, componentes). Identificadores **sin tildes ni ñ** (`Contrasena`, `Bateria`). Lo que pertenece al framework se queda en inglés (`DbContext`, `useState`, `page.tsx`).

## Razón / detalle
- El dueño y el vendedor hablan español; el dominio (equipos, condición, batería, reservado) se lee igual en el código que en la interfaz y la documentación.
- Sin tildes ni ñ para evitar problemas de codificación, herramientas y URLs.
- Se mantienen las convenciones de cada lenguaje (PascalCase en C#, camelCase en TS/JSON, snake_case en PostgreSQL).

## Alternativas descartadas
- **Código en inglés y documentación en español:** habitual en la industria, pero el dueño prefiere coherencia total de idioma.

## Consecuencias
- Se mezclan nombres del framework (inglés) con los propios (español); es esperado.
- Reglas detalladas en [convenciones-codigo.md](../08-desarrollo/convenciones-codigo.md) y en los `AGENTS.md`.
