# Sistema visual

> Última actualización: 2026-12-22
>
> Fuentes: Figma del dueño (vía [contexto-original-v5.md](../00-fuente/contexto-original-v5.md) §5) y [prototipo HTML](prototipo/prototipo.html), con los ajustes aprobados el 2026-12-10.

## 1. Principios

- Estilo sobrio, cercano a Apple: fondos neutros, tarjetas blancas (o grafito en oscuro), sombras suaves, esquinas redondeadas.
- **Todos los colores salen de tokens** (variables CSS). Ningún componente usa colores sueltos, porque el vendedor puede personalizarlos.
- **El texto sobre colores personalizables se calcula solo** (blanco o negro) para que siempre se lea.

## 2. Colores

### 2.1 Paleta predeterminada

| Token | Uso | Claro | Oscuro | ¿Personalizable? |
|---|---|---|---|---|
| `--color-header` | Fondo del header | `#1A1A1A` | `#1A1A1A` | ✅ (por modo) |
| `--color-fondo` | Fondo de página | `#F9F9F9` | `#0B0B0C` | ✅ (por modo) |
| `--color-tarjeta` | Tarjetas, paneles, barra inferior, modales, inputs | `#FFFFFF` | `#1C1C1E` | ✅ (por modo) |
| `--color-acento` | Botón principal, chip activo, etiquetas, icono activo | `#111111` | `#F5F5F7` | ✅ (por modo) |
| `--color-texto` | Texto principal | `#111111` | `#F5F5F7` | Derivado |
| `--color-texto-secundario` | Texto secundario e **iconos inactivos** | `#8E8E93` | `#9A9AA1` | Derivado |
| `--color-texto-pequeno` | Texto secundario de **menos de 14 px** | `#6E6E73` | `#9A9AA1` | Derivado |
| `--color-borde` | Bordes, separadores, chips inactivos | `#E5E5EA` | `#2C2C2E` | Derivado |
| `--color-borde-tarjeta` | Borde de tarjetas y paneles | `transparent` | `#2C2C2E` | Derivado |
| `--color-pildora` | Fondo de la píldora del precio | `#FFFFFF` | `#2C2C2E` | Derivado |
| `--color-whatsapp` | Botón de WhatsApp (texto blanco) | `#1A7F4B` | `#1A7F4B` | No |
| `--color-texto-header` | Texto e iconos del header | automático | automático | Calculado |
| `--color-texto-acento` | Texto sobre el acento | automático (`#FFFFFF` por defecto) | automático (`#111111` por defecto) | Calculado |
| `--color-aviso` | Fondo de avisos temporales (toast) | `#111111` | `#111111` | No |

**Cambios respecto al md v5** (aprobados): píldora y borde de tarjeta `#2C2C2E` en oscuro (antes `#1C1C1E`); se elimina `#9CA3AF` para iconos inactivos (se usa el texto secundario); se agrega `#6E6E73` para texto pequeño en modo claro por contraste. Ver [DEC-015](../06-decisiones/DEC-015-colores-personalizables-por-modo.md).

### 2.2 Personalización (Mi tienda)

- El vendedor define **4 colores por modo**: header, fondo, tarjetas y acento. **8 en total.**
- Cada modo tiene su botón **Restablecer predeterminados**, que vuelve a la paleta de la tabla anterior.
- Si el vendedor no tocó un color, se usa el predeterminado.
- Los **derivados** (texto, texto secundario, bordes, píldora) se usan tal cual mientras el color de tarjeta y fondo sean los predeterminados. Si el vendedor cambia tarjetas o fondo, se **calculan automáticamente**: texto principal con la regla de luminancia WCAG (`> 0.4 → #111111 / #FFFFFF`), texto secundario mezclando texto con tarjeta al **55–68 %**, y borde/píldora al **10–15 %** (cierre de `P-12`).

### 2.3 Texto automático sobre colores elegidos

Para el header y el acento, el color del texto se calcula con la **luminancia relativa** (WCAG) del fondo:

```
luminancia > 0.4  →  texto #111111
luminancia ≤ 0.4  →  texto #FFFFFF
```

Es la misma regla del prototipo (función `fg`).

### 2.4 Contraste

