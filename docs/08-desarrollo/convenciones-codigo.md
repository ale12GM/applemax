# Convenciones de código

> Última actualización: 2026-12-10 · Decisión: [DEC-010](../06-decisiones/DEC-010-todo-en-espanol.md)

## 1. Idioma

**Todo en español**, incluido el código: clases, propiedades, variables, tablas, columnas, endpoints, rutas, componentes, mensajes y commits.

**Excepción:** lo que pertenece al lenguaje, framework o librerías se queda como está: `DbContext`, `Program.cs`, `useState`, `page.tsx`, `layout.tsx`, `async`, `Task`, `className`, etc.

## 2. Sin tildes ni ñ en identificadores

| Concepto | Identificador |
|---|---|
| Contraseña | `Contrasena` / `contrasena` |
| Batería | `Bateria` |
| Condición | `Condicion` |
| Año | `Anio` |
| Descripción | `Descripcion` |
| Pestañas | `Pestanas` |

Los **textos visibles** (interfaz, mensajes, documentación) sí llevan tildes y ñ.

## 3. Mayúsculas por contexto

| Contexto | Convención | Ejemplo |
|---|---|---|
| C# tipos, propiedades, métodos | PascalCase | `class Equipo`, `PrecioUsd`, `ObtenerPorId()` |
| C# métodos asíncronos | PascalCase + `Async` (convención .NET) | `GuardarAsync()` |
| C# variables y parámetros | camelCase | `equipoNuevo` |
| C# interfaces | `I` + PascalCase | `IServicioCloudinary` |
| TypeScript variables y funciones | camelCase | `precioUsd`, `armarLinkWhatsapp()` |
| Componentes React | PascalCase (archivo y función) | `TarjetaEquipo.tsx` |
| Hooks | `use` + PascalCase | `useTema()` |
| Constantes | UPPER_SNAKE | `CAPACIDADES_GB` |
| PostgreSQL | snake_case; tablas en plural | `fotos_equipo.public_id` |
| Endpoints | kebab-case; recursos en plural | `/api/panel/equipos/{id}/fotos` |
| Rutas web | kebab-case | `/panel/mi-tienda` |
| Ramas Git | kebab-case | `feature/filtro-capacidad` |

## 4. C# / backend

- Minimal APIs agrupadas por funcionalidad (`MapGroup("/api/panel/equipos")`).
- Nullable habilitado; advertencias como errores en CI.
- DTOs como `record`: `public record EquipoPublicoDto(...)`.
- Sufijos: `…Dto`, `…Configuracion` (EF), `…Servicio`, `…Validador`.
- Formato: `dotnet format`.

## 5. TypeScript / frontend

- `strict: true`. Prohibido `any` salvo justificación.
- Tipos de la API solo desde `src/contratos/api.d.ts`.
- Estilos con Tailwind usando los tokens del [sistema visual](../02-diseno/sistema-visual.md); sin colores sueltos.
- Formato y lint: ESLint (config de Next.js) + Prettier ([DEC-019](../06-decisiones/DEC-019-diseno-tecnico-base.md)).

## 6. Mensajes de commit

Ver [flujo-git.md](flujo-git.md).
