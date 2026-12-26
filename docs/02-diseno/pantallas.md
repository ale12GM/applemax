# Pantallas

> Última actualización: 2026-12-26
>
> Referencia visual interactiva: [prototipo.html](prototipo/prototipo.html) (botones "Ver como: Cliente / Vendedor"). Rutas en [estructura-y-rutas.md](../05-frontend/estructura-y-rutas.md).

## Catálogo público

Navegación: **Inicio · Buscar · Tienda** (barra inferior en celular/tablet, pestañas en el header en PC).

### Inicio
1. Fila de chips: "Todos" + generaciones que tienen equipos visibles (`P-11`), ordenados más recientes primero y reservados al final (`P-14`).
2. Grilla de **TarjetaEquipo** (2/3/4 columnas). Solo Disponibles y Reservados.
3. Si el catálogo no tiene equipos disponibles: panel centrado "Por ahora no hay equipos disponibles. Vuelve pronto." Si un chip o filtro no tiene resultados: "No hay equipos con esos filtros."

### Buscar
1. Barra superior con:
   - Campo "Buscar modelo o color" (placeholder "Buscar modelo o color (ej. iPhone 14 azul)")
   - Botón **Buscar** (al pulsarlo o presionar `Enter`, el panel de filtros se oculta automáticamente para mostrar los resultados)
   - Botón **Filtros** (muestra contador de filtros activos y abre/oculta el panel de filtros)
2. Panel colapsable de filtros:
   - Combobox / lista desplegable **Modelo** ("Todos los modelos" + lista de modelos)
   - Select **Capacidad** (Todas, 64 GB … 1 TB)
   - Select **Condición** (Todas, Nuevo, Seminuevo, Usado)
   - Select **Rango de precio** (Todos los precios, Hasta 400 USD, 400 – 600 USD, 600 – 800 USD, 800 – 1000 USD, 1000 – 1200 USD, 1200 – 1500 USD, Más de 1500 USD; si está activa la visualización en Bs., muestra los montos equivalentes en Bs.)
   - Select **Batería mínima** (Cualquiera, 80 %+, 85 %+, 90 %+, 95 %+, 100 %)
   - Botones **Ver resultados** (cierra los filtros) y **Quitar filtros**
3. Sobre la grilla: chips de filtros aplicados con `×` para quitar cualquiera de un toque + botón **Quitar todos** (facilita deshacer filtros tocados por error en celular).
4. Debajo, la grilla con resultados que se actualiza al escribir o cambiar filtros. Si no hay coincidencias: "No hay equipos con esos filtros." + botón **Quitar filtros**.

### Detalle del equipo
1. Botón secundario "← Volver al catálogo".
2. Dos columnas desde 800 px (galería | datos); una columna en celular.
3. **Galería:** foto grande + miniaturas.
4. **Datos:** título `{modelo} · {capacidad}`, precio grande (en USD o Bs. según la configuración de la tienda), lista de especificaciones (Condición, Batería, Capacidad, Color, Piezas cambiadas), descripción y botón **Consultar por WhatsApp** a todo el ancho (**solo visible si está activado** en Mi tienda; si está desactivado, simplemente no se renderiza ni deja aviso).
5. Si el equipo está reservado se muestra la etiqueta "Reservado".
6. Si está vendido o no existe: "Este equipo ya no está disponible." + enlace al catálogo.

### Tienda
Panel centrado: logo grande (72 px), nombre, descripción (si existe; por defecto *"iPhone nuevos y usados con el estado real de cada equipo."*), número de WhatsApp y botón **Escribir por WhatsApp** (con mensaje genérico, **solo visible si está activado** en Mi tienda; si está desactivado, simplemente no se renderiza ni deja aviso).

## Panel del vendedor

Header con título `Panel · {nombre}`. Debajo, chips **Equipos · Mi tienda · Cuenta**.

### Iniciar sesión
Campos "Usuario o correo" y "Contraseña", botón "Entrar". Error genérico.

### Cambio obligatorio (primer ingreso)
Mensaje "Por seguridad, cambia tu usuario y contraseña antes de continuar." Campos: contraseña actual, usuario nuevo, contraseña nueva (mínimo 8 caracteres), repetir contraseña. Hasta completarlo no se accede a otras pantallas ([RF-11](../01-producto/requisitos-funcionales.md)).

### Equipos
1. Título "Equipos" + botón principal **+ Agregar iPhone**.
2. Lista de **FilaEquipo** (vendidos atenuados).
3. Gestión de modelos: acceso desde esta pestaña mediante el botón secundario "Modelos" (lleva a `/panel/modelos`).

### Modal Agregar / Editar iPhone
Campos en este orden: Modelo (select) · Capacidad (select) · Color (combobox global con todos los colores de iPhone y colores ya usados, no depende del modelo; permite seleccionar, buscar o escribir manual) · Precio (USD) · Batería (%, **solo número entero sin decimales** de 0 a 100) · Condición · Piezas cambiadas · Descripción · IMEI (opcional, privado) · ZonaFotos (al agregar, reordenar o borrar fotos el modal mantiene su posición de scroll sin subir al inicio) · botones Cancelar / Guardar.

### Mi tienda
Nombre de la tienda · Número de WhatsApp · Subir logo · Descripción · Interruptor **Mostrar botón de WhatsApp** (activa/desactiva el botón con mensaje predeterminado) · Interruptor **Mostrar precios en Bolivianos (Bs.)** + campo manual **Tipo de cambio (1 USD = Bs.)** (visible y obligatorio cuando está activado; solo visual, los precios siguen administrándose en USD) · **Colores** (SelectorColor: modo claro y modo oscuro, cada uno con Restablecer) · Tema por defecto (Según el dispositivo / Claro / Oscuro) · Link del catálogo (solo lectura) + **Copiar link**.

### Cuenta
Usuario o correo · Contraseña actual · Nueva contraseña · Repetir nueva contraseña · **Guardar cambios** · **Cerrar sesión** · tarjeta informativa de **Uso de Cloudinary** (créditos mensuales consumidos de 25, vía backend).

## Estados comunes

> Todos los mensajes al usuario deben ser simples, claros y en español. **Nunca** mostrar códigos HTTP (`401`, `403`, `404`, `409`, `429`, `500`) ni etiquetas técnicas como `"Red:"` o `"Servidor:"` en la interfaz.

| Estado | Comportamiento |
|---|---|
| Cargando | Esqueletos (tarjetas grises) en grilla; spinner en botones. |
| Catálogo vacío | "Por ahora no hay equipos disponibles. Vuelve pronto." |
| Sin resultados (filtros/búsqueda) | "No hay equipos con esos filtros." |
| Equipo vendido o inexistente | "Este equipo ya no está disponible." + enlace al catálogo. |
| Inicio de sesión fallido | "Usuario o contraseña incorrectos." |
| Sin conexión / error inesperado | "No se pudo conectar. Intenta de nuevo." / "Ocurrió un error inesperado. Intenta de nuevo." |
| Demasiados intentos de ingreso | "Hiciste demasiados intentos. Espera un minuto e intenta de nuevo." |
| Modelo con equipos asociados | "No se puede eliminar este modelo porque tiene equipos asociados. Desactívalo en su lugar." |
| Guardado | Aviso "Cambios guardados". |
| Link copiado | Aviso "Link copiado". |
| Eliminar | Modal de confirmación "¿Eliminar este iPhone? No se puede deshacer." |
