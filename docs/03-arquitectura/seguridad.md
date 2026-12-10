# Seguridad

> Última actualización: 2026-12-10

## 1. Modelo de amenazas (resumen)

| Activo | Riesgo | Protección |
|---|---|---|
| Panel del vendedor | Acceso no autorizado | Sesión con cookie segura, contraseña con hash, cambio obligatorio de la credencial inicial, límite de intentos de inicio de sesión. |
| IMEI y código interno | Exposición pública | DTOs públicos separados que no los contienen + prueba automática. |
| `ApiSecret` de Cloudinary | Robo y abuso de la cuenta | Solo en variables de entorno del backend; el navegador recibe firmas, nunca el secreto. |
| Base de datos | Inyección SQL | EF Core con consultas parametrizadas; nunca SQL concatenado. |
| Datos de entrada | Datos inválidos o maliciosos | Validación en el servidor; escape automático de React. |

## 2. Cuenta del vendedor

### 2.1 Usuario inicial ([DEC-012](../06-decisiones/DEC-012-usuario-inicial.md))

1. Una **migración de EF Core** inserta el único registro de `usuarios` con:
   - `usuario`: valor inicial acordado.
   - `hash_contrasena`: hash de la contraseña inicial (**nunca** texto plano en el repositorio).
   - `debe_cambiar_contrasena = true`.
2. La contraseña inicial se entrega al vendedor **por fuera del repositorio**.
3. En el **primer inicio de sesión** el panel obliga a cambiar usuario y contraseña ([RF-11](../01-producto/requisitos-funcionales.md)). Después la marca queda en `false` y el usuario personalizado queda guardado.
4. ⚠️ Cómo se genera el hash para la migración: [P-16](../07-pendientes/pendientes.md#p-16).

### 2.2 Contraseñas

- Hash con `PasswordHasher` de ASP.NET Core Identity (PBKDF2 con sal) ⚠️ propuesta ([P-17](../07-pendientes/pendientes.md#p-17)).
- Longitud mínima: 8 caracteres ⚠️ propuesta.
- Cambiar usuario o contraseña exige la **contraseña actual**.
- Nunca se registran contraseñas en logs.

### 2.3 Restablecer la contraseña

No hay "Olvidé mi contraseña" en la versión 1. Si el vendedor la olvida, **el dueño/desarrollador la cambia directamente en la base de datos**:

1. Generar el hash de una contraseña temporal (misma herramienta de [P-16](../07-pendientes/pendientes.md#p-16)).
2. Ejecutar:
   ```sql
   UPDATE usuarios
   SET hash_contrasena = '<hash generado>',
       debe_cambiar_contrasena = true,
       actualizado_en = now();
   ```
3. Entregar la contraseña temporal al vendedor; al entrar se le pedirá cambiarla.

## 3. Sesión ⚠️ detalle pendiente ([P-06](../07-pendientes/pendientes.md#p-06))

Propuesta:
- Autenticación por **cookie** de ASP.NET Core (`HttpOnly`, `Secure`, `SameSite=Lax`), emitida a través del rewrite, por lo que pertenece al dominio de Vercel.
- Duración: 30 días con renovación deslizante.
- Las peticiones que modifican datos (`POST`, `PUT`, `PATCH`, `DELETE`) solo aceptan `Content-Type: application/json` (o el encabezado `X-Solicitud: panel`) como defensa adicional contra CSRF.
- Límite de 5 intentos de inicio de sesión por minuto por IP (`RateLimiter` de ASP.NET Core).

## 4. Datos privados

- `imei` y `codigo_interno` existen solo en `EquipoPanelDto` y en los formularios del panel.
- Los endpoints `/api/publico/*` usan `EquipoPublicoDto`, que **no tiene** esas propiedades (no basta con dejarlas en `null`).
- Prueba obligatoria: recorrer todas las respuestas públicas y verificar que no aparezcan las claves `imei` ni `codigoInterno` ([pruebas.md](../08-desarrollo/pruebas.md)).
- Las páginas públicas de Next.js solo consumen endpoints públicos.

## 5. Subida de fotos

- El backend firma solo los parámetros que él decide (carpeta, timestamp, tipos permitidos). El navegador no puede cambiar la carpeta.
- Solo formatos de imagen (`jpg`, `jpeg`, `png`, `webp`, `heic`, `heif`). ⚠️ Tamaño máximo por archivo: [P-07](../07-pendientes/pendientes.md#p-07).
- La API valida que el `public_id` recibido pertenezca a la carpeta `manzana-shop/`.

## 6. Encabezados y transporte

- HTTPS en todos los entornos publicados (Vercel y Railway lo dan por defecto).
- Encabezados de seguridad en Next.js: `X-Content-Type-Options: nosniff`, `Referrer-Policy: strict-origin-when-cross-origin`, `X-Frame-Options: DENY` ⚠️ propuesta.
