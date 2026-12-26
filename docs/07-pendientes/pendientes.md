# Pendientes ⚠️

> Última actualización: 2026-12-26

Todo lo que está **pendiente o propuesto** en un solo lugar. **Nada de esto se implementa sin autorización del dueño.** Al cerrarlo, seguir las [reglas de mantenimiento](../README.md#reglas-de-mantenimiento).

## Abiertos

Ninguno por el momento.

## Cerrados

| ID | Tema | Resolución |
|---|---|---|
| P-03 | Probar fotos HEIC reales de iPhone con Cloudinary | Validado por el dueño probando los endpoints de subida, asociación a equipo y eliminación en Cloudinary (2026-12-26). |
| P-10 | Formato del link público del equipo | URL legible `/equipo/{slug}-{idCorto}` (ej. `/equipo/iphone-15-pro-256-gb-a8f3c1`); el UUID completo y el IMEI nunca se exponen en la URL pública. |
| P-12 | Fórmula de colores derivados | Texto principal por luminancia WCAG (`> 0.4 → #111111 / #FFFFFF`); texto secundario mezclando texto/tarjeta al 55–68 %; bordes y píldora al 10–15 %. |
| P-01 | Hosting del backend | **Render** ([DEC-022](../06-decisiones/DEC-022-render-backend.md), reemplaza [DEC-009](../06-decisiones/DEC-009-railway-etapa-inicial.md)). |
| P-02 | Sombra de modales | Se mantiene la del prototipo: `0 20px 50px rgba(0,0,0,.15)` (claro) / `.50` (oscuro). |
| P-04 | Uso del plan de Cloudinary en el panel | Aprobado mostrarlo en la pestaña **Cuenta** del vendedor vía endpoint protegido del backend (`GET /api/panel/cloudinary/uso`). |
| P-05 | Docker / Testcontainers | Sin Docker en Windows; se mantiene PostgreSQL local ([DEC-014](../06-decisiones/DEC-014-pruebas-con-postgresql-local.md)). |
| P-06 | Detalles de la sesión | **JWT** con vencimiento de **30 días** (guardado en cookie `HttpOnly`/`Secure`/`SameSite=Lax` para mantener mismo origen y seguridad), **5 intentos** → bloqueo de **3 minutos** y protección CSRF. |
| P-07 | Límites de las fotos | Máximo **15 MB** por archivo; sin compresión previa en el navegador (Cloudinary optimiza la entrega con `f_auto,q_auto`). |
| P-08 | Vista previa al compartir (Open Graph) | `{modelo} {capacidad} · {precio}` (en moneda configurada) / `Batería {bateria} % · {nombre tienda}`; catálogo general usa el logo de la tienda. |
| P-09 | Eliminar equipos y fotos | **Borrado definitivo** con confirmación y eliminación automática de las fotos en Cloudinary desde el backend. |
| P-11 | Chips de modelo en el catálogo | En Inicio: chips **por generación** solo si tienen equipos visibles. En Buscar: selector **específico por modelo** mostrando solo modelos que tienen equipos visibles. |
| P-13 | Meta de rendimiento | Confirmada como meta: **LCP < 2,5 s** en 4G para el catálogo (`RNF-10`). |
| P-14 | Orden del catálogo | Más recientes primero; reservados al final. |
| P-15 | Versión de PostgreSQL en hosting | Usar PostgreSQL 17 si está disponible; si no, la versión compatible con Npgsql. |
| P-16 | Herramienta para generar el hash de contraseña | `PasswordHasher` de ASP.NET Core Identity (PBKDF2 con sal) vía comando `dotnet run -- generar-hash`. |
| P-17 | Diseño técnico base (11 bloques) | Aprobado por el dueño ([DEC-019](../06-decisiones/DEC-019-diseno-tecnico-base.md)). |
| P-18 | Lista inicial de modelos | Aprobada la tabla inicial de [modelo-de-datos.md](../04-backend/modelo-de-datos.md#4-datos-iniciales-migraciones). |
| P-19 | Versión de Node en la PC del dueño | Verificado: el dueño cuenta con **Node `v26.15.0`**. |
| orig. 1 | Hosting etapa inicial | Reemplazado por `P-01` → Render ([DEC-022](../06-decisiones/DEC-022-render-backend.md)). |
| orig. 2 | Lista de modelos predefinida | Tabla editable desde iPhone 11 ([DEC-018](../06-decisiones/DEC-018-tabla-de-modelos.md)). |
| orig. 3 | Texto de la pestaña Tienda | Campo opcional "Descripción" en Mi tienda. |
| orig. 4 | Creación de la cuenta del vendedor | Datos iniciales por migración + cambio obligatorio ([DEC-012](../06-decisiones/DEC-012-usuario-inicial.md)). |
| orig. 5 | Radio de la píldora y sombras | Píldora `9999px`; sombra confirmada en `P-02`. |
| orig. §5 | Iconos inactivos, verde WhatsApp y contraste `#8E8E93` | Resueltos en [DEC-015](../06-decisiones/DEC-015-colores-personalizables-por-modo.md). |
