export type IconoNavegacion = "inicio" | "buscar" | "tienda";

export interface ElementoNavegacion {
  href: string;
  etiqueta: string;
  icono?: IconoNavegacion;
}

export const NAVEGACION_PUBLICA: ElementoNavegacion[] = [
  { href: "/", etiqueta: "Inicio", icono: "inicio" },
  { href: "/buscar", etiqueta: "Buscar", icono: "buscar" },
  { href: "/tienda", etiqueta: "Tienda", icono: "tienda" },
];

export function esRutaActiva(pathname: string, href: string): boolean {
  if (href === "/") {
    return pathname === "/" || pathname.startsWith("/equipo/");
  }
  return pathname === href || pathname.startsWith(`${href}/`);
}
