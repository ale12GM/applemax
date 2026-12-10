# Requisitos funcionales

> Última actualización: 2026-12-10

Cada requisito tiene un identificador `RF-xx` para referenciarlo en código, pruebas y commits.

## Cliente (catálogo público)

| ID | Requisito | Criterios de aceptación |
|---|---|---|
| RF-01 | **Ver catálogo** | Tarjetas con foto (portada), modelo, batería %, capacidad y precio en USD. **No** muestra condición. Muestra equipos *Disponible* y *Reservado* (este con etiqueta "Reservado"). **Nunca** muestra *Vendido*. 2 columnas en celular, 3 en tablet, 4 en PC. |
| RF-02 | **Filtrar por modelo (chips)** | Chip "Todos" + chips de modelo. Al tocar uno se filtran las tarjetas. ⚠️ Qué modelos aparecen como chips: ver [P-11](../07-pendientes/pendientes.md#p-11). |
| RF-03 | **Buscar** | Campo de texto que busca por modelo y color (ej. "iPhone 14 azul"). Sin distinguir mayúsculas ni tildes. |
| RF-04 | **Filtros** | Capacidad, condición y precio máximo (USD). Combinables con la búsqueda. Mensaje "No hay equipos con esos filtros." si no hay resultados. |
| RF-05 | **Ver detalle con link propio** | URL única por equipo, compartible. Galería de fotos, modelo, capacidad, color, precio, condición, batería %, piezas cambiadas y descripción. Si el equipo está vendido o no existe, muestra un aviso amable y un enlace al catálogo. |
| RF-06 | **Consultar por WhatsApp** | Botón que abre WhatsApp con el número de la tienda y el mensaje: *"Hola, me interesa el {modelo} {capacidad} ({precio} USD). {link del equipo}"*. |
| RF-07 | **Ver pestaña Tienda** | Muestra logo, nombre, descripción (si existe) y número de WhatsApp con botón "Escribir por WhatsApp" (mensaje genérico). |
| RF-08 | **Cambiar modo claro/oscuro** | Botón en el header. La elección del cliente se recuerda en su dispositivo. Si no eligió, se usa el tema por defecto de la tienda. |
| RF-09 | **Vista previa al compartir** | Al pegar el link del catálogo o de un equipo en WhatsApp se muestra una vista previa con foto, título y precio. |

## Vendedor (panel privado)

| ID | Requisito | Criterios de aceptación |
|---|---|---|
| RF-10 | **Iniciar y cerrar sesión** | Con usuario (o correo) y contraseña. Mensaje genérico si falla ("Usuario o contraseña incorrectos"). Todo `/panel` exige sesión. |
| RF-11 | **Cambio obligatorio en el primer ingreso** | Mientras la cuenta tenga la marca de "debe cambiar contraseña", el panel solo permite la pantalla de cambio de usuario y contraseña. |
| RF-12 | **Listar equipos** | Lista con miniatura, modelo, capacidad, precio, código interno (o "Sin código") y estado. Los vendidos aparecen atenuados con la etiqueta "Vendido". |
| RF-13 | **Agregar equipo** | Formulario con todos los campos de [modelo-de-datos.md](../04-backend/modelo-de-datos.md#equipos). Estado inicial: *Disponible*. |
| RF-14 | **Editar equipo** | Mismo formulario, precargado. Incluye IMEI y código interno. |
| RF-15 | **Eliminar equipo** | Pide confirmación antes de eliminar. ⚠️ Qué pasa con las fotos en Cloudinary: ver [P-09](../07-pendientes/pendientes.md#p-09). |
| RF-16 | **Cambiar estado rápido** | Selector Disponible / Reservado / Vendido directamente en la lista, sin abrir el formulario. |
| RF-17 | **Gestionar fotos** | Subir varias a la vez (sin límite), reordenar, elegir portada (la primera) y eliminar. Acepta fotos del celular (incluido HEIC ⚠️ [P-03](../07-pendientes/pendientes.md#p-03)). |
| RF-18 | **Datos privados** | Código interno e IMEI opcionales, visibles solo en el panel. IMEI solo en el formulario. |
| RF-19 | **Mi tienda** | Editar nombre, número de WhatsApp, logo y descripción. Colores: 4 para modo claro y 4 para modo oscuro (header, fondo, tarjetas, acento), con **Restablecer predeterminados** por modo. Tema por defecto: según el dispositivo / claro / oscuro. Los cambios se previsualizan al instante. |
| RF-20 | **Copiar link del catálogo** | Botón que copia la URL pública y muestra "Link copiado". |
| RF-21 | **Cuenta** | Cambiar usuario (o correo) y contraseña. Pide la contraseña actual para confirmar. |
| RF-22 | **Gestionar modelos** | Ver, agregar, renombrar, ordenar y desactivar modelos de la lista predefinida. No se puede eliminar un modelo que tenga equipos asociados (solo desactivar). |

## Trazabilidad con el contexto original

Los RF-01 a RF-21 provienen de las secciones 3 y 9 de [contexto-original-v5.md](../00-fuente/contexto-original-v5.md). RF-11 y RF-22 se agregaron en la sesión de definición del 2026-12-09/10 (ver [DEC-012](../06-decisiones/DEC-012-usuario-inicial.md) y [DEC-018](../06-decisiones/DEC-018-tabla-de-modelos.md)).
