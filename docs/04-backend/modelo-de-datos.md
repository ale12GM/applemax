# Modelo de datos

> Última actualización: 2026-12-22
>
> Campos, reglas de negocio, tipos, longitudes e índices confirmados ([DEC-019](../06-decisiones/DEC-019-diseno-tecnico-base.md)). Vista interactiva: [diagrama-er.html](../09-diagramas/diagrama-er.html). **Al modificar cualquier tabla, columna, tipo, clave o índice, actualizar ambos archivos en el mismo commit.**

## 1. Diagrama

```mermaid
erDiagram
    modelos ||--o{ equipos : "clasifica"
    equipos ||--o{ fotos_equipo : "tiene"
    modelos {
        int id PK
        varchar nombre UK
        int orden
        bool activo
    }
    equipos {
        uuid id PK
        int modelo_id FK
        int capacidad_gb
        varchar color
        numeric precio_usd
        varchar condicion
        smallint bateria
        varchar piezas_cambiadas
        text descripcion
        varchar estado
        char imei
        timestamptz creado_en
        timestamptz actualizado_en
    }
    fotos_equipo {
        uuid id PK
        uuid equipo_id FK
        varchar public_id
        int orden
        int ancho
        int alto
        timestamptz creado_en
    }
    tienda {
        int id PK
        varchar nombre
        varchar descripcion
        varchar whatsapp
        varchar logo_public_id
        bool mostrar_whatsapp
        bool mostrar_en_bs
        numeric tipo_cambio_bs
        varchar tema_predeterminado
        char color_header_claro
        char color_fondo_claro
        char color_tarjeta_claro
        char color_acento_claro
        char color_header_oscuro
        char color_fondo_oscuro
        char color_tarjeta_oscuro
        char color_acento_oscuro
        timestamptz actualizado_en
    }
    usuarios {
        int id PK
        varchar usuario UK
        varchar hash_contrasena
        bool debe_cambiar_contrasena
        timestamptz actualizado_en
    }
```

## 2. Tablas

### equipos

| Columna | Tipo | Obligatorio | Reglas |
|---|---|---|---|
| `id` | `uuid` | ✅ | Generado. La URL pública usa formato legible `/equipo/{slug}-{idCorto}` (cierre de `P-10`). |
| `modelo_id` | `int` → `modelos.id` | ✅ | Debe ser un modelo activo al crear. |
| `capacidad_gb` | `int` | ✅ | Uno de: `64`, `128`, `256`, `512`, `1024` (se muestra "1 TB"). |
| `color` | `varchar(40)` | ✅ | Texto libre, recortado. **No depende del modelo:** el formulario muestra un combobox global con colores comunes de iPhone + colores ya usados, permitiendo buscar o escribir manualmente. |
| `precio_usd` | `numeric(10,2)` | ✅ | Mayor que 0. Se muestra sin decimales si son ,00. |
| `condicion` | `varchar(12)` | ✅ | `nuevo`, `seminuevo`, `usado`. |
| `bateria` | `smallint` | ✅ | **Número entero sin decimales**, de 0 a 100. |
| `piezas_cambiadas` | `varchar(300)` | — | Texto. Vacío = "Ninguna". |
| `descripcion` | `text` | — | Máximo 2.000 caracteres. |
| `estado` | `varchar(12)` | ✅ | `disponible` (por defecto), `reservado`, `vendido`. |
| `imei` | `char(15)` | — | **Privado.** Exactamente 15 dígitos con validación de dígito de control (Luhn). |
| `creado_en` | `timestamptz` | ✅ | Automático. |
| `actualizado_en` | `timestamptz` | ✅ | Automático. |

Índices propuestos: `(estado)`, `(modelo_id)`.

### fotos_equipo

| Columna | Tipo | Obligatorio | Reglas |
|---|---|---|---|
| `id` | `uuid` | ✅ | |
| `equipo_id` | `uuid` → `equipos.id` | ✅ | Borrado en cascada. |
| `public_id` | `varchar(255)` | ✅ | Debe empezar con `manzana-shop/`. |
| `orden` | `int` | ✅ | 0 = portada. Sin huecos tras reordenar. |
| `ancho`, `alto` | `int` | ✅ | Del resultado de Cloudinary (para reservar espacio y evitar saltos). |
| `creado_en` | `timestamptz` | ✅ | |

Sin límite de fotos por equipo.

### modelos

| Columna | Tipo | Obligatorio | Reglas |
|---|---|---|---|
| `id` | `int` (identidad) | ✅ | |
| `nombre` | `varchar(40)` | ✅ | Único. Ej. "iPhone 15 Pro". |
| `orden` | `int` | ✅ | Orden en selects y chips (más nuevos primero). |
| `activo` | `bool` | ✅ | Desactivado = no aparece al crear equipos. No se borra si tiene equipos. |

### tienda (un único registro, `id = 1`)

