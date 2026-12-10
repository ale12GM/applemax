# Pruebas

> Última actualización: 2026-12-10 · Decisión: [DEC-014](../06-decisiones/DEC-014-pruebas-con-postgresql-local.md)

## 1. Backend

| Tipo | Herramienta | Qué cubre |
|---|---|---|
| Unitarias | xUnit | Validaciones, cálculo de firma de Cloudinary, reglas de dominio. |
| Integración | xUnit + `WebApplicationFactory` | Endpoints completos contra PostgreSQL real. |

- Las pruebas de integración usan la base **`manzana_shop_pruebas`** de tu PostgreSQL local, que **se recrea en cada ejecución** (se borra, se aplican las migraciones y se cargan datos de prueba).
- Cadena de conexión: user-secret `ConnectionStrings:Pruebas` o variable `ConnectionStrings__Pruebas`.
- ⚠️ Cuando haya Docker, se puede migrar a **Testcontainers** sin cambiar las pruebas ([P-05](../07-pendientes/pendientes.md#p-05)).

### Pruebas obligatorias

1. **Privacidad:** ninguna respuesta de `/api/publico/*` contiene las claves `imei` ni `codigoInterno` (RNF-05).
2. **Vendidos ocultos:** un equipo `vendido` no aparece en `/api/publico/equipos` y su detalle devuelve 404.
3. **Panel protegido:** todos los `/api/panel/*` devuelven 401 sin sesión.
4. **Cambio obligatorio:** con `debeCambiarContrasena = true`, el panel devuelve 403 salvo `PUT /api/panel/cuenta`.

## 2. Frontend

| Tipo | Herramienta | Qué cubre |
|---|---|---|
| Unitarias / componentes | Vitest + Testing Library | `formato.ts`, `whatsapp.ts`, `colores.ts` (contraste), componentes de UI. |
| Extremo a extremo | Playwright | Flujos: ver catálogo → detalle → WhatsApp; iniciar sesión → agregar equipo → aparece en catálogo; marcar vendido → desaparece. |

Playwright corre en Chromium, WebKit (Safari) y Firefox, en tamaño celular y PC (RNF-07).

## 3. Cuándo correrlas

- Antes de fusionar a `develop`: unitarias + integración.
- Antes de fusionar a `main`: todas, incluido Playwright.
- GitHub Actions ejecuta pruebas y verifica la sincronización de contratos automáticamente ([DEC-019](../06-decisiones/DEC-019-diseno-tecnico-base.md)).