- `#8E8E93` sobre blanco no alcanza AA en texto pequeño → por eso existe `--color-texto-pequeno` (`#6E6E73`) para textos < 14 px en modo claro (meta de tarjeta, etiquetas de barra inferior, etiquetas de formulario).
- WhatsApp `#1A7F4B` con texto blanco cumple AA.

## 3. Tipografía

| Plataforma | Fuente |
|---|---|
| Dispositivos Apple | SF Pro del sistema (`-apple-system`, `BlinkMacSystemFont`) |
| Resto | **Inter** (400, 600, 700) cargada con `next/font` |

Pila: `-apple-system, BlinkMacSystemFont, "SF Pro Text", Inter, system-ui, sans-serif`.
SF Pro **no** se incluye en el sitio por su licencia.

| Uso | Tamaño | Peso |
|---|---|---|
| Texto base | 14 px | 400 |
| Título del header | 20 px | 700 |
| Título de tarjeta (modelo) | 13 px | 600 |
| Meta de tarjeta (batería, capacidad) | 11 px | 400 |
| Precio en píldora | 13 px | 700 |
| Precio en detalle | 24 px | 700 |
| Etiqueta (Reservado / Vendido) | 10 px | 700 |
| Etiquetas de formulario | 12 px | 400 |
| Barra inferior | 11 px | 400 |

## 4. Radios

| Elemento | Radio |
|---|---|
| Tarjeta, panel, input, select, miniatura | 10 px |
| Botón | 12 px |
| Modal | 16 px |
| Ilustración/foto grande en detalle | 10 px (contenedor) |
| Logo en header | 10 px |
| Píldora del precio, chips, etiquetas | `9999px` (totalmente redondeado) |

## 5. Sombras

| Token | Claro | Oscuro |
|---|---|---|
| `--sombra-tarjeta-1` | `0 2px 6px rgba(0,0,0,.04)` | `0 2px 6px rgba(0,0,0,.40)` |
| `--sombra-tarjeta-2` | `0 12px 30px rgba(0,0,0,.06)` | `0 12px 30px rgba(0,0,0,.45)` |
| `--sombra-pildora` | `0 2px 8px rgba(0,0,0,.08)` | `0 2px 8px rgba(0,0,0,.50)` |
| `--sombra-modal` | `0 20px 50px rgba(0,0,0,.15)` | `0 20px 50px rgba(0,0,0,.50)` |

Las tarjetas usan las dos sombras juntas. La sombra de modal fue confirmada según el prototipo (cierre de `P-02`).

## 6. Espaciado y medidas

| Elemento | Medida |
|---|---|
| Ancho máximo del contenido | 1200 px |
| Padding de página | 16 px |
| Separación de grilla | 12 px (celular) · 16 px (tablet) · 20 px (PC) |
| Alto del header | 64 px |
| Zona táctil mínima | 44 × 44 px |
| Tarjeta de referencia (Figma) | 174 × 215 px |
| Padding de tarjeta | 12 px |
| Padding de panel | 16 px |
| Padding de modal | 20 px · ancho máximo 440 px |

## 7. Puntos de corte

| Nombre | Ancho | Columnas | Navegación |
|---|---|---|---|
| Celular | < 700 px | 2 | Barra inferior |
| Tablet | 700–999 px | 3 | Barra inferior |
| PC | ≥ 1000 px | 4 | Pestañas en el header |
| Detalle a dos columnas | ≥ 800 px | — | — |

## 8. Modo claro / oscuro

- Opciones de tema por defecto de la tienda: **Según el dispositivo** (`prefers-color-scheme`), **Claro** u **Oscuro**.
- El cliente puede cambiarlo con el botón del header; su elección se guarda en su dispositivo y tiene prioridad.
- Implementación: atributo `data-tema="claro|oscuro"` en `<html>`, aplicado antes de pintar para evitar parpadeo. Ver [estructura-y-rutas.md](../05-frontend/estructura-y-rutas.md#4-tema-y-colores).

## 9. Iconos

Trazo lineal de 1,8 px, extremos redondeados, 22 px en header y 26 px en barra inferior (estilo del prototipo). Librería: **Lucide** ([DEC-019](../06-decisiones/DEC-019-diseno-tecnico-base.md)).