| Columna | Tipo | Obligatorio | Valor inicial |
|---|---|---|---|
| `nombre` | `varchar(60)` | ✅ | `Manzana Shop` |
| `descripcion` | `varchar(300)` | — | `iPhone nuevos y usados con el estado real de cada equipo.` |
| `whatsapp` | `varchar(15)` | ✅ | Formato internacional **solo dígitos**, sin `+` ni espacios. Prefijo por defecto en el formulario: `591`. |
| `logo_public_id` | `varchar(255)` | — | — (se muestran las iniciales) |
| `mostrar_whatsapp` | `bool` | ✅ | `true` (si es `false`, oculta los botones de WhatsApp en detalle y Tienda) |
| `mostrar_en_bs` | `bool` | ✅ | `false` (solo visual; `equipos.precio_usd` siempre se almacena en USD) |
| `tipo_cambio_bs` | `numeric(10,2)` | — | `null` (obligatorio y mayor que 0 cuando `mostrar_en_bs = true`) |
| `tema_predeterminado` | `varchar(10)` | ✅ | `sistema` (`sistema`, `claro`, `oscuro`) |
| `color_header_claro` | `char(7)` | ✅ | `#1A1A1A` |
| `color_fondo_claro` | `char(7)` | ✅ | `#F9F9F9` |
| `color_tarjeta_claro` | `char(7)` | ✅ | `#FFFFFF` |
| `color_acento_claro` | `char(7)` | ✅ | `#111111` |
| `color_header_oscuro` | `char(7)` | ✅ | `#1A1A1A` |
| `color_fondo_oscuro` | `char(7)` | ✅ | `#0B0B0C` |
| `color_tarjeta_oscuro` | `char(7)` | ✅ | `#1C1C1E` |
| `color_acento_oscuro` | `char(7)` | ✅ | `#F5F5F7` |
| `actualizado_en` | `timestamptz` | ✅ | |

Colores: formato `#RRGGBB`. "Restablecer predeterminados" vuelve a los valores iniciales del modo correspondiente.

### usuarios (un único registro)

| Columna | Tipo | Obligatorio | Reglas |
|---|---|---|---|
| `id` | `int` | ✅ | |
| `usuario` | `varchar(100)` | ✅ | Usuario o correo. Único. Se compara sin distinguir mayúsculas. |
| `hash_contrasena` | `varchar(200)` | ✅ | Nunca texto plano. |
| `debe_cambiar_contrasena` | `bool` | ✅ | `true` en el registro inicial. |
| `actualizado_en` | `timestamptz` | ✅ | |

Ver [seguridad.md](../03-arquitectura/seguridad.md#2-cuenta-del-vendedor).

## 3. Enumeraciones en C#

```csharp
public enum Condicion { Nuevo, Seminuevo, Usado }
public enum EstadoEquipo { Disponible, Reservado, Vendido }
public enum Tema { Sistema, Claro, Oscuro }
```

Se guardan como texto en minúsculas (`nuevo`, `disponible`, `sistema`) y se serializan igual en JSON.

## 4. Datos iniciales (migraciones)

1. **Tienda** con los valores iniciales de la tabla anterior.
2. **Usuario** inicial ([DEC-012](../06-decisiones/DEC-012-usuario-inicial.md)).
3. **Modelos** desde el iPhone 11 ([DEC-018](../06-decisiones/DEC-018-tabla-de-modelos.md)). Lista inicial aprobada por el dueño (cierre de `P-18`):

| Generación | Modelos |
|---|---|
| 11 (2019) | iPhone 11 · iPhone 11 Pro · iPhone 11 Pro Max |
| SE (2020) | iPhone SE (2.ª generación) |
| 12 (2020) | iPhone 12 mini · iPhone 12 · iPhone 12 Pro · iPhone 12 Pro Max |
| 13 (2021) | iPhone 13 mini · iPhone 13 · iPhone 13 Pro · iPhone 13 Pro Max |
| SE (2022) | iPhone SE (3.ª generación) |
| 14 (2022) | iPhone 14 · iPhone 14 Plus · iPhone 14 Pro · iPhone 14 Pro Max |
| 15 (2023) | iPhone 15 · iPhone 15 Plus · iPhone 15 Pro · iPhone 15 Pro Max |
| 16 (2024–2025) | iPhone 16e · iPhone 16 · iPhone 16 Plus · iPhone 16 Pro · iPhone 16 Pro Max |
| 17 (2025–2026) | iPhone 17 · iPhone Air · iPhone 17 Pro · iPhone 17 Pro Max · (verificar iPhone 17e) |

## 5. Mapeo a DTOs

| Campo | `EquipoPublicoDto` | `EquipoPanelDto` |
|---|---|---|
| id, modelo, capacidadGb, color, precioUsd, bateria, estado, fotos | ✅ | ✅ |
| condicion, piezasCambiadas, descripcion | ✅ (solo detalle) | ✅ |
| imei | ❌ **nunca** | ✅ |
| creadoEn, actualizadoEn | ❌ | ✅ |

Detalle de endpoints en [api.md](api.md).
