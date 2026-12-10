# DEC-008 — Venta por WhatsApp, sin carrito ni pagos

- **Estado:** Aceptada
- **Fecha:** 2026-12-09
- **Aprobada por:** dueño (contexto v5)

## Contexto
La tienda es pequeña y hoy vende conversando con cada cliente. Los equipos usados requieren preguntas y negociación.

## Decisión
La venta se cierra por **WhatsApp**. Sin carrito, pagos en línea ni registro de clientes. El detalle tiene un botón **Consultar por WhatsApp** con el mensaje prellenado: *"Hola, me interesa el {modelo} {capacidad} ({precio} USD). {link del equipo}"*.

## Razón / detalle
- Así vende hoy la tienda; los clientes ya usan WhatsApp.
- Elimina pasarelas de pago, comisiones, datos personales y obligaciones legales.
- El link del equipo en el mensaje permite al vendedor saber exactamente de cuál se habla (agregado el 2026-12-10).

## Alternativas descartadas
- **Carrito + pasarela de pago:** fuera de alcance de la versión 1.

## Consecuencias
- No hay registro de ventas en el sistema más allá del estado "Vendido".
- El número de WhatsApp de la tienda debe estar siempre correcto (formato internacional, solo dígitos; prefijo por defecto `591`).
