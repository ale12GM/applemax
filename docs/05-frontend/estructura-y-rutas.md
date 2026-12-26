# Frontend — estructura y rutas

> Última actualización: 2026-12-26
>
> Estructura de carpetas, rutas y estrategia de renderizado confirmadas ([DEC-019](../06-decisiones/DEC-019-diseno-tecnico-base.md)).

## 1. Rutas

| Ruta | Pantalla | Acceso |
|---|---|---|
| `/` | Inicio (chips + grilla) | Público |
| `/buscar` | Buscar y filtros | Público |
| `/tienda` | Datos de la tienda | Público |
| `/equipo/[slug]` | Detalle del equipo (`/equipo/iphone-15-pro-256-gb-{idCorto}`, cierre de `P-10`) | Público |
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
│  ├─ proxy.ts                 protección de /panel/* (cookie manzana_sesion)
│  ├─ app/
│  │  ├─ layout.tsx            <html data-tema>, fuente Inter, script anti-parpadeo
│  │  ├─ (publico)/
│  │  │  ├─ layout.tsx         Encabezado + BarraInferior
│  │  │  ├─ loading.tsx        esqueletos de inicio
│  │  │  ├─ page.tsx           Inicio (+ generateMetadata Open Graph)
│  │  │  ├─ buscar/
│  │  │  │  ├─ page.tsx        Buscar y filtros
│  │  │  │  └─ loading.tsx
│  │  │  ├─ tienda/page.tsx    Datos de la tienda
│  │  │  └─ equipo/[slug]/
│  │  │     ├─ page.tsx        Detalle del equipo (+ generateMetadata Open Graph)
│  │  │     ├─ not-found.tsx   Equipo vendido o inexistente
│  │  │     └─ loading.tsx
│  │  └─ panel/
│  │     ├─ layout.tsx         Encabezado del panel + chips
│  │     ├─ iniciar-sesion/page.tsx
│  │     ├─ cambiar-credenciales/page.tsx
│  │     ├─ equipos/page.tsx
│  │     ├─ modelos/page.tsx
│  │     ├─ mi-tienda/page.tsx
│  │     └─ cuenta/page.tsx
│  ├─ componentes/
│  │  ├─ catalogo/             TarjetaEquipo, PildoraPrecio, GrillaEquipos, FiltroChips, Galeria, CatalogoInicio, VistaBuscar
│  │  ├─ panel/                FilaEquipo, FormularioEquipo, ZonaFotos, SelectorColor
│  │  ├─ navegacion/           Encabezado, BarraInferior, PestanasEncabezado, BotonTema, navegacionPublica
│  │  └─ ui/                   Boton, Chip, Etiqueta, Panel, Modal, CampoFormulario, Aviso, Esqueleto
│  ├─ lib/
│  │  ├─ api/                  cliente HTTP tipado (cliente, errores, publico, panel)
│  │  ├─ catalogo.ts           generaciones, rangos de precio, búsqueda y filtros URL
│  │  ├─ cloudinary.ts         URLs f_auto,q_auto y tamaños fijos
│  │  ├─ cloudinaryLoader.ts   loader personalizado para next/image
│  │  ├─ cn.ts                 combinador de clases CSS
│  │  ├─ colores.ts            contraste automático WCAG y colores derivados (P-12)
│  │  ├─ formato.ts            precio (USD o conversión visual a Bs.), capacidad (1024 → "1 TB")
│  │  ├─ sitio.ts              URL absoluta del sitio para Open Graph y WhatsApp
│  │  ├─ tema.ts               script inline anti-parpadeo y preferencia local
│  │  └─ whatsapp.ts           armado del link wa.me
│  ├─ contratos/
│  │  └─ api.d.ts              GENERADO — no editar
│  └─ estilos/
│     └─ globals.css           tokens (@theme de Tailwind 4) y variables por tema
└─ pruebas/
   ├─ unitarias/               Vitest
   └─ e2e/                     Playwright
```

## 3. Datos y renderizado

- **Páginas públicas**: Server Components que llaman a la API desde el servidor (`API_URL`). Caché con revalidación corta (60 s), para que un cambio del vendedor se vea casi al instante sin saturar la API.
- **Filtros y búsqueda**: en el cliente, sobre la lista ya cargada (el catálogo es pequeño). Estado reflejado en la URL (`?q=&modelo=&capacidad=&condicion=&precioMin=&precioMax=&bateriaMin=`) para poder compartir búsquedas.
- **Panel**: Client Components que llaman a `/backend/api/panel/*` con la cookie de sesión.
- **Open Graph**: `generateMetadata` en `/equipo/[slug]` y en `/` con título, precio y portada ([RNF-09](../01-producto/requisitos-no-funcionales.md)).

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

Los botones de WhatsApp (en el detalle y en la pestaña Tienda) solo se renderizan cuando `tienda.mostrarWhatsapp` es `true`. Si es `false`, **simplemente desaparecen** sin mostrar ningún aviso ni espacio vacío. El mensaje del equipo usa el precio en la moneda configurada visualmente (`USD` o `Bs.`).

```ts
// lib/whatsapp.ts
const precioTexto = tienda.mostrarEnBs && tienda.tipoCambioBs
  ? `Bs. ${Math.round(precioUsd * tienda.tipoCambioBs)}`
  : `${precioUsd} USD`;
const mensajeEquipo = `Hola, me interesa el ${modelo} ${capacidad} (${precioTexto}). ${urlEquipo}`;
const mensajeTienda = `Hola, vi el catálogo de ${tienda.nombre} y quiero hacer una consulta.`;
const url = `https://wa.me/${tienda.whatsapp}?text=${encodeURIComponent(mensajeEquipo)}`;
```
