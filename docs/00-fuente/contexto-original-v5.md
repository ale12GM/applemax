# Manzana Shop — Catálogo web de iPhones (Contexto v5)

> **Convención:** lo que no tiene marca está confirmado por el dueño. Lo marcado con ⚠️ es una propuesta o está pendiente. No se implementa nada ⚠️ sin autorización.
> Última actualización: 2026-12-09.

## 1. Idea general
Aplicación web para que **una sola persona (el hermano del dueño)** suba y administre el catálogo de iPhones, nuevos y usados, de la tienda **Manzana Shop**. Hay un catálogo público que se comparte con un link y un panel privado para el vendedor. La venta se cierra por WhatsApp.

## 2. Decisiones confirmadas
- Solo marca **iPhone**. Un único vendedor y una única tienda. Sin registro de otros usuarios.
- Sin carrito, pagos en línea ni clientes registrados. Los clientes no necesitan cuenta.
- La tarjeta del catálogo **no muestra la condición**; esa va solo en el detalle.
- **Precios solo en USD.**
- **Equipos vendidos:** nunca aparecen en el catálogo público. Solo el vendedor los ve en su panel, atenuados y con la etiqueta "Vendido".
- **Código interno:** código que el vendedor asigna a cada equipo para diferenciar dos celulares parecidos (ej. MS-015). **Solo lo ve el vendedor** en su panel. Opcional.
- **IMEI:** solo se guarda, privado, visible solo para el vendedor dentro del formulario de editar/agregar. **Opcional.** Nunca sale en la API pública.
- **Sin límite de fotos** por equipo.
- Frontend en **Vercel plan gratis** (el dueño asume el riesgo por uso comercial; si hay problemas, se cambia el hosting del frontend).
- Imágenes en **Cloudinary**.
- Frontend **Next.js** (React) + Tailwind. Backend **C# con .NET 10**. Base de datos **PostgreSQL**.
- Personalización nivel B: varios colores independientes, editables en **Mi tienda**.
- Modo claro y oscuro; el cliente puede cambiarlo.
- Fuente: del sistema en Apple (SF Pro); en otros dispositivos la más parecida (Inter). SF Pro no se puede subir a un sitio web por su licencia.
- Dominio: el que entregue Vercel.
- Pestañas: público **Inicio · Buscar · Tienda**; panel **Equipos · Mi tienda · Cuenta**.
- Acento de botones: `#111111` en modo claro; **blanco `#F5F5F7` en modo oscuro**. El vendedor puede cambiarlo.

## 3. Interfaz

### 3.1 Catálogo público
Tarjetas (2 columnas en celular, 3 en tablet, 4 en PC) con: foto, modelo, batería %, capacidad y precio en USD. Chips de modelo, buscador y filtros (capacidad, condición, precio máximo). Los reservados se ven con la etiqueta "Reservado".

### 3.2 Detalle (con link propio)
Galería de fotos, modelo, capacidad, color, precio, condición (Nuevo / Seminuevo / Usado), batería %, piezas cambiadas, descripción y botón **Consultar por WhatsApp** con mensaje prellenado.

### 3.3 Navegación
Celular: barra inferior (Inicio, Buscar, Tienda). PC: pestañas en el header. La pestaña **Tienda** muestra nombre, logo y WhatsApp.

### 3.4 Panel del vendedor
- **Equipos:** lista con código interno, estado (Disponible / Reservado / Vendido), agregar, editar, eliminar. Los vendidos aparecen atenuados.
- **Mi tienda:** nombre, número de WhatsApp, logo, 4 colores (header, fondo, tarjetas, acento), tema por defecto, copiar link.
- **Cuenta:** usuario o correo y contraseña.

## 4. Datos por iPhone
| Campo | Ejemplo | Notas |
|---|---|---|
| Modelo | iPhone 15 Pro | ⚠️ lista predefinida de modelos |
| Capacidad | 256 GB | |
| Color | Rosa | |
| Precio | 1200 USD | |
| Condición | Nuevo / Seminuevo / Usado | solo en detalle |
| Batería (%) | 80 | 0 a 100 |
| Piezas cambiadas | Batería nueva | texto |
| Descripción | texto libre | opcional |
| Fotos | sin máximo | la primera es la portada |
| Estado | Disponible / Reservado / Vendido | |
| Código interno | MS-015 | privado, opcional |
| IMEI | 15 dígitos | privado, opcional |

## 5. Diseño visual (fuente: Figma del dueño)
**Tarjeta:** 174 × 215 px de referencia, esquinas 10 px, sin borde, dos sombras. **Botón del precio:** píldora con borde y sombra propia.

