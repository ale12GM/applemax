# Requisitos funcionales

> Última actualización: 2026-12-26

Cada requisito tiene un identificador `RF-xx` para referenciarlo en código, pruebas y commits.

## Cliente (catálogo público)

| ID | Requisito | Criterios de aceptación |
|---|---|---|
| RF-01 | **Ver catálogo** | Tarjetas con foto (portada), modelo, batería %, capacidad y precio (en USD, o convertido visualmente a Bs. si está activado en Mi tienda). **No** muestra condición. Muestra equipos *Disponible* y *Reservado* (este con etiqueta "Reservado"). **Nunca** muestra *Vendido*. 2 columnas en celular, 3 en tablet, 4 en PC. |
| RF-02 | **Filtrar por modelo (chips)** | Chip "Todos" + chips **por generación** (solo generaciones con equipos visibles). En Buscar, el selector desplegable permite filtrar por **modelo específico** (solo modelos con equipos visibles). |
| RF-03 | **Buscar** | Campo de texto que busca por modelo y color (ej. "iPhone 14 azul"). Sin distinguir mayúsculas ni tildes. |
| RF-04 | **Filtros** | Selector de modelo (combobox/lista desplegable), capacidad, condición, rangos de precio (USD, con equivalencia visual en Bs. si está activo) y batería mínima (%). Combinables con la búsqueda. El panel de filtros es colapsable y se oculta automáticamente al pulsar *Buscar* o `Enter`. Muestra chips removibles (`×`) por cada filtro activo y un botón **Quitar filtros**. Mensaje genérico "No hay equipos con esos filtros." si no hay resultados. |
| RF-05 | **Ver detalle con link propio** | URL única por equipo, compartible. Galería de fotos, modelo, capacidad, color, precio, condición, batería %, piezas cambiadas y descripción. Si el equipo está vendido o no existe, muestra un aviso amable y un enlace al catálogo. |
| RF-06 | **Consultar por WhatsApp** | Botón visible **solo si está activado** en Mi tienda (si está desactivado, simplemente desaparece sin mostrar avisos). Abre WhatsApp con el número de la tienda y el mensaje: *"Hola, me interesa el {modelo} {capacidad} ({precio}). {link del equipo}"* (usando `{precio} USD` o `Bs. {precio}` según la configuración visual). |
| RF-07 | **Ver pestaña Tienda** | Muestra logo, nombre, descripción (si existe) y número de WhatsApp con botón "Escribir por WhatsApp" (mensaje genérico, visible **solo si está activado** en Mi tienda; si está desactivado, desaparece sin aviso). |
| RF-08 | **Cambiar modo claro/oscuro** | Botón en el header. La elección del cliente se recuerda en su dispositivo. Si no eligió, se usa el tema por defecto de la tienda. |
| RF-09 | **Vista previa al compartir** | Al pegar el link del catálogo o de un equipo en WhatsApp se muestra una vista previa con foto, título y precio. |

## Vendedor (panel privado)

