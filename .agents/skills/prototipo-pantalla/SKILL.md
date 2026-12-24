---
name: prototipo-pantalla
description: >-
  Flujo mockup-first para diseñar o actualizar una pantalla en HTML en
  docs/02-diseno/prototipo/ antes de implementarla en Next.js. Usar cuando el dueño
  pida ver, probar o diseñar visualmente un mockup o pantalla nueva o modificada.
---

# Prototipo / mockup de pantalla

Validar visualmente en el navegador antes de escribir código de producción en `frontend/`.

## Pasos

1. **Leer solo diseño relevante:** [docs/02-diseno/prototipo/README.md](../../../docs/02-diseno/prototipo/README.md), [sistema-visual.md](../../../docs/02-diseno/sistema-visual.md), [componentes.md](../../../docs/02-diseno/componentes.md) y [pantallas.md](../../../docs/02-diseno/pantallas.md).
2. **Crear o actualizar el mockup en `docs/02-diseno/prototipo/`:**
   - Si es un ajuste puntual, actualizar `prototipo.html`.
   - Si el prototipo crece a varias pantallas separadas, crear archivos HTML por flujo y extraer CSS/datos demo compartidos en `docs/02-diseno/prototipo/compartido/` (no crear esa carpeta si no hace falta).
   - Usar únicamente datos ficticios y variables CSS alineadas con `sistema-visual.md` (modo claro y oscuro).
   - Probar anchos de celular (< 700 px), tablet (700–999 px) y PC (≥ 1000 px).
3. **Respetar las reglas de prototipo:**
   - Es **referencia visual, no código de producción** (su JS nunca se copia a `frontend/`).
   - Si surge una diferencia de diseño con `docs/02-diseno/*.md`, **mandan los documentos** (o proponer el cambio explícitamente al dueño).
   - No mostrar IMEI en vistas públicas.
4. **Actualizar [docs/02-diseno/prototipo/README.md](../../../docs/02-diseno/prototipo/README.md)** con los cambios hechos o diferencias pendientes, y marcar el mockup para revisión del dueño en el navegador.

## Validación final

- El archivo HTML se abre directo en el navegador sin errores de consola ni dependencias externas obligatorias.
- Respeta los textos estándar de `RF-23`, modo claro/oscuro y zonas táctiles ≥ 44 px.
