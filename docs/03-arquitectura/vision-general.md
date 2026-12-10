# Arquitectura — visión general

> Última actualización: 2026-12-10

## 1. Componentes

```mermaid
flowchart LR
    C["Navegador del cliente / vendedor"]
    subgraph Vercel["Vercel (plan gratis)"]
        N["Next.js 16<br/>carpeta frontend/"]
    end
    subgraph Railway["Railway ⚠️ etapa inicial"]
        A["API .NET 10<br/>carpeta backend/ (Docker)"]
        P[("PostgreSQL 17")]
    end
    CL["Cloudinary<br/>almacenamiento y entrega de fotos"]
    W["WhatsApp"]

    C -- "páginas y /backend/*" --> N
    N -- "rewrite /backend/* → API" --> A
    A --> P
    C -- "subida firmada de fotos" --> CL
    C -- "fotos optimizadas" --> CL
    C -- "wa.me con mensaje" --> W
```

| Componente | Responsabilidad |
|---|---|
| **Next.js (Vercel)** | Renderiza el catálogo público (con metadatos para compartir) y el panel. Reenvía `/backend/*` a la API para que todo sea **mismo origen** (la cookie de sesión es propia del dominio de Vercel). |
| **API .NET (Railway)** | Reglas de negocio, validación, autenticación, persistencia, firma de subidas a Cloudinary. Publica el contrato OpenAPI. |
| **PostgreSQL** | Equipos, fotos (solo `public_id`), modelos, tienda y usuario. |
| **Cloudinary** | Guarda las fotos y las entrega optimizadas. Las fotos **no pasan** por Vercel ni por la API. |
| **WhatsApp** | Cierre de la venta. Solo se usa el link `https://wa.me/<numero>?text=<mensaje>`. |

## 2. Flujos principales

### 2.1 Cliente abre el catálogo

```mermaid
sequenceDiagram
    participant Cl as Cliente
    participant N as Next.js (Vercel)
    participant A as API .NET
    participant DB as PostgreSQL
    participant CD as Cloudinary
    Cl->>N: GET /
    N->>A: GET /api/publico/tienda y /api/publico/equipos
    A->>DB: consulta (excluye vendidos, sin IMEI ni código)
    DB-->>A: filas
    A-->>N: EquipoPublicoDto[]
    N-->>Cl: HTML con tarjetas
    Cl->>CD: fotos (f_auto, q_auto, tamaño de tarjeta)
```

### 2.2 Vendedor sube un equipo con fotos

```mermaid
sequenceDiagram
    participant V as Vendedor (navegador)
    participant N as Next.js (/backend/*)
    participant A as API .NET
    participant CD as Cloudinary
    participant DB as PostgreSQL
    V->>N: POST /backend/api/panel/equipos (datos)
    N->>A: reenvía con la cookie de sesión
    A->>DB: INSERT equipo
    A-->>V: EquipoPanelDto (id)
    V->>N: POST /backend/api/panel/fotos/firma
    N->>A: reenvía
    A-->>V: firma + timestamp + carpeta
    V->>CD: subida directa del archivo con la firma
    CD-->>V: public_id, ancho, alto
    V->>N: POST /backend/api/panel/equipos/{id}/fotos (public_id…)
    N->>A: reenvía
    A->>DB: INSERT foto (orden)
```

### 2.3 Cliente consulta por WhatsApp

El botón arma `https://wa.me/{whatsapp}?text={mensaje codificado}` con el mensaje *"Hola, me interesa el {modelo} {capacidad} ({precio} USD). {link del equipo}"* y lo abre. No pasa por el backend.

## 3. Principios de arquitectura

1. **Mismo origen**: el navegador solo habla con el dominio de Vercel (y con Cloudinary para fotos). Evita CORS y permite cookies `SameSite` propias ([DEC-007](../06-decisiones/DEC-007-proxy-mismo-origen.md)).
2. **Backend como fuente de verdad** de reglas y contratos ([DEC-011](../06-decisiones/DEC-011-contratos-compartidos.md)).
3. **Separación público/panel** en la API: dos grupos de endpoints con DTOs distintos; los públicos nunca contienen datos privados.
4. **Portabilidad**: backend en Docker, frontend estándar de Next.js. Cambiar de hosting no exige reescribir.
5. **Costo mínimo**: fotos directo a Cloudinary; sin optimización de imágenes de Vercel.

## Documentos relacionados

- [Despliegue](despliegue.md) · [Seguridad](seguridad.md) · [Imágenes](imagenes-cloudinary.md) · [API](../04-backend/api.md)
