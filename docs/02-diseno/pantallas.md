# Pantallas

> Última actualización: 2026-12-10
>
> Referencia visual interactiva: [prototipo.html](prototipo/prototipo.html) (botones "Ver como: Cliente / Vendedor"). Rutas en [estructura-y-rutas.md](../05-frontend/estructura-y-rutas.md).

## Catálogo público

Navegación: **Inicio · Buscar · Tienda** (barra inferior en celular/tablet, pestañas en el header en PC).

### Inicio
1. Fila de chips: "Todos" + modelos ([RF-02](../01-producto/requisitos-funcionales.md)).
2. Grilla de **TarjetaEquipo** (2/3/4 columnas). Solo Disponibles y Reservados.
3. Sin resultados: panel centrado "No hay equipos con esos filtros."

### Buscar
1. Panel con: campo "Buscar modelo o color" (placeholder "Ej. iPhone 14 azul"), selects **Capacidad** (Todas, 64 GB … 1 TB), **Condición** (Todas, Nuevo, Seminuevo, Usado) y **Precio máximo (USD)** (Sin límite, 400, 600, 800, 1000, 1200 ⚠️ valores del prototipo, [P-17](../07-pendientes/pendientes.md#p-17)).
2. Debajo, la grilla con resultados que se actualiza al escribir.

### Detalle del equipo
1. Botón secundario "← Volver al catálogo".
2. Dos columnas desde 800 px (galería | datos); una columna en celular.
3. **Galería:** foto grande + miniaturas.
4. **Datos:** título `{modelo} · {capacidad}`, precio grande, lista de especificaciones (Condición, Batería, Capacidad, Color, Piezas cambiadas), descripción y botón **Consultar por WhatsApp** a todo el ancho.
5. Si el equipo está reservado se muestra la etiqueta "Reservado".
6. Si está vendido o no existe: "Este equipo ya no está disponible" + enlace al catálogo.

### Tienda
Panel centrado: logo grande (72 px), nombre, descripción (si existe; por defecto *"iPhone nuevos y usados con el estado real de cada equipo."*), número de WhatsApp y botón **Escribir por WhatsApp**.

## Panel del vendedor

Header con título `Panel · {nombre}`. Debajo, chips **Equipos · Mi tienda · Cuenta**.

### Iniciar sesión
Campos "Usuario o correo" y "Contraseña", botón "Entrar". Error genérico.

### Cambio obligatorio (primer ingreso)
Mensaje "Por seguridad, cambia tu usuario y contraseña antes de continuar." Campos: usuario nuevo, contraseña nueva, repetir contraseña. Hasta completarlo no se accede a otras pantallas ([RF-11](../01-producto/requisitos-funcionales.md)).

### Equipos
1. Título "Equipos" + botón principal **+ Agregar iPhone**.
2. Lista de **FilaEquipo** (vendidos atenuados).
3. ⚠️ Gestión de modelos: acceso desde esta pestaña (botón secundario "Modelos") — ubicación propuesta, [P-17](../07-pendientes/pendientes.md#p-17).

### Modal Agregar / Editar iPhone
Campos en este orden: Modelo (select) · Capacidad (select) · Color (texto con sugerencias) · Precio (USD) · Batería (%) · Condición · Piezas cambiadas · Descripción · Código interno (opcional) · IMEI (opcional, privado) · ZonaFotos · botones Cancelar / Guardar.

### Mi tienda
Nombre de la tienda · Número de WhatsApp · Subir logo · Descripción · **Colores** (SelectorColor: modo claro y modo oscuro, cada uno con Restablecer) · Tema por defecto (Según el dispositivo / Claro / Oscuro) · Link del catálogo (solo lectura) + **Copiar link**.

### Cuenta
Usuario o correo · Contraseña actual · Nueva contraseña · Repetir nueva contraseña · **Guardar cambios** · **Cerrar sesión**.

## Estados comunes

| Estado | Comportamiento |
|---|---|
| Cargando | Esqueletos (tarjetas grises) en grilla; spinner en botones. |
| Error de red | Aviso "No se pudo conectar. Intenta de nuevo." |
| Guardado | Aviso "Cambios guardados". |
| Eliminar | Modal de confirmación "¿Eliminar este iPhone? No se puede deshacer." |
