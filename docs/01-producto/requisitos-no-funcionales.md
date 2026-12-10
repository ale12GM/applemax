# Requisitos no funcionales

> Última actualización: 2026-12-10

| ID | Categoría | Requisito |
|---|---|---|
| RNF-01 | Responsive | Celular primero. También tablet y PC. Cortes de referencia: < 700 px (celular, 2 columnas), 700–999 px (tablet, 3 columnas), ≥ 1000 px (PC, 4 columnas y pestañas en el header). |
| RNF-02 | Imágenes | Entrega optimizada desde Cloudinary: formato y calidad automáticos y tamaños según uso (tarjeta, detalle, miniatura, vista previa). Ver [imagenes-cloudinary.md](../03-arquitectura/imagenes-cloudinary.md). |
| RNF-03 | Usabilidad del panel | Subir un equipo completo con fotos en **pocos minutos** desde el celular. |
| RNF-04 | Seguridad | Contraseña guardada con hash. Panel y endpoints `/api/panel/*` protegidos por sesión. Ver [seguridad.md](../03-arquitectura/seguridad.md). |
| RNF-05 | Privacidad | Código interno e IMEI **nunca** en la API pública ni en el HTML público. Verificado con una prueba automática. |
| RNF-06 | Validación | Validación de datos en el servidor (y también en el formulario para dar respuesta rápida). Validación de tipo de archivo en la subida de fotos. |
| RNF-07 | Compatibilidad | Últimas versiones de Chrome, Safari (iOS y macOS) y Firefox. |
| RNF-08 | Accesibilidad | Contraste mínimo WCAG AA (4.5:1 en texto normal). Zonas táctiles de al menos 44 × 44 px. Foco visible al navegar con teclado. `aria-label` en botones de solo icono. Textos alternativos en fotos. |
| RNF-09 | Compartir | Metadatos Open Graph para mostrar vista previa con foto al compartir en WhatsApp (catálogo y detalle). |
| RNF-10 | Rendimiento | ⚠️ Propuesta: catálogo con LCP < 2,5 s en 4G ([P-13](../07-pendientes/pendientes.md#p-13)). |
| RNF-11 | Costo | Operar con planes gratis o económicos (Vercel Hobby, Cloudinary Free, Railway). |
| RNF-12 | Mantenibilidad | Contratos compartidos generados (OpenAPI → TypeScript), documentación actualizada en el mismo commit, convenciones en [AGENTS.md](../../AGENTS.md). |
| RNF-13 | Portabilidad | Backend empaquetado con Dockerfile para poder cambiar de hosting sin reescribir. |
| RNF-14 | Idioma | Interfaz, mensajes de error y documentación en español. |
