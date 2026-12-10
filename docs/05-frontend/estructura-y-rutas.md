# Frontend — estructura y rutas

> Última actualización: 2026-12-10
>
> ⚠️ Estructura de carpetas y estrategia de renderizado son **propuesta** ([P-17](../07-pendientes/pendientes.md#p-17)). Las rutas reflejan las pantallas confirmadas.

## 1. Rutas

| Ruta | Pantalla | Acceso |
|---|---|---|
| `/` | Inicio (chips + grilla) | Público |
| `/buscar` | Buscar y filtros | Público |
| `/tienda` | Datos de la tienda | Público |
| `/equipo/[id]` | Detalle del equipo ⚠️ formato del link [P-10](../07-pendientes/pendientes.md#p-10) | Público |
| `/panel/iniciar-sesion` | Inicio de sesión | Público |
| `/panel/cambiar-credenciales` | Cambio obligatorio del primer ingreso | Sesión |
| `/panel` | Redirige a `/panel/equipos` | Sesión |
| `/panel/equipos` | Lista + modal agregar/editar | Sesión |
| `/panel/modelos` | Gestión de modelos | Sesión |
| `/panel/mi-tienda` | Mi tienda | Sesión |
| `/panel/cuenta` | Cuenta | Sesión |

Protección del panel: `proxy.ts` (antes `middleware.ts`) redirige a `/panel/iniciar-sesion` si no hay cookie de sesión; la verificación real la hace la API (401).

## 2. Carpetas

```
frontend/
├─ next.config.ts              rewrites /backend/*, encabezados, loader de imágenes
├─ package.json                scripts: dev, build, lint, contratos, test, test:e2e
├─ src/
│  ├─ app/
│  │  ├─ layout.tsx            <html data-tema>, fuente, script anti-parpadeo
│  │  ├─ (publico)/
│  │  │  ├─ layout.tsx         Encabezado + BarraInferior
│  │  │  ├─ page.tsx           Inicio
│  │  │  ├─ buscar/page.tsx
│  │  │  ├─ tienda/page.tsx
│  │  │  └─ equipo/[id]/page.tsx   + generateMetadata (Open Graph)
│  │  └─ panel/
│  │     ├─ layout.tsx         Encabezado del panel + chips
│  │     ├─ iniciar-sesion/page.tsx
│  │     ├─ cambiar-credenciales/page.tsx
│  │     ├─ equipos/page.tsx
│  │     ├─ modelos/page.tsx
│  │     ├─ mi-tienda/page.tsx
│  │     └─ cuenta/page.tsx
│  ├─ componentes/
│  │  ├─ catalogo/             TarjetaEquipo, PildoraPrecio, GrillaEquipos, FiltroChips, Galeria
│  │  ├─ panel/                FilaEquipo, FormularioEquipo, ZonaFotos, SelectorColor
│  │  ├─ navegacion/           Encabezado, BarraInferior, PestanasEncabezado
│  │  └─ ui/                   Boton, Chip, Etiqueta, Modal, CampoFormulario, Aviso
│  ├─ lib/
│  │  ├─ api/                  cliente HTTP tipado (usa contratos/api.d.ts)
│  │  ├─ cloudinary.ts         URLs y loader
│  │  ├─ whatsapp.ts           armado del link wa.me
│  │  ├─ colores.ts            contraste automático y colores derivados
│  │  └─ formato.ts            precio, capacidad (1024 → "1 TB")
│  ├─ contratos/
│  │  └─ api.d.ts              GENERADO — no editar
│  └─ estilos/
│     └─ globals.css           tokens (@theme de Tailwind 4) y variables por tema
└─ pruebas/
   ├─ unitarias/               Vitest
   └─ e2e/                     Playwright
```

## 3. Datos y renderizado

- **Páginas públicas**: Server Components que llaman a la API desde el servidor (`API_URL`). Caché con revalidación corta (ej. 60 s) ⚠️ propuesta, para que un cambio del vendedor se vea casi al instante sin saturar la API.
- **Filtros y búsqueda**: en el cliente, sobre la lista ya cargada (el catálogo es pequeño). Estado reflejado en la URL (`?q=&capacidad=`) para poder compartir búsquedas ⚠️ propuesta.
- **Panel**: Client Components que llaman a `/backend/api/panel/*` con la cookie de sesión.
- **Open Graph**: `generateMetadata` en `/equipo/[id]` y en `/` con título, precio y portada ([RNF-09](../01-producto/requisitos-no-funcionales.md)).

## 4. Tema y colores

1. El layout raíz obtiene `TiendaPublicaDto` y escribe en `<style>` las variables de **ambos** modos:
   ```css
   :root[data-tema="claro"]  { --color-header: …; --color-fondo: …; --color-tarjeta: …; --color-acento: …; }
   :root[data-tema="oscuro"] { … }
   ```
   más los colores derivados y de texto calculados en el servidor con `lib/colores.ts`.
2. Un script en línea, antes de pintar, decide `data-tema`: elección guardada del cliente (`localStorage`) → si no, el tema predeterminado de la tienda → si es `sistema`, `prefers-color-scheme`.
3. El botón del header alterna el tema y guarda la elección.
4. En **Mi tienda** los selectores de color modifican las variables en vivo para la vista previa.

## 5. WhatsApp

```ts
// lib/whatsapp.ts
const mensaje = `Hola, me interesa el ${modelo} ${capacidad} (${precio} USD). ${urlEquipo}`;
const url = `https://wa.me/${tienda.whatsapp}?text=${encodeURIComponent(mensaje)}`;
```
