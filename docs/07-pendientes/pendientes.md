# Pendientes ⚠️

> Última actualización: 2026-12-10

Todo lo que está **pendiente o propuesto** en un solo lugar. **Nada de esto se implementa sin autorización del dueño.** Al cerrarlo, seguir las [reglas de mantenimiento](../README.md#reglas-de-mantenimiento).

## Abiertos

### P-01
**Hosting de producción del backend y PostgreSQL.** Railway se usa en la etapa inicial ([DEC-009](../06-decisiones/DEC-009-railway-etapa-inicial.md)). Al pasar a producción: decidir si se queda Railway (gratis o Hobby USD 5/mes) u otra plataforma. También decidir si las vistas previas de `develop` usan un servicio de Railway aparte.

### P-02
**Sombra de modales.** Provisional: `0 20px 50px rgba(0,0,0,.15)` (claro) / `.50` (oscuro). Reemplazar por el valor real cuando el dueño diseñe el modal en Figma.

### P-03
**Probar fotos HEIC reales de iPhone** con la subida firmada y la entrega `f_auto` de Cloudinary antes de dar por cerrada la funcionalidad de fotos.

### P-04
**Idea: mostrar en el panel el uso del plan de Cloudinary** (créditos consumidos de los 25 mensuales). Opcional.

### P-05
**Docker / Testcontainers.** Hoy las pruebas usan PostgreSQL local ([DEC-014](../06-decisiones/DEC-014-pruebas-con-postgresql-local.md)). Si se instala Docker: migrar a Testcontainers y probar el Dockerfile localmente.

### P-06
**Detalles de la sesión.** Propuesta en [seguridad.md](../03-arquitectura/seguridad.md), sección 3: cookie `HttpOnly`/`Secure`/`SameSite=Lax`, 30 días con renovación deslizante, límite de 5 intentos de inicio de sesión por minuto, protección CSRF por tipo de contenido.

### P-07
**Límites de las fotos.** Tamaño máximo por archivo (propuesta: 15 MB) y si se comprime en el navegador antes de subir (propuesta: no, Cloudinary optimiza la entrega).

### P-08
**Vista previa al compartir.** El requisito está confirmado (RNF-09). Falta definir el texto del título y la descripción en Open Graph (propuesta: `{modelo} {capacidad} · {precio} USD` / `Batería {bateria} % · {nombre tienda}`) y qué imagen usar en el catálogo general (propuesta: el logo de la tienda).

### P-09
**Eliminar equipos y fotos.** ¿Borrado definitivo o lógico? ¿Se borran también las fotos en Cloudinary? Propuesta: borrado definitivo con confirmación y eliminación de las fotos en Cloudinary desde el backend, para no gastar almacenamiento.

### P-10
**Formato del link del equipo.** Propuesta A: `/equipo/{uuid}` (simple, estable). Propuesta B: `/equipo/iphone-15-pro-256-gb-{idCorto}` (más legible al compartir). Recomendación: B.

### P-11
**Chips de modelo en el catálogo.** ¿Todos los modelos activos o solo los que tienen equipos disponibles? Propuesta: solo los que tienen equipos visibles (evita chips vacíos), agrupados por generación ("iPhone 15" incluye 15, 15 Plus, 15 Pro y 15 Pro Max), como en el prototipo.

### P-12
**Fórmula de colores derivados.** Cuando el vendedor cambia tarjetas o fondo, calcular texto, texto secundario, borde y píldora. Propuesta: texto con la regla de luminancia; borde y píldora mezclando el color de tarjeta con el de texto (`color-mix` al 10–15 %); texto secundario al 55 % de opacidad del texto. Validar contraste AA.

### P-13
**Meta de rendimiento.** Propuesta: LCP < 2,5 s en 4G para el catálogo.

### P-14
**Orden del catálogo.** Propuesta: más recientes primero; reservados al final.

### P-15
**Versión de PostgreSQL en Railway.** Usar 17 si está disponible; si no, la que ofrezca, verificando compatibilidad con Npgsql.

### P-16
**Herramienta para generar el hash de contraseña** (usuario inicial y restablecimiento). Propuesta: comando de consola en la API (`dotnet run -- generar-hash`) que use el mismo `PasswordHasher`.

### P-17
**Diseño técnico propuesto, a aprobar en bloque o por partes:**
- Estructura de carpetas de [backend](../../backend/README.md) y [frontend](../05-frontend/estructura-y-rutas.md).
- Endpoints y DTOs de [api.md](../04-backend/api.md).
- Tipos, longitudes e índices de [modelo-de-datos.md](../04-backend/modelo-de-datos.md) (incluida validación Luhn del IMEI).
- Hash con `PasswordHasher` de ASP.NET Core Identity y contraseña mínima de 8 caracteres.
- Migraciones aplicadas al iniciar la API.
- Caché con revalidación de 60 s y filtros reflejados en la URL.
- Ubicación de la gestión de modelos (botón "Modelos" en Equipos → `/panel/modelos`).
- Valores del filtro de precio máximo (400, 600, 800, 1000, 1200 del prototipo).
- Librería de iconos Lucide; ESLint + Prettier; Scalar para explorar OpenAPI.
- Encabezados de seguridad en Next.js.
- GitHub Actions para pruebas y verificación del contrato.

### P-18
**Lista inicial de modelos.** Verificar con el dueño la tabla de [modelo-de-datos.md](../04-backend/modelo-de-datos.md#4-datos-iniciales-migraciones) (en especial los modelos de 2026, como un posible iPhone 17e) antes de crear la migración.

### P-19
**Actualizar Node a 24 LTS en la PC del dueño.** El intento automático con `winget install OpenJS.NodeJS.24` falló (código 1603, requiere permisos de administrador). Ejecutarlo manualmente en una terminal como administrador. Node 22 sirve mientras tanto.

## Cerrados

| ID original (contexto v5 §12) | Tema | Resolución |
|---|---|---|
| 1 | Hosting del backend y PostgreSQL | Railway para la etapa inicial ([DEC-009](../06-decisiones/DEC-009-railway-etapa-inicial.md)). Producción → [P-01](#p-01). |
| 2 | Lista de modelos predefinida | Tabla editable desde iPhone 11 ([DEC-018](../06-decisiones/DEC-018-tabla-de-modelos.md)). Lista exacta → [P-18](#p-18). |
| 3 | Texto de la pestaña Tienda | Campo opcional "Descripción" en Mi tienda; texto inicial del prototipo. |
| 4 | Creación de la cuenta del vendedor | Datos iniciales por migración + cambio obligatorio ([DEC-012](../06-decisiones/DEC-012-usuario-inicial.md)). |
| 5 | Radio de la píldora y sombras de modales | Píldora `9999px`. Sombra de modal provisional → [P-02](#p-02). |
| §5 | Iconos inactivos `#9CA3AF` y verde WhatsApp | Iconos con el texto secundario; WhatsApp `#1A7F4B` confirmado ([DEC-015](../06-decisiones/DEC-015-colores-personalizables-por-modo.md)). |
| §5 | Contraste de `#8E8E93` | `#6E6E73` para texto < 14 px en modo claro ([DEC-015](../06-decisiones/DEC-015-colores-personalizables-por-modo.md)). |
| §7 | Node 24 LTS | Confirmado como versión recomendada (instalación → [P-19](#p-19)). |
| §7 | Testcontainers | Reemplazado por PostgreSQL local ([DEC-014](../06-decisiones/DEC-014-pruebas-con-postgresql-local.md)). |
