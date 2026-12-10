# DEC-013 — Ramas main, develop, feature y hotfix

- **Estado:** Aceptada
- **Fecha:** 2026-12-10
- **Aprobada por:** dueño, 2026-12-10

## Contexto
Un único desarrollador, con despliegues automáticos en Vercel y Railway desde Git.

## Decisión
Ramas `main` (producción), `develop` (integración), `feature/<nombre>` (desde y hacia `develop`) y `hotfix/<nombre>` (desde `main`, vuelve a `main` y `develop`). Commits en español con prefijos `feat:`, `fix:`, `docs:`, `refactor:`, `chore:`, `test:`.

## Razón / detalle
- `main` siempre refleja lo que ve el cliente.
- `develop` permite probar en una vista previa de Vercel sin tocar producción.
- `hotfix` evita mezclar un arreglo urgente con trabajo a medio terminar en `develop` (incluido por orden, aunque se use poco).
- Prefijos: historial legible y posibilidad de generar notas de versión.

## Alternativas descartadas
- **Solo `main` + `feature/*` (trunk-based):** más simple, pero sin un entorno intermedio estable.
- **Git Flow completo con `release/*`:** excesivo para un solo desarrollador.

## Consecuencias
- Recordar fusionar los `hotfix` también en `develop`.
- Detalle en [flujo-git.md](../08-desarrollo/flujo-git.md).
