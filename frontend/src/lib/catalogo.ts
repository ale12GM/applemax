import type { components } from "@/contratos/api";
import { convertirUsdABs, formatearEntero, normalizarNumero } from "./formato";

export type CondicionEquipo = components["schemas"]["Condicion"];
export type TarjetaEquipoDto = components["schemas"]["TarjetaEquipoDto"];
export type ModeloPublicoDto = components["schemas"]["ModeloPublicoDto"];
export type TiendaPublicaDto = components["schemas"]["TiendaPublicaDto"];

export const CAPACIDADES_OPCIONES = [64, 128, 256, 512, 1024] as const;

export const CONDICIONES_OPCIONES: ReadonlyArray<{
  valor: CondicionEquipo;
  etiqueta: string;
}> = [
  { valor: "nuevo", etiqueta: "Nuevo" },
  { valor: "seminuevo", etiqueta: "Seminuevo" },
  { valor: "usado", etiqueta: "Usado" },
];

export const BATERIAS_MINIMAS: ReadonlyArray<{ valor: string; etiqueta: string }> = [
  { valor: "", etiqueta: "Cualquiera" },
  { valor: "80", etiqueta: "80 %+" },
  { valor: "85", etiqueta: "85 %+" },
  { valor: "90", etiqueta: "90 %+" },
  { valor: "95", etiqueta: "95 %+" },
  { valor: "100", etiqueta: "100 %" },
];

export interface RangoPrecioOpcion {
  id: string;
  min: number | null;
  max: number | null;
}

export const RANGOS_PRECIO: ReadonlyArray<RangoPrecioOpcion> = [
  { id: "", min: null, max: null },
  { id: "0-400", min: null, max: 400 },
  { id: "400-600", min: 400, max: 600 },
  { id: "600-800", min: 600, max: 800 },
  { id: "800-1000", min: 800, max: 1000 },
  { id: "1000-1200", min: 1000, max: 1200 },
  { id: "1200-1500", min: 1200, max: 1500 },
  { id: "1500-", min: 1500, max: null },
];

export const CHIP_TODOS = "Todos";

export interface FiltrosCatalogo {
  q: string;
  modelo: string;
  capacidad: string;
  condicion: string;
  precioMin: string;
  precioMax: string;
  bateriaMin: string;
}

export const FILTROS_VACIOS: FiltrosCatalogo = {
  q: "",
  modelo: "",
  capacidad: "",
  condicion: "",
  precioMin: "",
  precioMax: "",
  bateriaMin: "",
};

/**
 * Normaliza un texto a minúsculas sin tildes ni espacios extras.
 */
export function normalizarTextoBusqueda(texto: string): string {
  return texto
    .toLowerCase()
    .normalize("NFD")
    .replace(/[\u0300-\u036f]/g, "")
    .replace(/\s+/g, " ")
    .trim();
}

export function obtenerTerminosBusqueda(texto: string): string[] {
  const normalizado = normalizarTextoBusqueda(texto);
  return normalizado ? normalizado.split(" ") : [];
}

/**
 * Agrupa un modelo bajo su generación para los chips de Inicio (P-11).
 * Ej.: "iPhone 17 Pro Max" -> "iPhone 17", "iPhone 16e" -> "iPhone 16",
 * "iPhone Air" -> "iPhone Air", "iPhone SE (3.ª generación)" -> "iPhone SE".
 */
export function obtenerGeneracionModelo(nombreModelo: string): string {
  const limpio = nombreModelo.trim();
  const coincidencia = /^iPhone\s+(SE|Air|\d+)/i.exec(limpio);
  if (!coincidencia || !coincidencia[1]) {
    return limpio || "iPhone";
  }
  const sufijo = coincidencia[1];
  if (sufijo.toLowerCase() === "se") return "iPhone SE";
  if (sufijo.toLowerCase() === "air") return "iPhone Air";
  return `iPhone ${sufijo}`;
}

/**
 * Devuelve ["Todos", ...generaciones] solo con generaciones que tienen equipos
 * visibles, respetando el orden definido en `modelos`.
 */
