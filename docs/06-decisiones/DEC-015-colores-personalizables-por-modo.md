# DEC-015 — Colores personalizables por modo y ajustes de paleta

- **Estado:** Aceptada (fórmula de colores derivados ⚠️ [P-12](../07-pendientes/pendientes.md#p-12); sombra de modales ⚠️ [P-02](../07-pendientes/pendientes.md#p-02))
- **Fecha:** 2026-12-10
- **Aprobada por:** dueño, 2026-12-10

## Contexto
El contexto v5 define 4 colores editables en **Mi tienda** (header, fondo, tarjetas, acento) y modo claro y oscuro. En el prototipo, el fondo y las tarjetas personalizados solo se aplicaban en modo claro. Al comparar el md v5 con el prototipo aparecieron diferencias de paleta.

## Decisión
1. El vendedor personaliza **4 colores por modo** (claro y oscuro): **8 en total**, con **Restablecer predeterminados** por modo.
2. Texto del header y de los botones calculado automáticamente (blanco o negro) según la luminancia.
3. Colores derivados (texto, bordes, píldora) calculados a partir de los elegidos.
4. Ajustes de paleta:
   - Píldora del precio y borde de tarjeta en oscuro: `#2C2C2E` (antes `#1C1C1E`).
   - Sombras en oscuro: 40 %, 45 % y 50 % de negro.
   - Se elimina `#9CA3AF`: los iconos inactivos usan el color del texto secundario.
   - Texto de menos de 14 px en modo claro: `#6E6E73`.
   - Modal: fondo negro al 50 %, radio 16, padding 20, ancho máximo 440; sombra provisional.
   - Píldora del precio totalmente redondeada (`9999px`).
   - WhatsApp `#1A7F4B` confirmado.

## Razón / detalle
- El vendedor pidió poder ajustar ambos modos y volver a los valores originales cuando quiera.
- El cálculo automático evita combinaciones ilegibles.
- `#2C2C2E` distingue la píldora de una tarjeta `#1C1C1E`.
- Las sombras al 4–8 % no se ven sobre fondo casi negro.
- `#6E6E73` cumple contraste WCAG AA en textos pequeños, donde `#8E8E93` no llega.
- Menos colores sueltos = paleta más coherente.

## Alternativas descartadas
- **Fondo y tarjetas solo en modo claro** (como el prototipo): el dueño quiere controlar ambos modos.
- **Personalizar todos los colores (texto, bordes…):** demasiadas opciones y riesgo de ilegibilidad.

## Consecuencias
- 8 columnas de color en la tabla `tienda`.
- Hay que definir y probar la fórmula de colores derivados ([P-12](../07-pendientes/pendientes.md#p-12)).
- Valores completos en [sistema-visual.md](../02-diseno/sistema-visual.md).
