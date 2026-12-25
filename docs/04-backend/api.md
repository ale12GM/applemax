# API

> Última actualización: 2026-12-24
>
> Diseño de endpoints y DTOs confirmado ([DEC-019](../06-decisiones/DEC-019-diseno-tecnico-base.md)). Al implementarse, la fuente de verdad será `contratos/openapi.json` y este documento se mantiene sincronizado ([reglas](../README.md#reglas-de-mantenimiento)).

## 1. Convenciones

- Base en la API: `/api`. Desde el navegador se llama a través del rewrite: `/backend/api/...`.
- JSON en camelCase. Enumeraciones como texto en minúsculas (`"disponible"`).
- Fechas en ISO 8601 UTC.
- Errores con **ProblemDetails** (RFC 9457) y mensajes en español:

```json
{
  "type": "https://manzana-shop/errores/validacion",
  "title": "Datos inválidos",
  "status": 400,
  "errors": { "bateria": ["La batería debe estar entre 0 y 100."] }
}
```

| Código | Uso |
|---|---|
| 200 / 201 / 204 | Éxito / creado / sin contenido |
| 400 | Validación |
| 401 | Sin sesión |
| 403 | Sesión con cambio de contraseña obligatorio pendiente |
| 404 | No existe (o vendido, en la API pública) |
| 409 | Conflicto (modelo con equipos asociados) |
| 429 | Demasiados intentos de inicio de sesión |
| 502 / 503 | Error de comunicación con Cloudinary / Cloudinary no configurado |

## 2. Endpoints públicos (sin sesión)

Nunca devuelven `imei`, UUID completo del equipo ni equipos vendidos.

| Método | Ruta | Descripción | Respuesta |
|---|---|---|---|
| GET | `/api/publico/tienda` | Nombre, descripción, WhatsApp, logo, opciones de visualización (WhatsApp y moneda en Bs.), colores y tema. | `TiendaPublicaDto` |
| GET | `/api/publico/equipos` | Catálogo (más recientes primero; reservados al final). Filtros: `modelo` (id), `capacidadGb`, `condicion`, `precioMin`, `precioMax`, `bateriaMin`, `q` (texto sin distinguir mayúsculas ni tildes en modelo y color). | `TarjetaEquipoDto[]` |
| GET | `/api/publico/equipos/{id}` | Detalle. Acepta slug legible `{slug}-{idCorto}` (`P-10`), `idCorto` (6 hex) o UUID. 404 si no existe, es inválido o está vendido. | `EquipoPublicoDto` |
| GET | `/api/publico/modelos` | Solo modelos activos con equipos visibles (Inicio agrupa por generación; Buscar lista modelos específicos). | `ModeloPublicoDto[]` |

## 3. Autenticación

| Método | Ruta | Descripción |
|---|---|---|
| POST | `/api/autenticacion/iniciar-sesion` | `{ usuario, contrasena }` → emite JWT (30 días) en cookie `HttpOnly`. Responde `SesionDto`. 5 intentos fallidos bloquean 3 min. |
| POST | `/api/autenticacion/cerrar-sesion` | Borra la cookie. |
| GET | `/api/autenticacion/sesion` | `SesionDto` `{ usuario, debeCambiarContrasena }` o 401. |

## 4. Endpoints del panel (requieren sesión)

Si `debeCambiarContrasena = true`, todos responden 403 excepto `PUT /api/panel/cuenta` y los de autenticación.

### Equipos

| Método | Ruta | Descripción | Cuerpo / Respuesta |
|---|---|---|---|
| GET | `/api/panel/equipos` | Todos, incluidos vendidos. | `EquipoPanelDto[]` |
| GET | `/api/panel/equipos/{id}` | Un equipo con IMEI. | `EquipoPanelDto` |
| POST | `/api/panel/equipos` | Crear. | `GuardarEquipoDto` → `EquipoPanelDto` (201) |
| PUT | `/api/panel/equipos/{id}` | Editar. | `GuardarEquipoDto` → `EquipoPanelDto` |
| PATCH | `/api/panel/equipos/{id}/estado` | Cambio rápido de estado. | `{ estado }` → 204 |
| DELETE | `/api/panel/equipos/{id}` | Borrado definitivo del equipo y sus fotos en Cloudinary. | 204 |

### Fotos

| Método | Ruta | Descripción | Cuerpo / Respuesta |
|---|---|---|---|
| POST | `/api/panel/fotos/firma` | Firma SHA-1 para subir directo a Cloudinary (`equipo` → `manzana-shop/equipos`, `logo` → `manzana-shop/tienda`). Nunca expone `ApiSecret`. | `{ destino: "equipo" \| "logo" }` → `FirmaSubidaDto` |
| POST | `/api/panel/equipos/{id}/fotos` | Registrar foto subida en `manzana-shop/equipos/` (se agrega al final; 409 si la foto ya está registrada en ese equipo). | `{ publicId, ancho, alto }` → `FotoDto` (201) |
| PUT | `/api/panel/equipos/{id}/fotos/orden` | Reordenar (exactamente todas las fotos actuales, sin duplicados ni huecos; `0` = portada). | `{ idsFotos: [] }` → 204 |
| DELETE | `/api/panel/equipos/{id}/fotos/{fotoId}` | Eliminar foto en Cloudinary y BD, y recompactar el orden (`0..n-1`). | 204 |

### Modelos

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/panel/modelos` | Todos (activos e inactivos), con `cantidadEquipos` por modelo (`ModeloPanelDto[]`). |
| POST | `/api/panel/modelos` | Crear `{ nombre, orden }` → `ModeloPanelDto` (201) / 409 si nombre duplicado. |
| PUT | `/api/panel/modelos/{id}` | Editar `{ nombre, orden, activo }` → `ModeloPanelDto` / 409 si nombre duplicado. |
| DELETE | `/api/panel/modelos/{id}` | Solo si no tiene equipos (si no, 409: desactivar). |

### Tienda

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/panel/tienda` | `TiendaPanelDto`. |
| PUT | `/api/panel/tienda` | Actualizar nombre, descripción, WhatsApp, logo (`manzana-shop/tienda/`; elimina el logo anterior en Cloudinary si se reemplaza o quita), `mostrarWhatsapp`, `mostrarEnBs`, `tipoCambioBs` (obligatorio > 0 si `mostrarEnBs = true`), tema y los 8 colores → `TiendaPanelDto` (502/503 si falla Cloudinary al borrar el logo anterior). |
| POST | `/api/panel/tienda/colores/restablecer` | `{ modo: "claro" \| "oscuro" }` → vuelve a los predeterminados de ese modo y devuelve `TiendaPanelDto`. |

### Cuenta y uso de Cloudinary

| Método | Ruta | Descripción |
|---|---|---|
| PUT | `/api/panel/cuenta` | `{ contrasenaActual, usuarioNuevo, contrasenaNueva }`. Pone `debeCambiarContrasena = false`. |
| GET | `/api/panel/cloudinary/uso` | Uso mensual del plan de Cloudinary (`creditosUsados`, `creditosLimite`, `porcentaje`, `almacenamientoBytes`, `anchoBandaBytes`, `transformaciones`) para mostrarlo en Cuenta. |

## 5. DTOs principales

```ts
// Forma orientativa. Los tipos reales se generan en frontend/src/contratos/api.d.ts
type TarjetaEquipoDto = {
  id: string; // idCorto de 6 hex (nunca el UUID completo)
  slug: string; // ej. "iphone-15-pro-256-gb-a8f3c1" (P-10)
  modeloId: number; modelo: string; capacidadGb: number; color: string;
  condicion: "nuevo" | "seminuevo" | "usado"; bateria: number;
  precioUsd: number; estado: "disponible" | "reservado"; portada: FotoDto | null;
};

type EquipoPublicoDto = TarjetaEquipoDto & {
  piezasCambiadas: string | null; descripcion: string | null; fotos: FotoDto[];
};

type ModeloPublicoDto = { id: number; nombre: string; orden: number };

type EquipoPanelDto = Omit<EquipoPublicoDto, "id" | "slug" | "estado"> & {
  id: string; // UUID completo del equipo
  estado: "disponible" | "reservado" | "vendido";
  imei: string | null;
  creadoEn: string; actualizadoEn: string;
};

type GuardarEquipoDto = {
  modeloId: number; capacidadGb: number; color: string; precioUsd: number;
  condicion: "nuevo" | "seminuevo" | "usado"; bateria: number;
  piezasCambiadas?: string; descripcion?: string;
  imei?: string;
};

type FotoDto = { id: string; publicId: string; orden: number; ancho: number; alto: number };

type FirmaSubidaDto = { cloudName: string; apiKey: string; timestamp: number; firma: string; carpeta: string };

type TiendaPublicaDto = {
  nombre: string; descripcion: string | null; whatsapp: string; logoPublicId: string | null;
  mostrarWhatsapp: boolean; mostrarEnBs: boolean; tipoCambioBs: number | null;
  temaPredeterminado: "sistema" | "claro" | "oscuro";
  colores: { claro: ColoresModo; oscuro: ColoresModo };
};
type ColoresModo = { header: string; fondo: string; tarjeta: string; acento: string };

type ModeloPanelDto = {
  id: number; nombre: string; orden: number; activo: boolean; cantidadEquipos: number;
};

type TiendaPanelDto = TiendaPublicaDto & { actualizadoEn: string };

type SesionDto = { usuario: string; debeCambiarContrasena: boolean };

type UsoCloudinaryDto = {
  creditosUsados: number; creditosLimite: number; porcentaje: number;
  almacenamientoBytes: number; anchoBandaBytes: number; transformaciones: number;
};
```

## 6. OpenAPI

- Documento generado por `Microsoft.AspNetCore.OpenApi` (.NET 10) y exportado a `contratos/openapi.json`.
- En desarrollo se publica en `/openapi/v1.json` (con **Scalar** para exploración interactiva).
- Procedimiento: [contratos-compartidos.md](../08-desarrollo/contratos-compartidos.md).
