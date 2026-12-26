# frontend/ — Aplicación web de Manzana Shop

Catálogo público y panel del vendedor en **Next.js 16** (App Router) + React 19 + TypeScript + Tailwind CSS 4. Desplegado en **Vercel** (Root Directory: `frontend`).

> Última actualización: 2026-12-25 · Estado: 🟢 Parte 1 de 4 implementada (base, contratos, utilidades, sistema visual y componentes UI/navegación).

## Estructura

Ver [estructura-y-rutas.md](../docs/05-frontend/estructura-y-rutas.md).

## Comandos

```powershell
cd frontend
npm install
npm run dev               # http://localhost:3000
npm run contratos         # regenera src/contratos/api.d.ts desde ../contratos/openapi.json
npm run lint              # ESLint
npm run typecheck         # TypeScript (tsc --noEmit)
npm run format:check      # Prettier
npm run test              # Vitest (pruebas unitarias y componentes)
npm run build             # Compilación de producción
npm run test:e2e          # Playwright (se activa en la Parte 4)
```

Variables de entorno: copiar `.env.ejemplo` a `.env.local` y consultar [docs/08-desarrollo/entorno-local.md](../docs/08-desarrollo/entorno-local.md).

## Documentos relacionados

- [Sistema visual](../docs/02-diseno/sistema-visual.md)
- [Componentes](../docs/02-diseno/componentes.md)
- [Pantallas](../docs/02-diseno/pantallas.md)
- [Prototipo HTML](../docs/02-diseno/prototipo/prototipo.html)
