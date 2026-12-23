# DEC-012 — Usuario inicial por migración con cambio obligatorio

- **Estado:** Aceptada ([P-16](../07-pendientes/pendientes.md#p-16) cerrado: `PasswordHasher` vía `dotnet run -- generar-hash`)
- **Fecha:** 2026-12-10
- **Aprobada por:** dueño, 2026-12-10

## Contexto
Hay un único vendedor y no hay registro de usuarios. El contexto v5 proponía crear la cuenta con variables de entorno al primer arranque.

## Decisión
El usuario se crea con los **datos iniciales de la base de datos** (migración de EF Core), con la contraseña **cifrada (hash)** y la marca `debe_cambiar_contrasena = true`. En el primer inicio de sesión el vendedor **debe cambiar usuario y contraseña**, que quedan guardados de forma permanente. Si olvida la contraseña, el dueño la cambia **directamente en la base de datos** (sin "Olvidé mi contraseña").

## Razón / detalle
- No depende de variables de entorno que haya que recordar borrar.
- El hash en la migración no revela la contraseña; aun así, la credencial inicial deja de servir en el primer ingreso.
- Restablecer en la BD es suficiente para un único usuario y evita configurar correos.

## Alternativas descartadas
- **Variables de entorno al primer arranque:** propuesta del contexto v5; el dueño prefirió los datos iniciales en la BD.
- **Pantalla de registro inicial:** riesgo de que otra persona la use primero.
- **Recuperación por correo:** complejidad y costo injustificados para un usuario.

## Consecuencias
- La contraseña inicial se entrega al vendedor por fuera del repositorio.
- Procedimiento de restablecimiento documentado en [seguridad.md](../03-arquitectura/seguridad.md#23-restablecer-la-contraseña).
