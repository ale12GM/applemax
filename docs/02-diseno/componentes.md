# Componentes

> Última actualización: 2026-12-22
>
> Valores visuales en [sistema-visual.md](sistema-visual.md). Nombres de componente en español (PascalCase).

## TarjetaEquipo

- Fondo `--color-tarjeta`, borde `--color-borde-tarjeta`, radio 10 px, sombras `--sombra-tarjeta-1` + `--sombra-tarjeta-2`, padding 12 px.
- Contenido centrado, en este orden: **modelo** (13 px/600) → **meta** (icono batería + %, icono chip + capacidad; 11 px, `--color-texto-pequeno`) → **foto portada** → **PildoraPrecio**.
- **No** muestra condición.
- Si está reservado: **Etiqueta "Reservado"** arriba a la izquierda.
- Toda la tarjeta es un enlace al detalle (accesible con teclado).

## PildoraPrecio

- Ancho completo, radio `9999px`, fondo `--color-pildora`, borde 1 px `--color-borde`, sombra `--sombra-pildora`, padding vertical 8 px.
- Texto: `{precio} USD`, o `Bs. {precio}` si la tienda tiene activada la visualización en Bolivianos (calculado como `precioUsd * tipoCambioBs`, redondeado al entero). 13 px/700.

## Etiqueta

- Píldora 10 px/700, padding 3 × 8 px, fondo `--color-acento`, texto `--color-texto-acento`.
- Variantes: "Reservado" (catálogo y panel), "Vendido" (solo panel).

## Chip

- Altura mínima 44 px, padding horizontal 16 px, radio `9999px`, borde `--color-borde`, fondo `--color-tarjeta`.
- Activo: fondo y borde `--color-acento`, texto `--color-texto-acento`.
- Fila con desplazamiento horizontal en celular.
- Usos: filtro de modelo (catálogo) y pestañas del panel.

## Encabezado (header)

- Alto 64 px, fondo `--color-header`, texto `--color-texto-header`, fijo arriba (sticky), respeta el área segura de iPhone.
- Contiene: logo (36 px, radio 10; si no hay logo, iniciales del nombre), nombre de la tienda (20 px/700), pestañas (solo PC), botón buscar (público), botón modo claro/oscuro.
- En el panel el título es `Panel · {nombre}`.

## BarraInferior (solo celular y tablet)

- Fija abajo, fondo `--color-tarjeta`, borde superior `--color-borde`, respeta el área segura.
- Tres botones (Inicio, Buscar, Tienda) con icono 26 px y etiqueta 11 px. Mínimo 64 × 48 px.
- Inactivo: `--color-texto-secundario`. Activo: `--color-acento`. En el detalle se marca **Inicio**.

## Pestañas del header (solo PC)

- Botones de 44 px de alto, radio `9999px`. Inactiva con opacidad 0,75; activa con opacidad 1 y fondo translúcido.

## Boton

| Variante | Fondo | Texto | Uso |
|---|---|---|---|
| Principal | `--color-acento` | `--color-texto-acento` | Guardar, Agregar iPhone, Copiar link |
| Secundario | `--color-tarjeta` + borde `--color-borde` | `--color-texto` | Cancelar, Editar, Eliminar, Volver |
| WhatsApp | `--color-whatsapp` | `#FFFFFF` | Consultar / Escribir por WhatsApp |

Altura mínima 44 px, radio 12 px, padding 0 18 px, peso 700.

## CampoFormulario (input, select, combobox, switch, textarea)

- Altura mínima 44 px, radio 10 px, borde `--color-borde`, fondo `--color-tarjeta`.
- Etiqueta encima, 12 px, `--color-texto-pequeno`.
- Combobox / lista desplegable con búsqueda o selección de lista (ej. selector de modelo en Buscar).
- Interruptores (`switch`) con etiqueta clara y zona táctil mínima de 44 × 44 px (ej. activar botón de WhatsApp y precios en Bs. en Mi tienda).
- Textarea: mínimo 80 px de alto.
- Mensajes de error debajo del campo, en español.

## Panel (contenedor)

Igual que la tarjeta pero con padding 16 px y separación inferior 16 px. Se usa en Buscar, Tienda y todo el panel del vendedor.

## FilaEquipo (panel)

- Miniatura, `modelo · capacidad · precio`, batería y color, selector de estado, botones Editar y Eliminar.
- **Vendido:** opacidad 0,55, fondo gris translúcido y etiqueta "Vendido".

## Modal

- Fondo de página `rgba(0,0,0,.5)`. Caja: fondo `--color-tarjeta`, radio 16 px, padding 20 px, ancho máximo 440 px, alto máximo 90 % con desplazamiento.
- Sombra `--sombra-modal` (confirmada según prototipo, cierre de `P-02`).
- Se cierra con Cancelar y con Escape; el foco queda atrapado dentro mientras está abierto.
- Uso: formulario Agregar/Editar iPhone, confirmación de eliminar.

## ZonaFotos

- Borde 1,5 px discontinuo `--color-borde`, radio 10 px, texto 12 px secundario: "Arrastra fotos aquí o tócalas para elegirlas".
- Muestra miniaturas con progreso de subida, permite reordenar (arrastrar o flechas) y eliminar. La primera es la portada.

## Aviso (toast)

- Abajo al centro (por encima de la barra inferior), fondo `--color-aviso`, texto blanco, radio 12 px, 13 px. Desaparece a los ~2 s. `role="status"`.

## SelectorColor (Mi tienda)

- Dos bloques: **Modo claro** y **Modo oscuro**, cada uno con 4 selectores (Header, Fondo, Tarjetas, Botones y acento) y botón secundario **Restablecer predeterminados**.
- Vista previa en vivo al cambiar.