| Uso | Claro | Oscuro |
|---|---|---|
| Header (por defecto) | `#1A1A1A` | `#1A1A1A` |
| Fondo de página | `#F9F9F9` | `#0B0B0C` |
| Tarjetas / píldora | `#FFFFFF` | `#1C1C1E` |
| Texto principal | `#111111` | `#F5F5F7` |
| Texto secundario | `#8E8E93` | `#9A9AA1` |
| Bordes | `#E5E5EA` | `#2C2C2E` |
| Acento / botón activo | `#111111` | `#F5F5F7` |
| Iconos inactivos | `#9CA3AF` ⚠️ | `#9CA3AF` ⚠️ |
| WhatsApp | `#1A7F4B` ⚠️ | `#1A7F4B` ⚠️ |

El texto del header y de los botones se vuelve blanco o negro solo, según el color elegido, para que siempre se lea. Modo oscuro diseñado por Claude (aprobado en el prototipo).

**Sombras:** tarjeta 1: 0/2/6, negro 4 %. Tarjeta 2: 0/12/30, negro 6 %. Botón del precio: 0/2/8, negro 8 %. Modales: ⚠️ pendiente.
⚠️ Contraste: `#8E8E93` sobre blanco es bajo en textos pequeños.

## 6. Imágenes (Cloudinary)
- Subida **firmada desde el navegador a Cloudinary** (el backend solo firma y guarda el `public_id`). Así las fotos no pasan por Vercel ni por el servidor.
- Entrega optimizada (formato y calidad automáticos) y en varios tamaños (tarjeta, detalle).
- ⚠️ Probar con una foto real de iPhone (HEIC) antes de dar por cerrado.
- Plan gratis: 25 créditos al mes (1 crédito = 1 GB de almacenamiento, 1 GB de transferencia o 1.000 transformaciones). Idea ⚠️: mostrar en el panel cuánto se usa.

## 7. Tecnologías (elegidas por estabilidad y soporte largo)
| Capa | Tecnología | Soporte |
|---|---|---|
| Backend | **.NET 10** (LTS), ASP.NET Core minimal APIs, C# 14 | hasta nov 2028 |
| ORM | EF Core 10 + proveedor Npgsql | alineado con .NET 10 |
| Base de datos | **PostgreSQL 17** ⚠️ (o la versión que ofrezca el hosting) | |
| Frontend | **Next.js 16** (LTS activo) + React 19 + TypeScript + Tailwind CSS 4 | |
| Node.js | 24 LTS ⚠️ verificar al instalar (Next 16 pide 20.9 o más) | |
| Imágenes | Cloudinary | |
| Pruebas | xUnit + Testcontainers (backend), Vitest y Playwright (frontend) | |

## 8. Arquitectura y despliegue
```
Navegador ──► Vercel (Next.js, carpeta frontend/)
                 │  rewrites /backend/* (mismo origen, cookies propias)
                 ▼
             Servidor API .NET 10 (carpeta backend/, Docker) ──► PostgreSQL
Navegador ──► Cloudinary (subida firmada y entrega de fotos)
```
- **Un solo repositorio (monorepo)** con `backend/` y `frontend/`. Vercel usa `frontend` como Root Directory; el servidor usa `backend` con su Dockerfile.
- ⚠️ **Hosting del backend y la base de datos: pendiente.** Propuesta: Railway (plan gratis con poco crédito y se duerme sin tráfico; Hobby $5 al mes). El Dockerfile hace que sea portable.
- Vercel gratis: sujeto a riesgo de uso comercial asumido por el dueño.

## 9. Requisitos funcionales
**Cliente:** ver catálogo, abrir detalle con link propio, filtrar, buscar, contactar por WhatsApp, cambiar claro/oscuro, ver la pestaña Tienda.
**Vendedor:** iniciar sesión, agregar/editar/eliminar iPhones, cambiar estado, gestionar fotos, guardar código interno e IMEI privados, personalizar la tienda, copiar el link, ver vendidos atenuados, cambiar usuario y contraseña.

## 10. Requisitos no funcionales
Responsive (celular primero, también tablet y PC), imágenes optimizadas, subir un equipo en pocos minutos, contraseña cifrada y panel protegido, código e IMEI nunca en la API pública, validación de datos y archivos, compatibilidad con Chrome/Safari/Firefox, accesibilidad básica (contraste, zonas táctiles de 44 px) y vista previa con foto al compartir en WhatsApp.

## 11. Fuera del alcance (versión 1)
Registro de otros vendedores, carrito y pagos, múltiples administradores, otras marcas.

## 12. Pendientes ⚠️
1. Hosting del backend y PostgreSQL.
2. Lista de modelos predefinida (¿cuáles?).
3. Texto de la pestaña Tienda (¿lleva descripción?).
4. Cómo se crea la cuenta del vendedor (propuesta: variables de entorno al primer arranque).
5. Radio de la píldora del precio (se ve totalmente redondeada) y sombras de modales.