export function construirChipsGeneracion(
  equipos: ReadonlyArray<TarjetaEquipoDto>,
  modelos: ReadonlyArray<ModeloPublicoDto>,
): string[] {
  if (equipos.length === 0) {
    return [CHIP_TODOS];
  }

  const generacionesConEquipos = new Set(equipos.map((e) => obtenerGeneracionModelo(e.modelo)));
  const ordenados: string[] = [];
  const agregados = new Set<string>();

  const agregarSiAplica = (nombreModelo: string) => {
    const gen = obtenerGeneracionModelo(nombreModelo);
    if (generacionesConEquipos.has(gen) && !agregados.has(gen)) {
      agregados.add(gen);
      ordenados.push(gen);
    }
  };

  const modelosOrdenados = [...modelos].sort(
    (a, b) => normalizarNumero(a.orden) - normalizarNumero(b.orden),
  );
  for (const modelo of modelosOrdenados) {
    agregarSiAplica(modelo.nombre);
  }
  for (const equipo of equipos) {
    agregarSiAplica(equipo.modelo);
  }

  return [CHIP_TODOS, ...ordenados];
}

export function formatearEtiquetaRangoPrecio(
  minUsd: number | null,
  maxUsd: number | null,
  opciones: Pick<TiendaPublicaDto, "mostrarEnBs" | "tipoCambioBs">,
): string {
  if (minUsd === null && maxUsd === null) {
    return "Todos los precios";
  }

  const tc = opciones.tipoCambioBs === null ? 0 : normalizarNumero(opciones.tipoCambioBs);
  const enBs = opciones.mostrarEnBs && tc > 0;
  const convertir = (valor: number) => (enBs ? convertirUsdABs(valor, tc) : valor);

  if (minUsd === null && maxUsd !== null) {
    const maxTxt = formatearEntero(convertir(maxUsd));
    return enBs ? `Hasta Bs. ${maxTxt}` : `Hasta ${maxTxt} USD`;
  }

  if (minUsd !== null && maxUsd === null) {
    const minTxt = formatearEntero(convertir(minUsd));
    return enBs ? `Más de Bs. ${minTxt}` : `Más de ${minTxt} USD`;
  }

  const minTxt = formatearEntero(convertir(minUsd ?? 0));
  const maxTxt = formatearEntero(convertir(maxUsd ?? 0));
  return enBs ? `Bs. ${minTxt} – ${maxTxt}` : `${minTxt} – ${maxTxt} USD`;
}

export function obtenerIdRangoDesdeLimites(precioMin: string, precioMax: string): string {
  const minNum = precioMin.trim() === "" ? null : Number(precioMin);
  const maxNum = precioMax.trim() === "" ? null : Number(precioMax);

  if (minNum === null && maxNum === null) return "";
  if (
    (minNum !== null && !Number.isFinite(minNum)) ||
    (maxNum !== null && !Number.isFinite(maxNum))
  ) {
    return "";
  }

  const exacto = RANGOS_PRECIO.find((r) => r.min === minNum && r.max === maxNum);
  return exacto ? exacto.id : "__personalizado__";
}

export function obtenerLimitesDesdeIdRango(
  idRango: string,
): Pick<FiltrosCatalogo, "precioMin" | "precioMax"> {
  const rango = RANGOS_PRECIO.find((r) => r.id === idRango);
  if (!rango) {
    return { precioMin: "", precioMax: "" };
  }
  return {
    precioMin: rango.min === null ? "" : String(rango.min),
    precioMax: rango.max === null ? "" : String(rango.max),
  };
}

