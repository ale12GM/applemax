# DEC-020 — Personalización de WhatsApp, visualización opcional en Bs., filtros avanzados y mensajes genéricos

- **Estado:** Aceptada
- **Fecha:** 2026-12-15
- **Aprobada por:** dueño, 2026-12-15

## Contexto
Al revisar los requisitos de la versión 1, el dueño solicitó ajustes clave para adaptar la tienda a la realidad del mercado local y mejorar la experiencia de búsqueda:
1. Poder activar o desactivar el botón de WhatsApp con mensaje predeterminado desde **Mi tienda**.
2. Poder mostrar los precios en **Bolivianos (Bs.)** solo de forma visual usando un **tipo de cambio manual** (debido a la inestabilidad cambiaria), manteniendo siempre los precios base en USD.
3. Mejorar los filtros de búsqueda con rangos de precio, un selector desplegable (combobox) de modelo y un filtro adicional útil (batería mínima).
4. Estandarizar mensajes genéricos claros para todos los estados vacíos y de error (`RF-23`).

## Decisión
1. **Visualización opcional en Bolivianos (reemplaza a [DEC-016](DEC-016-precios-solo-usd.md)):**
   - Todo equipo se sigue cargando, editando y guardando en **USD** (`equipos.precio_usd`).
   - En **Mi tienda** (`tienda`) se agregan `mostrar_en_bs` (booleano, por defecto `false`) y `tipo_cambio_bs` (decimal opcional, obligatorio y `> 0` cuando `mostrar_en_bs = true`).
   - Si está activo, el catálogo público, el detalle, los rangos de precio y el mensaje prellenado de WhatsApp muestran el equivalente visual redondeado en `Bs.` (`precioUsd * tipoCambioBs`).
2. **Interruptor para el botón de WhatsApp:**
   - Se agrega `mostrar_whatsapp` (booleano, por defecto `true`) en `tienda`.
   - Si es `false`, se ocultan los botones **Consultar por WhatsApp** (detalle) y **Escribir por WhatsApp** (pestaña Tienda).
3. **Filtros de búsqueda ampliados:**
   - Además de búsqueda por texto, capacidad y condición, `/buscar` incluye un **combobox/lista desplegable de modelo**, **rangos de precio** (`precioMin` / `precioMax`) y un filtro de **batería mínima (%)** (`bateriaMin`: `80 %+`, `85 %+`, `90 %+`, `95 %+`, `100 %`).
4. **Mensajes genéricos (`RF-23`):**
   - Se formalizan los mensajes estándar en español para catálogo vacío, filtros sin resultados, equipo vendido/inexistente, login fallido, error de red/servidor, WhatsApp desde Tienda y avisos del panel.

## Razón / detalle
- Mantener USD como única fuente de verdad evita editar decenas de equipos cada vez que fluctúa el tipo de cambio: basta cambiar un único número en **Mi tienda**.
- Poder apagar el botón de WhatsApp da flexibilidad si la tienda pausa temporalmente la atención por ese canal o prefiere usar solo el catálogo como vitrina.
- El filtro de **batería mínima (%)** responde directamente a lo que más buscan los compradores de iPhones usados.

## Alternativas descartadas
- **Guardar precios en ambas monedas por equipo:** obligaría a actualizar cada equipo manualmente ante variaciones del dólar.
- **Consultar una API externa de tipo de cambio:** el tipo de cambio de mercado paralelo es inestable y lo define manualmente el vendedor.

## Consecuencias
- `TiendaPublicaDto` y `PUT /api/panel/tienda` incorporan `mostrarWhatsapp`, `mostrarEnBs` y `tipoCambioBs`.
- `GET /api/publico/equipos` incorpora `precioMin` y `bateriaMin` además de `modelo`, `capacidadGb`, `condicion`, `precioMax` y `q`.
- [DEC-016](DEC-016-precios-solo-usd.md) queda marcada como `Reemplazada por DEC-020`.
