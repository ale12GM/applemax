const ETIQUETAS_CONDICION: Record<string, string> = {
  nuevo: "Nuevo",
  seminuevo: "Seminuevo",
  usado: "Usado",
};

const ETIQUETAS_ESTADO: Record<string, string> = {
  disponible: "Disponible",
  reservado: "Reservado",
  vendido: "Vendido",
};

export function normalizarNumero(valor: number | string): number {
  const n = typeof valor === "number" ? valor : Number(valor);
  return Number.isFinite(n) ? n : 0;
}

export function formatearCapacidad(capacidadGb: number | string): string {
  const gb = Math.round(normalizarNumero(capacidadGb));
  if (gb >= 1024 && gb % 1024 === 0) {
    return `${gb / 1024} TB`;
  }
  return `${gb} GB`;
}

export function convertirUsdABs(precioUsd: number | string, tipoCambioBs: number | string): number {
  return Math.round(normalizarNumero(precioUsd) * normalizarNumero(tipoCambioBs));
}

export function formatearEntero(valor: number | string): string {
  const redondeado = Math.round(normalizarNumero(valor));
  return new Intl.NumberFormat("es-BO", { maximumFractionDigits: 0 }).format(redondeado);
}

export function formatearPrecio(
  precioUsd: number | string,
  opciones: {
    mostrarEnBs: boolean;
    tipoCambioBs: number | string | null;
  },
): string {
  const tc = opciones.tipoCambioBs === null ? 0 : normalizarNumero(opciones.tipoCambioBs);
  if (opciones.mostrarEnBs && tc > 0) {
    return `Bs. ${formatearEntero(convertirUsdABs(precioUsd, tc))}`;
  }
  return `${formatearEntero(precioUsd)} USD`;
}

export function formatearCondicion(condicion: string): string {
  return ETIQUETAS_CONDICION[condicion] ?? condicion;
}

export function formatearEstado(estado: string): string {
  return ETIQUETAS_ESTADO[estado] ?? estado;
}

export function obtenerIniciales(nombre: string): string {
  const partes = nombre.trim().split(/\s+/).filter(Boolean);
  if (partes.length === 0) return "MS";
  const primera = partes[0] ?? "";
  if (partes.length === 1) {
    return primera.slice(0, 2).toUpperCase();
  }
  const segunda = partes[1] ?? "";
  return `${primera.charAt(0)}${segunda.charAt(0)}`.toUpperCase();
}
