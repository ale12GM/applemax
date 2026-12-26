import type { components } from "@/contratos/api";
import type { ModoTema } from "./colores";

export type TemaPredeterminado = components["schemas"]["Tema"];

export const CLAVE_TEMA_CLIENTE = "manzana-shop-tema-cliente";

function normalizarTemaPredeterminado(valor: string): TemaPredeterminado {
  if (valor === "claro" || valor === "oscuro") return valor;
  return "sistema";
}

/**
 * Script inline que corre antes del primer pintado para fijar `data-tema`
 * sin parpadeo: elección del cliente -> tema de la tienda -> prefers-color-scheme.
 */
export function generarScriptTema(temaPredeterminado: TemaPredeterminado): string {
  const seguro = normalizarTemaPredeterminado(temaPredeterminado);
  return `(function(){try{var t=localStorage.getItem(${JSON.stringify(CLAVE_TEMA_CLIENTE)});if(t!=="claro"&&t!=="oscuro"){var p=${JSON.stringify(seguro)};t=p==="claro"||p==="oscuro"?p:(window.matchMedia&&window.matchMedia("(prefers-color-scheme: dark)").matches?"oscuro":"claro");}document.documentElement.setAttribute("data-tema",t);}catch(e){document.documentElement.setAttribute("data-tema",${JSON.stringify(seguro === "oscuro" ? "oscuro" : "claro")});}})();`;
}

export function leerTemaEnDocumento(): ModoTema {
  if (typeof document === "undefined") return "claro";
  return document.documentElement.getAttribute("data-tema") === "oscuro" ? "oscuro" : "claro";
}

export function guardarTemaCliente(tema: ModoTema): void {
  try {
    window.localStorage.setItem(CLAVE_TEMA_CLIENTE, tema);
  } catch {
    // Ignorar errores de almacenamiento (modo privado restringido)
  }
  if (typeof document !== "undefined") {
    document.documentElement.setAttribute("data-tema", tema);
  }
}
