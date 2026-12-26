export type VarianteImagenCloudinary =
  "miniatura" | "tarjeta" | "tarjetaHd" | "detalle" | "og" | "logo";

const TRANSFORMACIONES: Record<VarianteImagenCloudinary, string> = {
  miniatura: "c_fill,w_160,h_160",
  tarjeta: "c_limit,w_400",
  tarjetaHd: "c_limit,w_800",
  detalle: "c_limit,w_1200",
  og: "c_pad,w_1200,h_630,b_white",
  logo: "c_limit,w_144",
};

function obtenerCloudName(cloudNameExplicito?: string): string {
  const nombre = (cloudNameExplicito ?? process.env.NEXT_PUBLIC_CLOUDINARY_CLOUD_NAME ?? "").trim();
  return nombre;
}

function codificarPublicId(publicId: string): string {
  return publicId
    .replace(/^\/+/, "")
    .split("/")
    .map((segmento) => encodeURIComponent(segmento))
    .join("/");
}

function transformacionPorAncho(width: number): string {
  if (width <= 144) return TRANSFORMACIONES.logo;
  if (width <= 160) return TRANSFORMACIONES.miniatura;
  if (width <= 400) return TRANSFORMACIONES.tarjeta;
  if (width <= 800) return TRANSFORMACIONES.tarjetaHd;
  return TRANSFORMACIONES.detalle;
}

/**
 * Construye una URL optimizada de Cloudinary siempre con `f_auto,q_auto`
 * y un conjunto fijo de tamaños para cuidar los créditos mensuales.
 */
export function urlCloudinary(
  publicId: string,
  variante: VarianteImagenCloudinary = "tarjeta",
  cloudNameExplicito?: string,
): string {
  const limpio = publicId.trim();
  if (!limpio) return "";
  if (limpio.startsWith("http://") || limpio.startsWith("https://")) {
    return limpio;
  }

  const cloudName = obtenerCloudName(cloudNameExplicito);
  if (!cloudName) {
    return "";
  }

  const transformacion = TRANSFORMACIONES[variante];
  return `https://res.cloudinary.com/${encodeURIComponent(cloudName)}/image/upload/f_auto,q_auto,${transformacion}/${codificarPublicId(limpio)}`;
}

/**
 * Loader personalizado para `next/image` (evita la optimización de Vercel).
 */
export function loaderCloudinary({ src, width }: { src: string; width: number }): string {
  const limpio = src.trim();
  if (!limpio) return "";
  if (limpio.startsWith("http://") || limpio.startsWith("https://") || limpio.startsWith("/")) {
    return limpio;
  }

  const cloudName = obtenerCloudName();
  if (!cloudName) {
    return limpio;
  }

  const transformacion = transformacionPorAncho(width);
  return `https://res.cloudinary.com/${encodeURIComponent(cloudName)}/image/upload/f_auto,q_auto,${transformacion}/${codificarPublicId(limpio)}`;
}
