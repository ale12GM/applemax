# Seguridad

> Última actualización: 2026-12-22

## 1. Modelo de amenazas (resumen)

| Activo | Riesgo | Protección |
|---|---|---|
| Panel del vendedor | Acceso no autorizado | Sesión con cookie segura, contraseña con hash, cambio obligatorio de la credencial inicial, límite de intentos de inicio de sesión. |
| IMEI | Exposición pública | DTOs públicos separados que no lo contienen + prueba automática. |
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
4. Generación del hash: `PasswordHasher` de ASP.NET Core Identity (PBKDF2 con sal) mediante comando de consola `dotnet run -- generar-hash`.

### 2.2 Contraseñas

- Hash con `PasswordHasher` de ASP.NET Core Identity (PBKDF2 con sal) ([DEC-019](../06-decisiones/DEC-019-diseno-tecnico-base.md)).
- Longitud mínima: 8 caracteres.
- Cambiar usuario o contraseña exige la **contraseña actual**.
- Nunca se registran contraseñas en logs.

### 2.3 Restablecer la contraseña

No hay "Olvidé mi contraseña" en la versión 1. Si el vendedor la olvida, **el dueño/desarrollador la cambia directamente en la base de datos**:

1. Generar el hash de una contraseña temporal con `dotnet run -- generar-hash`.
2. Ejecutar:
   ```sql
   UPDATE usuarios
   SET hash_contrasena = '<hash generado>',
       debe_cambiar_contrasena = true,
       actualizado_en = now();
   ```
3. Entregar la contraseña temporal al vendedor; al entrar se le pedirá cambiarla.

## 3. Sesión (JWT)

- Autenticación mediante **JWT** firmado por el backend (`Jwt__ClaveSecreta`), entregado en una **cookie segura** (`HttpOnly`, `Secure`, `SameSite=Lax`) a través del rewrite de mismo origen (`DEC-007`). Así se evita exponer el token a JavaScript/XSS.
- Vencimiento del token: **30 días** (~1 mes).
- Las peticiones que modifican datos (`POST`, `PUT`, `PATCH`, `DELETE`) solo aceptan `Content-Type: application/json` (o el encabezado `X-Solicitud: panel`) como defensa adicional contra CSRF.
- Límite de intentos de inicio de sesión: **5 intentos** fallidos por IP → bloqueo temporal de **3 minutos** (`RateLimiter` de ASP.NET Core).

## 4. Datos privados

- `imei` existe solo en `EquipoPanelDto` y en el formulario del panel.
- Los endpoints `/api/publico/*` usan `EquipoPublicoDto`, que **no tiene** esa propiedad (no basta con dejarla en `null`).
- Prueba obligatoria: recorrer todas las respuestas públicas y verificar que no aparezca la clave `imei` ([pruebas.md](../08-desarrollo/pruebas.md)).
- Las páginas públicas de Next.js solo consumen endpoints públicos.

## 5. Subida de fotos

- El backend firma solo los parámetros que él decide (carpeta, timestamp, tipos permitidos). El navegador no puede cambiar la carpeta.
- Solo formatos de imagen (`jpg`, `jpeg`, `png`, `webp`, `heic`, `heif`). Tamaño máximo: **15 MB** por archivo.
- La API valida que el `public_id` recibido pertenezca a la carpeta `manzana-shop/`.

## 6. Encabezados y transporte

- HTTPS en todos los entornos publicados (Vercel y Render lo dan por defecto).
- Encabezados de seguridad en Next.js: `X-Content-Type-Options: nosniff`, `Referrer-Policy: strict-origin-when-cross-origin`, `X-Frame-Options: DENY`.
