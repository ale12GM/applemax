# Flujo de Git

> Última actualización: 2026-12-10 · Decisión: [DEC-013](../06-decisiones/DEC-013-flujo-de-ramas.md)

## 1. Ramas

| Rama | Sale de | Vuelve a | Para qué | Despliegue |
|---|---|---|---|---|
| `main` | — | — | Lo que está en **producción**. Siempre estable. | Vercel Production + Railway |
| `develop` | `main` | `main` | **Integración**: aquí se juntan las funcionalidades terminadas. | Vercel Preview |
| `feature/<nombre>` | `develop` | `develop` | Cada funcionalidad o cambio. | Vercel Preview (opcional) |
| `hotfix/<nombre>` | `main` | `main` **y** `develop` | Arreglo **urgente** en producción. | Producción al fusionar |

- Nombres en kebab-case y en español: `feature/filtro-capacidad`, `hotfix/precio-mal-formateado`.
- No se hace commit directo en `main`. En `develop`, solo cambios triviales (documentación menor).

```mermaid
gitGraph
    commit id: "inicio"
    branch develop
    checkout develop
    branch feature/catalogo
    checkout feature/catalogo
    commit id: "feat: tarjetas"
    checkout develop
    merge feature/catalogo
    checkout main
    merge develop tag: "v0.1.0"
```

> Si el diagrama no se ve, el flujo es: `feature/*` → `develop` → `main`; `hotfix/*` → `main` + `develop`.

## 2. Commits

Formato: `<prefijo>: <descripción en español, en minúscula e imperativo>`

| Prefijo | Uso | Ejemplo |
|---|---|---|
| `feat:` | Funcionalidad nueva | `feat: agregar filtro por capacidad en el catálogo` |
| `fix:` | Corrección de error | `fix: ocultar equipos vendidos en la búsqueda` |
| `docs:` | Solo documentación | `docs: documentar flujo de subida de fotos` |
| `refactor:` | Cambio interno sin cambiar comportamiento | `refactor: extraer cálculo de contraste` |
| `chore:` | Configuración, dependencias, herramientas | `chore: actualizar Next.js a 16.1` |
| `test:` | Pruebas | `test: verificar que la API pública no expone el IMEI` |

- Referenciar requisitos si aplica: `feat: cambio rápido de estado (RF-16)`.
- Un commit = un cambio coherente (código + docs + contrato juntos).

## 3. Versiones

Etiquetas en `main` con versión semántica: `v0.1.0`, `v1.0.0`. La `v1.0.0` es el primer lanzamiento al vendedor.
