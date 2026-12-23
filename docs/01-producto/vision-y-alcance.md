# Visión y alcance

> Última actualización: 2026-12-22

## Qué es

**Manzana Shop** es una aplicación web para que **una sola persona (el vendedor, hermano del dueño)** suba y administre el catálogo de iPhones, nuevos y usados, de la tienda. Tiene dos partes:

1. **Catálogo público**: se comparte con un link. Los clientes ven los equipos disponibles y reservados, abren el detalle y consultan por WhatsApp. No necesitan cuenta.
2. **Panel del vendedor**: privado, con usuario y contraseña. Permite gestionar equipos, fotos, datos de la tienda, colores y cuenta.

La venta **se cierra por WhatsApp**. No hay carrito ni pagos en línea.

## Usuarios

| Rol      | Quién                         | Qué hace                                                                                                |
| -------- | ----------------------------- | ------------------------------------------------------------------------------------------------------- |
| Cliente  | Cualquier persona con el link | Ve el catálogo, filtra, busca, abre el detalle, escribe por WhatsApp, cambia entre modo claro y oscuro. |
| Vendedor | Una única persona             | Inicia sesión, gestiona equipos y fotos, personaliza la tienda, cambia su usuario y contraseña.         |

## Objetivos

- Que el vendedor suba un equipo **en pocos minutos** desde su celular.
- Que el cliente vea el **estado real** de cada equipo (batería, condición, piezas cambiadas) y consulte en un toque.
- **Costo mínimo** de operación (planes gratis o económicos).
- Aspecto cuidado, cercano al estilo Apple, con modo claro y oscuro.

## Dentro del alcance (versión 1)

- Solo marca **iPhone**. Un vendedor, una tienda.
- Catálogo público con tarjetas, chips de modelo, buscador y filtros (selector de modelo, capacidad, condición, rangos de precio y batería mínima).
- Detalle con link propio, galería y botón **Consultar por WhatsApp** con mensaje prellenado (activable desde Mi tienda).
- Pestaña **Tienda** con nombre, logo, descripción y WhatsApp.
- Panel: **Equipos · Mi tienda · Cuenta**, más la gestión de la lista de modelos.
- Precios administrados siempre en **USD**, con opción en Mi tienda para mostrarlos visualmente en **Bolivianos (Bs.)** usando un tipo de cambio manual.
- Fotos **sin límite** por equipo (la primera es la portada).
- IMEI **privado** y opcional.
- Personalización: 4 colores por modo (claro y oscuro), con restablecer predeterminados; tema por defecto; activar/desactivar botón de WhatsApp; y visualización opcional de precios en Bolivianos (Bs.) con tipo de cambio manual.

## Fuera del alcance (versión 1)

- Registro de otros vendedores o múltiples administradores.
- Carrito, pagos en línea, clientes registrados.
- Otras marcas.
- Recuperación de contraseña por correo (el desarrollador la restablece en la base de datos; ver [seguridad.md](../03-arquitectura/seguridad.md#23-restablecer-la-contraseña)).

## Reglas de negocio clave

1. La **tarjeta** del catálogo **no muestra la condición**; esta va solo en el detalle.
2. Los equipos **vendidos nunca aparecen** en el catálogo público. En el panel se ven atenuados con la etiqueta "Vendido".
3. Los equipos **reservados** sí aparecen en el catálogo, con la etiqueta "Reservado".
4. **IMEI**: se guarda en privado, visible solo en el formulario de agregar/editar. Opcional. Nunca sale en la API pública.

## Documentos relacionados

- [Requisitos funcionales](requisitos-funcionales.md)
- [Requisitos no funcionales](requisitos-no-funcionales.md)
- [Glosario](glosario.md)
