# DEC-003 — Backend con .NET 10 y minimal APIs

- **Estado:** Aceptada
- **Fecha:** 2026-12-09
- **Aprobada por:** dueño (contexto v5)

## Contexto
Se necesita una API con autenticación, validación, persistencia en PostgreSQL y firma de subidas a Cloudinary.

## Decisión
**.NET 10 (LTS, soporte hasta noviembre de 2028)**, C# 14, **ASP.NET Core minimal APIs** y **EF Core 10 + Npgsql**. Empaquetado con **Dockerfile**.

## Razón / detalle
- Versión LTS: tres años de soporte sin migraciones forzadas.
- Minimal APIs: poco código ceremonial, adecuado para una API pequeña.
- OpenAPI integrado en .NET 10 (base de los contratos compartidos, [DEC-011](DEC-011-contratos-compartidos.md)).
- EF Core con migraciones versionadas, incluida la carga de datos iniciales ([DEC-012](DEC-012-usuario-inicial.md), [DEC-018](DEC-018-tabla-de-modelos.md)).
- Dockerfile: portabilidad entre hostings.
- Preferencia y experiencia del dueño.

## Alternativas descartadas
- **Backend en Next.js (route handlers):** menos piezas, pero se pierde la separación de responsabilidades que el dueño quiere y las funciones de Vercel tienen límites en el plan gratis.
- **Controladores MVC:** más estructura de la necesaria para este tamaño.

## Consecuencias
- Requiere un hosting de contenedores aparte (Render, [DEC-022](DEC-022-render-backend.md); reemplaza [DEC-009](DEC-009-railway-etapa-inicial.md)).
- Dos lenguajes en el proyecto (C# y TypeScript), mitigado con contratos generados.