| ID | Requisito | Criterios de aceptación |
|---|---|---|
| RF-10 | **Iniciar y cerrar sesión** | Con usuario (o correo) y contraseña. Mensaje genérico si falla ("Usuario o contraseña incorrectos"). Todo `/panel` exige sesión. |
| RF-11 | **Cambio obligatorio en el primer ingreso** | Mientras la cuenta tenga la marca de "debe cambiar contraseña", el panel solo permite la pantalla de cambio de usuario y contraseña. |
| RF-12 | **Listar equipos** | Lista con miniatura, modelo, capacidad, precio, batería, color y estado. Los vendidos aparecen atenuados con la etiqueta "Vendido". |
| RF-13 | **Agregar equipo** | Formulario con todos los campos de [modelo-de-datos.md](../04-backend/modelo-de-datos.md#equipos). Estado inicial: *Disponible*. |
| RF-14 | **Editar equipo** | Mismo formulario, precargado. Incluye IMEI. |
| RF-15 | **Eliminar equipo** | Pide confirmación antes de eliminar. **Borrado definitivo**, incluyendo la eliminación automática de sus fotos en Cloudinary desde el backend. |
| RF-16 | **Cambiar estado rápido** | Selector Disponible / Reservado / Vendido directamente en la lista, sin abrir el formulario. |
| RF-17 | **Gestionar fotos** | Subir varias a la vez (sin límite), reordenar, elegir portada (la primera) y eliminar. Acepta fotos del celular (incluido HEIC; [P-03](../07-pendientes/pendientes.md#cerrados) cerrado). |
| RF-18 | **Datos privados** | IMEI opcional y privado, visible solo en el formulario del panel. *(Se eliminó `codigo_interno` en [DEC-021](../06-decisiones/DEC-021-eliminar-codigo-interno.md).)* |
| RF-19 | **Mi tienda** | Editar nombre, número de WhatsApp, logo y descripción. Activar/desactivar el botón de WhatsApp con mensaje predeterminado (aplica al detalle y a la pestaña Tienda). Activar/desactivar la visualización de precios en **Bolivianos (Bs.)** con un campo manual de **tipo de cambio (1 USD = Bs.)** (solo visual; los precios siempre se administran en USD). Colores: 4 para modo claro y 4 para modo oscuro (header, fondo, tarjetas, acento), con **Restablecer predeterminados** por modo. Tema por defecto: según el dispositivo / claro / oscuro. Los cambios se previsualizan al instante. |
| RF-20 | **Copiar link del catálogo** | Botón que copia la URL pública y muestra "Link copiado". |
| RF-21 | **Cuenta** | Cambiar usuario (o correo) y contraseña. Pide la contraseña actual para confirmar. Muestra además el resumen mensual de **uso del plan de Cloudinary** (créditos usados vs. límite). |
| RF-22 | **Gestionar modelos** | Ver, agregar, renombrar, ordenar y desactivar modelos de la lista predefinida. No se puede eliminar un modelo que tenga equipos asociados (solo desactivar). |

## Mensajes genéricos y estados (transversal)

| ID | Requisito | Criterios de aceptación |
|---|---|---|
| RF-23 | **Mensajes genéricos y estados vacíos/error** | Mensajes simples en español para personas comunes, **sin códigos HTTP ni términos técnicos** (`401`, `403`, `404`, `409`, `429`, `500`, `"Red:"`):<br>• **Catálogo vacío** (sin equipos disponibles): *"Por ahora no hay equipos disponibles. Vuelve pronto."*<br>• **Filtros o búsqueda sin resultados**: *"No hay equipos con esos filtros."*<br>• **Equipo vendido o inexistente** (detalle): *"Este equipo ya no está disponible."* + enlace al catálogo.<br>• **Error de inicio de sesión**: *"Usuario o contraseña incorrectos."* (sin revelar si el usuario existe).<br>• **Demasiados intentos**: *"Hiciste demasiados intentos. Espera un minuto e intenta de nuevo."*<br>• **Error de red / del servidor**: *"No se pudo conectar. Intenta de nuevo."* / *"Ocurrió un error inesperado. Intenta de nuevo."*<br>• **Modelo con equipos asociados**: *"No se puede eliminar este modelo porque tiene equipos asociados. Desactívalo en su lugar."*<br>• **WhatsApp desde pestaña Tienda**: mensaje genérico *"Hola, vi el catálogo de {nombre} y quiero hacer una consulta."*<br>• **Avisos y confirmaciones breves del panel**: *"Cambios guardados"*, *"Link copiado"*, *"¿Eliminar este iPhone? No se puede deshacer."* |

## Trazabilidad con el contexto original

Los RF-01 a RF-21 provienen de las secciones 3 y 9 de [contexto-original-v5.md](../00-fuente/contexto-original-v5.md). RF-11 y RF-22 se agregaron en la sesión de definición del 2026-12-09/10 (ver [DEC-012](../06-decisiones/DEC-012-usuario-inicial.md) y [DEC-018](../06-decisiones/DEC-018-tabla-de-modelos.md)). Los ajustes en RF-01, RF-04, RF-06, RF-07, RF-19 y la incorporación de RF-23 se aprobaron el 2026-12-15 (ver [DEC-020](../06-decisiones/DEC-020-personalizacion-moneda-whatsapp-filtros.md)).
