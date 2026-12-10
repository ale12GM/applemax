# frontend/ — Aplicación web de Manzana Shop

Catálogo público y panel del vendedor en **Next.js 16** (App Router) + React 19 + TypeScript + Tailwind CSS 4. Desplegado en **Vercel** (Root Directory: `frontend`).

> Última actualización: 2026-12-10 · Estado: 🟡 sin código todavía.

## Estructura prevista ⚠️ Propuesta

Ver [estructura-y-rutas.md](../docs/05-frontend/estructura-y-rutas.md).

## Cómo se ejecutará

```powershell
cd frontend
npm install
npm run dev               # http://localhost:3000
npm run contratos         # regenera src/contratos/api.d.ts desde ../contratos/openapi.json
npm run test              # Vitest
npm run test:e2e          # Playwright
```

Variables de entorno: [docs/08-desarrollo/entorno-local.md](../docs/08-desarrollo/entorno-local.md).

## Documentos relacionados

- [Sistema visual](../docs/02-diseno/sistema-visual.md)
- [Componentes](../docs/02-diseno/componentes.md)
- [Pantallas](../docs/02-diseno/pantallas.md)
- [Prototipo HTML](../docs/02-diseno/prototipo/prototipo.html)
