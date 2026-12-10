# API

> Última actualización: 2026-12-10
>
> ⚠️ **Diseño propuesto** de endpoints y DTOs, pendiente de aprobación ([P-17](../07-pendientes/pendientes.md#p-17)). Al implementarse, la fuente de verdad será `contratos/openapi.json` y este documento se mantiene sincronizado ([reglas](../README.md#reglas-de-mantenimiento)).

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
| 409 | Conflicto (código interno repetido, modelo con equipos) |
| 429 | Demasiados intentos de inicio de sesión |

## 2. Endpoints públicos (sin sesión)

Nunca devuelven `imei`, `codigoInterno` ni equipos vendidos.

| Método | Ruta | Descripción | Respuesta |
|---|---|---|---|
| GET | `/api/publico/tienda` | Nombre, descripción, WhatsApp, logo, colores y tema. | `TiendaPublicaDto` |
| GET | `/api/publico/equipos` | Catálogo. Filtros: `modelo` (id), `capacidadGb`, `condicion`, `precioMax`, `q` (texto en modelo y color). | `TarjetaEquipoDto[]` |
| GET | `/api/publico/equipos/{id}` | Detalle. 404 si no existe o está vendido. | `EquipoPublicoDto` |
| GET | `/api/publico/modelos` | Modelos para los chips ⚠️ [P-11](../07-pendientes/pendientes.md#p-11). | `ModeloDto[]` |

## 3. Autenticación

| Método | Ruta | Descripción |
|---|---|---|
| POST | `/api/autenticacion/iniciar-sesion` | `{ usuario, contrasena }` → crea la cookie. Responde `SesionDto`. |
| POST | `/api/autenticacion/cerrar-sesion` | Borra la cookie. |
| GET | `/api/autenticacion/sesion` | `SesionDto` `{ usuario, debeCambiarContrasena }` o 401. |

## 4. Endpoints del panel (requieren sesión)

Si `debeCambiarContrasena = true`, todos responden 403 excepto `PUT /api/panel/cuenta` y los de autenticación.

### Equipos

| Método | Ruta | Descripción | Cuerpo / Respuesta |
|---|---|---|---|
| GET | `/api/panel/equipos` | Todos, incluidos vendidos. | `EquipoPanelDto[]` |
| GET | `/api/panel/equipos/{id}` | Un equipo con IMEI y código. | `EquipoPanelDto` |
| POST | `/api/panel/equipos` | Crear. | `GuardarEquipoDto` → `EquipoPanelDto` (201) |
| PUT | `/api/panel/equipos/{id}` | Editar. | `GuardarEquipoDto` → `EquipoPanelDto` |
| PATCH | `/api/panel/equipos/{id}/estado` | Cambio rápido de estado. | `{ estado }` → 204 |
| DELETE | `/api/panel/equipos/{id}` | Eliminar ⚠️ [P-09](../07-pendientes/pendientes.md#p-09). | 204 |

### Fotos

| Método | Ruta | Descripción | Cuerpo / Respuesta |
|---|---|---|---|
| POST | `/api/panel/fotos/firma` | Firma para subir a Cloudinary. | `{ destino: "equipo" \| "logo" }` → `FirmaSubidaDto` |
| POST | `/api/panel/equipos/{id}/fotos` | Registrar foto subida (se agrega al final). | `{ publicId, ancho, alto }` → `FotoDto` |
| PUT | `/api/panel/equipos/{id}/fotos/orden` | Reordenar (el primero es portada). | `{ idsFotos: [] }` → 204 |
| DELETE | `/api/panel/equipos/{id}/fotos/{fotoId}` | Eliminar foto. | 204 |

### Modelos

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/panel/modelos` | Todos (activos e inactivos). |
| POST | `/api/panel/modelos` | Crear `{ nombre, orden }`. |
| PUT | `/api/panel/modelos/{id}` | Editar `{ nombre, orden, activo }`. |
| DELETE | `/api/panel/modelos/{id}` | Solo si no tiene equipos (si no, 409: desactivar). |

### Tienda

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/panel/tienda` | `TiendaPanelDto`. |
| PUT | `/api/panel/tienda` | Actualizar nombre, descripción, WhatsApp, logo, tema y los 8 colores. |
| POST | `/api/panel/tienda/colores/restablecer` | `{ modo: "claro" \| "oscuro" }` → vuelve a los predeterminados de ese modo. |

### Cuenta

| Método | Ruta | Descripción |
|---|---|---|
| PUT | `/api/panel/cuenta` | `{ contrasenaActual, usuarioNuevo, contrasenaNueva }`. Pone `debeCambiarContrasena = false`. |

## 5. DTOs principales

```ts
// Forma orientativa. Los tipos reales se generan en frontend/src/contratos/api.d.ts
type TarjetaEquipoDto = {
  id: string; modelo: string; capacidadGb: number; bateria: number;
  precioUsd: number; estado: "disponible" | "reservado"; portada: FotoDto | null;
};

type EquipoPublicoDto = TarjetaEquipoDto & {
  color: string; condicion: "nuevo" | "seminuevo" | "usado";
  piezasCambiadas: string | null; descripcion: string | null; fotos: FotoDto[];
};

type EquipoPanelDto = Omit<EquipoPublicoDto, "estado"> & {
  modeloId: number; estado: "disponible" | "reservado" | "vendido";
  codigoInterno: string | null; imei: string | null;
  creadoEn: string; actualizadoEn: string;
};

type GuardarEquipoDto = {
  modeloId: number; capacidadGb: number; color: string; precioUsd: number;
  condicion: "nuevo" | "seminuevo" | "usado"; bateria: number;
  piezasCambiadas?: string; descripcion?: string;
  codigoInterno?: string; imei?: string;
};

type FotoDto = { id: string; publicId: string; orden: number; ancho: number; alto: number };

type FirmaSubidaDto = { cloudName: string; apiKey: string; timestamp: number; firma: string; carpeta: string };

type TiendaPublicaDto = {
  nombre: string; descripcion: string | null; whatsapp: string; logoPublicId: string | null;
  temaPredeterminado: "sistema" | "claro" | "oscuro";
  colores: { claro: ColoresModo; oscuro: ColoresModo };
};
type ColoresModo = { header: string; fondo: string; tarjeta: string; acento: string };

type SesionDto = { usuario: string; debeCambiarContrasena: boolean };
```

## 6. OpenAPI

- Documento generado por `Microsoft.AspNetCore.OpenApi` (.NET 10) y exportado a `contratos/openapi.json`.
- En desarrollo se publica en `/openapi/v1.json` (con interfaz de exploración ⚠️ Scalar, propuesta).
- Procedimiento: [contratos-compartidos.md](../08-desarrollo/contratos-compartidos.md).
