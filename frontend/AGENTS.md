# AGENTS.md — frontend/

Complementa el [AGENTS.md de la raíz](../AGENTS.md). Leer ambos.

> Última actualización: 2026-12-22

## Reglas

1. **Español en el código:** componentes en PascalCase (`TarjetaEquipo`), variables y props en camelCase (`precioUsd`), rutas en kebab-case (`/panel/mi-tienda`). Archivos del framework en inglés (`page.tsx`, `layout.tsx`).
2. **Tipos de la API:** usar **solo** los de `src/contratos/api.d.ts` (generado). **No editarlo a mano** ni duplicar tipos de DTOs. Si falta algo, se cambia en el backend y se regenera.
3. **Llamadas a la API** siempre por el mismo origen: `/backend/...` (rewrite de Next.js). Nunca llamar al dominio del backend desde el navegador.
4. **Celular primero.** Probar en 375 px, 700 px (tablet) y 1000 px o más (PC).
5. **Colores solo con variables CSS / tokens** definidos en [sistema-visual.md](../docs/02-diseno/sistema-visual.md). Nada de colores sueltos en componentes: el vendedor puede cambiarlos.
6. **Accesibilidad:** zonas táctiles de al menos 44 px, contraste AA, foco visible, `aria-label` en botones de solo icono.
7. **Imágenes** desde Cloudinary con loader propio (formato y calidad automáticos). No usar la optimización de imágenes de Vercel. Ver [imagenes-cloudinary.md](../docs/03-arquitectura/imagenes-cloudinary.md).
8. **Nunca mostrar** IMEI fuera de `/panel`.
9. El prototipo (`docs/02-diseno/prototipo/`) es **referencia visual**; no copiar su JavaScript. Si difiere de `docs/02-diseno/*.md`, mandan los documentos.

## Comandos

```powershell
npm run dev
npm run lint
npm run contratos
npm run test
npm run test:e2e
```
