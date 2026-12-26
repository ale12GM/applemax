import type { components } from "@/contratos/api";
import { formatearCapacidad, formatearPrecio } from "./formato";

export type ConfiguracionWhatsappTienda = Pick<
  components["schemas"]["TiendaPublicaDto"],
  "nombre" | "whatsapp" | "mostrarWhatsapp" | "mostrarEnBs" | "tipoCambioBs"
>;

export function limpiarTelefonoWhatsapp(telefono: string): string {
  return telefono.replace(/\D/g, "");
}

export function armarMensajeEquipo({
  modelo,
  capacidadGb,
  precioUsd,
  urlEquipo,
  tienda,
}: {
  modelo: string;
  capacidadGb: number | string;
  precioUsd: number | string;
  urlEquipo: string;
  tienda: ConfiguracionWhatsappTienda;
}): string {
  const capacidad = formatearCapacidad(capacidadGb);
  const precio = formatearPrecio(precioUsd, {
    mostrarEnBs: tienda.mostrarEnBs,
    tipoCambioBs: tienda.tipoCambioBs,
  });
  return `Hola, me interesa el ${modelo} ${capacidad} (${precio}). ${urlEquipo}`;
}

export function armarMensajeTienda(nombreTienda: string): string {
  return `Hola, vi el catálogo de ${nombreTienda} y quiero hacer una consulta.`;
}

function construirUrlWhatsapp(telefono: string, mensaje: string): string | null {
  const numeroLimpio = limpiarTelefonoWhatsapp(telefono);
  if (!numeroLimpio) return null;
  return `https://wa.me/${numeroLimpio}?text=${encodeURIComponent(mensaje)}`;
}

export function armarLinkWhatsappEquipo({
  modelo,
  capacidadGb,
  precioUsd,
  urlEquipo,
  tienda,
}: {
  modelo: string;
  capacidadGb: number | string;
  precioUsd: number | string;
  urlEquipo: string;
  tienda: ConfiguracionWhatsappTienda;
}): string | null {
  if (!tienda.mostrarWhatsapp) return null;
  const mensaje = armarMensajeEquipo({ modelo, capacidadGb, precioUsd, urlEquipo, tienda });
  return construirUrlWhatsapp(tienda.whatsapp, mensaje);
}

export function armarLinkWhatsappTienda(tienda: ConfiguracionWhatsappTienda): string | null {
  if (!tienda.mostrarWhatsapp) return null;
  return construirUrlWhatsapp(tienda.whatsapp, armarMensajeTienda(tienda.nombre));
}
