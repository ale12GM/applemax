# Glosario

> Última actualización: 2026-12-22

Términos del negocio y cómo se llaman en el código. Ver [convenciones-codigo.md](../08-desarrollo/convenciones-codigo.md).

| Término            | Definición                                                                    | C#                       | TypeScript / JSON            | PostgreSQL            |
| ------------------ | ----------------------------------------------------------------------------- | ------------------------ | ---------------------------- | --------------------- |
| Equipo             | Un iPhone concreto a la venta.                                                | `Equipo`                 | `equipo`                     | `equipos`             |
| Modelo             | Nombre comercial del iPhone (ej. iPhone 15 Pro). Viene de una lista editable. | `Modelo`                 | `modelo`                     | `modelos`             |
| Capacidad          | Almacenamiento en GB (64, 128, 256, 512, 1024 = 1 TB).                        | `CapacidadGb`            | `capacidadGb`                | `capacidad_gb`        |
| Color              | Color del equipo, texto libre (ej. Titanio natural).                          | `Color`                  | `color`                      | `color`               |
| Precio             | Precio de venta, siempre guardado y administrado en USD. Opcionalmente se muestra en Bolivianos (Bs.) solo a nivel visual según el tipo de cambio manual. | `PrecioUsd`              | `precioUsd`                  | `precio_usd`          |
| Condición          | Nuevo / Seminuevo / Usado. Solo se muestra en el detalle.                     | `Condicion`              | `condicion`                  | `condicion`           |
| Batería            | Salud de la batería, 0 a 100 %.                                               | `Bateria`                | `bateria`                    | `bateria`             |
| Piezas cambiadas   | Texto con las piezas reemplazadas (ej. Batería nueva).                        | `PiezasCambiadas`        | `piezasCambiadas`            | `piezas_cambiadas`    |
| Estado             | Disponible / Reservado / Vendido.                                             | `EstadoEquipo`           | `estado`                     | `estado`              |
| Reservado          | Equipo apartado para un cliente. Sigue visible en el catálogo con etiqueta.   | `EstadoEquipo.Reservado` | `"reservado"`                | `'reservado'`         |
| Vendido            | Equipo vendido. Oculto del catálogo, atenuado en el panel.                    | `EstadoEquipo.Vendido`   | `"vendido"`                  | `'vendido'`           |
| IMEI               | Identificador de 15 dígitos del equipo. Privado.                              | `Imei`                   | `imei`                       | `imei`                |
| Foto / Portada     | Imagen del equipo en Cloudinary. La primera (orden 0) es la portada.          | `FotoEquipo`             | `foto`                       | `fotos_equipo`        |
| public_id          | Identificador de la imagen en Cloudinary.                                     | `PublicId`               | `publicId`                   | `public_id`           |
| Tienda             | Datos y personalización de Manzana Shop (registro único).                     | `Tienda`                 | `tienda`                     | `tienda`              |
| Mostrar WhatsApp   | Activa o desactiva el botón de WhatsApp con mensaje predeterminado en el catálogo y la pestaña Tienda. | `MostrarWhatsapp` | `mostrarWhatsapp` | `mostrar_whatsapp` |
| Mostrar en Bs.     | Activa la visualización de precios en Bolivianos (Bs.) solo a nivel visual; el precio base sigue en USD. | `MostrarEnBs`     | `mostrarEnBs`     | `mostrar_en_bs`    |
| Tipo de cambio (Bs.) | Cotización manual de 1 USD en Bolivianos usada para mostrar precios en Bs.  | `TipoCambioBs`           | `tipoCambioBs`               | `tipo_cambio_bs`      |
| Acento             | Color de botones activos, chips seleccionados y etiquetas.                    | `ColorAcento…`           | `colorAcento…`               | `color_acento_…`      |
| Tema               | Modo claro, oscuro o según el dispositivo.                                    | `Tema`                   | `tema`                       | `tema_predeterminado` |
| Vendedor / Usuario | La única persona con acceso al panel.                                         | `Usuario`                | `usuario`                    | `usuarios`            |
| Catálogo público   | Parte visible para clientes (Inicio, Buscar, Tienda, Detalle).                | —                        | —                            | —                     |
| Panel              | Parte privada del vendedor (Equipos, Mi tienda, Cuenta).                      | —                        | —                            | —                     |
| Chip               | Botón tipo píldora para filtrar por modelo o cambiar pestaña del panel.       | —                        | `Chip` (componente)          | —                     |
| Píldora del precio | Botón redondeado que muestra el precio en la tarjeta.                         | —                        | `PildoraPrecio` (componente) | —                     |
| Contrato           | Archivo OpenAPI que describe la API y genera los tipos del frontend.          | —                        | —                            | —                     |
