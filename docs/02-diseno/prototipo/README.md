# Prototipo HTML

> Última actualización: 2026-12-22

Prototipo interactivo, navegable y responsive de **Manzana Shop**, alineado con `DEC-015`, `DEC-018`, `DEC-019` y `DEC-020`. Se abre directamente en el navegador con doble clic en **[`index.html`](index.html)** (no requiere servidor ni dependencias externas).

- **Entrada principal:** [`index.html`](index.html) — muestra todas las pantallas separadas en **Público**, **Vendedor** (*Acceso* y *Gestión y subpestañas*) y **Estados y errores (RF-23)**, con buscador rápido y controles de prueba.
- **Estado compartido entre pestañas:** los cambios hechos en *Mi tienda* (moneda Bs., botón WhatsApp, colores, descripción, logo), *Equipos* y *Modelos* se persisten en `localStorage` para validar el flujo cruzado en vivo. Usa **Restablecer datos demo** en `index.html` para volver al inicio.
- **Referencia histórica previa:** [`prototipo.html`](prototipo.html) se conserva intacto como referencia original del Figma del dueño.

## Estructura de pantallas

### Público (Cliente)

| Archivo | Pantalla | Ruta Next.js |
|---|---|---|
| [`publico-inicio.html`](publico-inicio.html) | Inicio (chips, grilla 2/3/4 cols, estados) | `/` |
| [`publico-buscar.html`](publico-buscar.html) | Buscar y filtros (colapsables al buscar/`Enter`, chips removibles `×`, quitar filtros, USD/Bs., batería mínima) | `/buscar` |
| [`publico-detalle.html`](publico-detalle.html) | Detalle del equipo (galería, specs, WhatsApp condicional) | `/equipo/[id]` |
| [`publico-detalle-no-disponible.html`](publico-detalle-no-disponible.html) | Equipo vendido o inexistente (404) | `/equipo/[id]` |
| [`publico-tienda.html`](publico-tienda.html) | Tienda (logo, descripción, WhatsApp condicional) | `/tienda` |

### Vendedor (Panel privado)

| Archivo | Pantalla | Ruta Next.js |
|---|---|---|
| [`panel-iniciar-sesion.html`](panel-iniciar-sesion.html) | Iniciar sesión (simulaciones 200, 1.er ingreso, 401, 429) | `/panel/iniciar-sesion` |
| [`panel-cambiar-credenciales.html`](panel-cambiar-credenciales.html) | Cambio obligatorio en el primer ingreso (RF-11) | `/panel/cambiar-credenciales` |
| [`panel-equipos.html`](panel-equipos.html) | Equipos (lista completa, estados, botón Modelos) | `/panel/equipos` |
| [`panel-equipo-formulario.html`](panel-equipo-formulario.html) | Modal Agregar / Editar iPhone (IMEI Luhn, ZonaFotos) | `/panel/equipos` |
| [`panel-equipo-eliminar.html`](panel-equipo-eliminar.html) | Modal Confirmar eliminación (RF-23 / P-09) | `/panel/equipos` |
| [`panel-modelos.html`](panel-modelos.html) | Subpestaña Gestión de modelos (RF-22, regla 409) | `/panel/modelos` |
| [`panel-mi-tienda.html`](panel-mi-tienda.html) | Mi tienda (switches WhatsApp/Bs., 8 colores por modo, copiar link) | `/panel/mi-tienda` |
| [`panel-cuenta.html`](panel-cuenta.html) | Cuenta (cambio de usuario/contraseña y cerrar sesión) | `/panel/cuenta` |

### Transversal

| Archivo | Pantalla | Propósito |
|---|---|---|
| [`estados-y-errores.html`](estados-y-errores.html) | Estados vacíos, carga y errores | Esqueletos, spinners, textos estándar `RF-23` y toasts |

### Recursos compartidos (`compartido/`)

- [`compartido/estilos.css`](compartido/estilos.css): tokens de [sistema-visual.md](../sistema-visual.md), responsive (`< 700 px`, `700–999 px`, `≥ 1000 px`, detalle `≥ 800 px`) y componentes de [componentes.md](../componentes.md).
- [`compartido/datos.js`](compartido/datos.js): datos ficticios en `localStorage`, helpers de formato (USD/Bs., `1 TB`), Luhn y proyección pública estricta (sin `imei` ni vendidos).
- [`compartido/ui.js`](compartido/ui.js): barra superior de navegación entre pantallas, contraste automático WCAG, modo claro/oscuro e iconos SVG.

## Reglas

1. Es **referencia visual, no código de producción.** No se copia su JavaScript a `frontend/`.
2. Si difiere de [sistema-visual.md](../sistema-visual.md), [componentes.md](../componentes.md) o [pantallas.md](../pantallas.md), **mandan esos documentos**.
3. Ninguna vista `publico-*.html` muestra `imei` ni equipos en estado `vendido`.
