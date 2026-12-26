import type { components } from "@/contratos/api";

export type ModoTema = "claro" | "oscuro";
export type ColoresModo = components["schemas"]["ColoresModoDto"];
export type ColoresTienda = components["schemas"]["ColoresTiendaDto"];

export const COLORES_PREDETERMINADOS: ColoresTienda = {
  claro: {
    header: "#1A1A1A",
    fondo: "#F9F9F9",
    tarjeta: "#FFFFFF",
    acento: "#111111",
  },
  oscuro: {
    header: "#1A1A1A",
    fondo: "#0B0B0C",
    tarjeta: "#1C1C1E",
    acento: "#F5F5F7",
  },
};

const DERIVADOS_PREDETERMINADOS: Record<
  ModoTema,
  {
    texto: string;
    textoSecundario: string;
    textoPequeno: string;
    borde: string;
    bordeTarjeta: string;
    pildora: string;
  }
> = {
  claro: {
    texto: "#111111",
    textoSecundario: "#8E8E93",
    textoPequeno: "#6E6E73",
    borde: "#E5E5EA",
    bordeTarjeta: "transparent",
    pildora: "#FFFFFF",
  },
  oscuro: {
    texto: "#F5F5F7",
    textoSecundario: "#9A9AA1",
    textoPequeno: "#9A9AA1",
    borde: "#2C2C2E",
    bordeTarjeta: "#2C2C2E",
    pildora: "#2C2C2E",
  },
};

const REGEX_HEX = /^#([0-9a-fA-F]{3}|[0-9a-fA-F]{6})$/;

export function esHexValido(valor: string): boolean {
  return REGEX_HEX.test(valor.trim());
}

export function normalizarHex(valor: string, respaldo: string): string {
  const limpio = valor.trim();
  if (!esHexValido(limpio)) {
    return respaldo;
  }
  const sinHash = limpio.slice(1);
  if (sinHash.length === 3) {
    const r = sinHash[0] ?? "0";
    const g = sinHash[1] ?? "0";
    const b = sinHash[2] ?? "0";
    return `#${r}${r}${g}${g}${b}${b}`.toUpperCase();
  }
  return `#${sinHash}`.toUpperCase();
}

export function parsearHex(hex: string): [number, number, number] {
  const normalizado = normalizarHex(hex, "#111111").slice(1);
  const numero = Number.parseInt(normalizado, 16);
  return [(numero >> 16) & 255, (numero >> 8) & 255, numero & 255];
}

export function luminanciaRelativa(hex: string): number {
  const [r, g, b] = parsearHex(hex);
  const convertirCanal = (valor: number) => {
    const x = valor / 255;
    return x <= 0.03928 ? x / 12.92 : Math.pow((x + 0.055) / 1.055, 2.4);
  };
  return 0.2126 * convertirCanal(r) + 0.7152 * convertirCanal(g) + 0.0722 * convertirCanal(b);
}

/**
 * Calcula el color de texto legible sobre un fondo dado (regla WCAG del sistema visual).
 * luminancia > 0.4 -> #111111; luminancia <= 0.4 -> #FFFFFF.
 */
export function textoContrastado(hexFondo: string): "#111111" | "#FFFFFF" {
  return luminanciaRelativa(hexFondo) > 0.4 ? "#111111" : "#FFFFFF";
}

export function mezclarHex(hexA: string, hexB: string, pesoA: number): string {
  const [rA, gA, bA] = parsearHex(hexA);
  const [rB, gB, bB] = parsearHex(hexB);
  const p = Math.max(0, Math.min(1, pesoA));
  const mezclar = (a: number, b: number) => Math.round(a * p + b * (1 - p));
  const aHex = (v: number) => v.toString(16).padStart(2, "0").toUpperCase();
  return `#${aHex(mezclar(rA, rB))}${aHex(mezclar(gA, gB))}${aHex(mezclar(bA, bB))}`;
}

export type VariablesCssTema = Record<string, string>;

/**
 * Calcula las variables CSS de un modo a partir de los 4 colores elegidos.
 * Si fondo y tarjeta coinciden con los predeterminados, se conservan los tokens
 * aprobados en docs/02-diseno/sistema-visual.md. Si cambian, se derivan según P-12:
 * texto principal por luminancia (>0.4), secundario 56%/68% y borde/píldora 10–14%.
 */
export function calcularVariablesModo(modo: ModoTema, colores: ColoresModo): VariablesCssTema {
  const defecto = COLORES_PREDETERMINADOS[modo];
  const header = normalizarHex(colores.header, defecto.header);
  const fondo = normalizarHex(colores.fondo, defecto.fondo);
  const tarjeta = normalizarHex(colores.tarjeta, defecto.tarjeta);
  const acento = normalizarHex(colores.acento, defecto.acento);

  const esTarjetaPredeterminada = tarjeta.toLowerCase() === defecto.tarjeta.toLowerCase();
  const esFondoPredeterminado = fondo.toLowerCase() === defecto.fondo.toLowerCase();

  let derivados: {
    texto: string;
    textoSecundario: string;
    textoPequeno: string;
    borde: string;
    bordeTarjeta: string;
    pildora: string;
  };

  if (esTarjetaPredeterminada && esFondoPredeterminado) {
    derivados = DERIVADOS_PREDETERMINADOS[modo];
  } else {
    const texto = textoContrastado(tarjeta);
    derivados = {
      texto,
      textoSecundario: mezclarHex(texto, tarjeta, 0.56),
      textoPequeno: mezclarHex(texto, tarjeta, 0.68),
      borde: mezclarHex(texto, tarjeta, 0.14),
      bordeTarjeta: mezclarHex(texto, tarjeta, 0.11),
      pildora: mezclarHex(texto, tarjeta, 0.1),
    };
  }

  return {
    "--color-header": header,
    "--color-fondo": fondo,
    "--color-tarjeta": tarjeta,
    "--color-acento": acento,
    "--color-texto-header": textoContrastado(header),
    "--color-texto-acento": textoContrastado(acento),
    "--color-texto": derivados.texto,
    "--color-texto-secundario": derivados.textoSecundario,
    "--color-texto-pequeno": derivados.textoPequeno,
    "--color-borde": derivados.borde,
    "--color-borde-tarjeta": derivados.bordeTarjeta,
    "--color-pildora": derivados.pildora,
  };
}

function serializarBloque(selector: string, variables: VariablesCssTema): string {
  const declaraciones = Object.entries(variables)
    .map(([clave, valor]) => `${clave}:${valor};`)
    .join("");
  return `${selector}{${declaraciones}}`;
}

/**
 * Genera el CSS inyectado en el layout raíz con ambos modos para evitar parpadeo
 * y soportar vista previa en vivo en Mi tienda.
 */
export function generarEstilosTema(colores: ColoresTienda): string {
  const varsClaro = calcularVariablesModo("claro", colores.claro);
  const varsOscuro = calcularVariablesModo("oscuro", colores.oscuro);
  return (
    serializarBloque(':root,:root[data-tema="claro"]', varsClaro) +
    serializarBloque(':root[data-tema="oscuro"]', varsOscuro)
  );
}
