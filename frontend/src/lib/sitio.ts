export function obtenerUrlSitio(): string {
  const configurada = (process.env.NEXT_PUBLIC_SITIO_URL ?? "http://localhost:3000").trim();
  return configurada.replace(/\/+$/, "") || "http://localhost:3000";
}

export function construirUrlEquipoPublico(slug: string): string {
  return `${obtenerUrlSitio()}/equipo/${encodeURIComponent(slug)}`;
}