export function filtrarEquiposCatalogo(
  equipos: ReadonlyArray<TarjetaEquipoDto>,
  filtros: FiltrosCatalogo,
): TarjetaEquipoDto[] {
  const terminos = obtenerTerminosBusqueda(filtros.q);
  const modeloId = filtros.modelo.trim() ? Number(filtros.modelo) : null;
  const capacidadGb = filtros.capacidad.trim() ? Number(filtros.capacidad) : null;
  const condicion = filtros.condicion.trim().toLowerCase();
  const precioMin = filtros.precioMin.trim() ? Number(filtros.precioMin) : null;
  const precioMax = filtros.precioMax.trim() ? Number(filtros.precioMax) : null;
  const bateriaMin = filtros.bateriaMin.trim() ? Number(filtros.bateriaMin) : null;

  return equipos.filter((equipo) => {
    if (terminos.length > 0) {
      const buscable = normalizarTextoBusqueda(`${equipo.modelo} ${equipo.color}`);
      if (!terminos.every((termino) => buscable.includes(termino))) {
        return false;
      }
    }

    if (
      modeloId !== null &&
      Number.isFinite(modeloId) &&
      normalizarNumero(equipo.modeloId) !== modeloId
    ) {
      return false;
    }

    if (
      capacidadGb !== null &&
      Number.isFinite(capacidadGb) &&
      normalizarNumero(equipo.capacidadGb) !== capacidadGb
    ) {
      return false;
    }

    if (condicion && equipo.condicion !== condicion) {
      return false;
    }

    const precio = normalizarNumero(equipo.precioUsd);
    if (precioMin !== null && Number.isFinite(precioMin) && precio < precioMin) {
      return false;
    }
    if (precioMax !== null && Number.isFinite(precioMax) && precio > precioMax) {
      return false;
    }

    if (
      bateriaMin !== null &&
      Number.isFinite(bateriaMin) &&
      normalizarNumero(equipo.bateria) < bateriaMin
    ) {
      return false;
    }

    return true;
  });
}

function leerPrimerParametro(valor: string | string[] | undefined): string {
  if (typeof valor === "string") return valor.trim();
  if (Array.isArray(valor) && typeof valor[0] === "string") return valor[0].trim();
  return "";
}

function limpiarNumeroPositivo(valor: string): string {
  if (!valor) return "";
  const numero = Number(valor);
  return Number.isFinite(numero) && numero >= 0 ? valor : "";
}

export function leerFiltrosDesdeSearchParams(
  params: Record<string, string | string[] | undefined>,
): FiltrosCatalogo {
  const condicionCruda = leerPrimerParametro(params.condicion).toLowerCase();
  const condicionValida = CONDICIONES_OPCIONES.some((c) => c.valor === condicionCruda)
    ? condicionCruda
    : "";

  const bateriaCruda = limpiarNumeroPositivo(leerPrimerParametro(params.bateriaMin));
  const bateriaNum = bateriaCruda ? Number(bateriaCruda) : null;
  const bateriaValida =
    bateriaNum !== null && bateriaNum <= 100 ? String(Math.round(bateriaNum)) : "";

  return {
    q: leerPrimerParametro(params.q),
    modelo: limpiarNumeroPositivo(leerPrimerParametro(params.modelo)),
    capacidad: limpiarNumeroPositivo(leerPrimerParametro(params.capacidad)),
    condicion: condicionValida,
    precioMin: limpiarNumeroPositivo(leerPrimerParametro(params.precioMin)),
    precioMax: limpiarNumeroPositivo(leerPrimerParametro(params.precioMax)),
    bateriaMin: bateriaValida,
  };
}

export function construirQueryFiltros(filtros: FiltrosCatalogo): string {
  const params = new URLSearchParams();
  if (filtros.q.trim()) params.set("q", filtros.q.trim());
  if (filtros.modelo.trim()) params.set("modelo", filtros.modelo.trim());
  if (filtros.capacidad.trim()) params.set("capacidad", filtros.capacidad.trim());
  if (filtros.condicion.trim()) params.set("condicion", filtros.condicion.trim());
  if (filtros.precioMin.trim()) params.set("precioMin", filtros.precioMin.trim());
  if (filtros.precioMax.trim()) params.set("precioMax", filtros.precioMax.trim());
  if (filtros.bateriaMin.trim()) params.set("bateriaMin", filtros.bateriaMin.trim());
  return params.toString();
}

export function contarFiltrosPanelActivos(filtros: FiltrosCatalogo): number {
  let total = 0;
  if (filtros.modelo.trim()) total += 1;
  if (filtros.capacidad.trim()) total += 1;
  if (filtros.condicion.trim()) total += 1;
  if (filtros.precioMin.trim() || filtros.precioMax.trim()) total += 1;
  if (filtros.bateriaMin.trim()) total += 1;
  return total;
}

export function tieneFiltrosActivos(filtros: FiltrosCatalogo): boolean {
  return Boolean(filtros.q.trim()) || contarFiltrosPanelActivos(filtros) > 0;
}
