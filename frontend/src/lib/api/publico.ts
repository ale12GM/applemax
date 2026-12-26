import type { components } from "@/contratos/api";
import { COLORES_PREDETERMINADOS } from "@/lib/colores";
import { peticionServidor } from "./cliente";
import { ErrorApi, obtenerMensajeErrorAmigable } from "./errores";

export type TiendaPublicaDto = components["schemas"]["TiendaPublicaDto"];
export type ModeloPublicoDto = components["schemas"]["ModeloPublicoDto"];
export type TarjetaEquipoDto = components["schemas"]["TarjetaEquipoDto"];
export type EquipoPublicoDto = components["schemas"]["EquipoPublicoDto"];

export const TIENDA_RESPALDO: TiendaPublicaDto = {
  nombre: "Manzana Shop",
  descripcion: "iPhone nuevos y usados con el estado real de cada equipo.",
  whatsapp: "",
  logoPublicId: null,
  mostrarWhatsapp: false,
  mostrarEnBs: false,
  tipoCambioBs: null,
  temaPredeterminado: "sistema",
  colores: COLORES_PREDETERMINADOS,
};

export interface FiltrosEquiposPublicos {
  modelo?: number;
  capacidadGb?: number;
  condicion?: components["schemas"]["Condicion"];
  precioMin?: number;
  precioMax?: number;
  bateriaMin?: number;
  q?: string;
}

export async function obtenerTiendaPublica(): Promise<TiendaPublicaDto> {
  return peticionServidor<TiendaPublicaDto>("/api/publico/tienda", { revalidate: 60 });
}

/**
 * Obtiene la tienda para el layout raíz sin tumbar el render o la compilación
 * estática si el backend no está encendido en ese momento.
 */
export async function obtenerTiendaPublicaSegura(): Promise<TiendaPublicaDto> {
  try {
    return await obtenerTiendaPublica();
  } catch {
    return TIENDA_RESPALDO;
  }
}

export async function obtenerModelosPublicos(): Promise<ModeloPublicoDto[]> {
  return peticionServidor<ModeloPublicoDto[]>("/api/publico/modelos", { revalidate: 60 });
}

export async function obtenerEquiposPublicos(
  filtros: FiltrosEquiposPublicos = {},
): Promise<TarjetaEquipoDto[]> {
  const params = new URLSearchParams();
  if (filtros.modelo !== undefined) params.set("modelo", String(filtros.modelo));
  if (filtros.capacidadGb !== undefined) params.set("capacidadGb", String(filtros.capacidadGb));
  if (filtros.condicion) params.set("condicion", filtros.condicion);
  if (filtros.precioMin !== undefined) params.set("precioMin", String(filtros.precioMin));
  if (filtros.precioMax !== undefined) params.set("precioMax", String(filtros.precioMax));
  if (filtros.bateriaMin !== undefined) params.set("bateriaMin", String(filtros.bateriaMin));
  if (filtros.q?.trim()) params.set("q", filtros.q.trim());

  const query = params.toString();
  return peticionServidor<TarjetaEquipoDto[]>(
    query ? `/api/publico/equipos?${query}` : "/api/publico/equipos",
    { revalidate: 60 },
  );
}

export async function obtenerEquipoPublico(idOSlug: string): Promise<EquipoPublicoDto> {
  return peticionServidor<EquipoPublicoDto>(`/api/publico/equipos/${encodeURIComponent(idOSlug)}`, {
    revalidate: 60,
  });
}

export interface ResultadoCatalogoPublico {
  tienda: TiendaPublicaDto;
  modelos: ModeloPublicoDto[];
  equipos: TarjetaEquipoDto[];
  errorCarga: boolean;
  mensajeError: string | null;
}

/**
 * Carga tienda, modelos y equipos en paralelo distinguiendo entre un catálogo
 * realmente vacío y un error temporal de conexión con el backend.
 */
export async function obtenerCatalogoPublicoSeguro(): Promise<ResultadoCatalogoPublico> {
  const tienda = await obtenerTiendaPublicaSegura();
  try {
    const [modelos, equipos] = await Promise.all([
      obtenerModelosPublicos(),
      obtenerEquiposPublicos(),
    ]);
    return { tienda, modelos, equipos, errorCarga: false, mensajeError: null };
  } catch (error) {
    return {
      tienda,
      modelos: [],
      equipos: [],
      errorCarga: true,
      mensajeError: obtenerMensajeErrorAmigable(error),
    };
  }
}

export type ResultadoDetalleEquipo =
  | { tipo: "ok"; equipo: EquipoPublicoDto }
  | { tipo: "no_encontrado" }
  | { tipo: "error"; mensaje: string };

export async function obtenerEquipoPublicoODetalle(
  idOSlug: string,
): Promise<ResultadoDetalleEquipo> {
  try {
    const equipo = await obtenerEquipoPublico(idOSlug);
    return { tipo: "ok", equipo };
  } catch (error) {
    if (error instanceof ErrorApi && error.status === 404) {
      return { tipo: "no_encontrado" };
    }
    return { tipo: "error", mensaje: obtenerMensajeErrorAmigable(error) };
  }
}
