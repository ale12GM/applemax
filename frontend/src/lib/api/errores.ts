export interface DetalleProblemaApi {
  type?: string | null;
  title?: string | null;
  status?: number | null;
  detail?: string | null;
  errors?: Record<string, string[]>;
}

export class ErrorApi extends Error {
  readonly status: number;
  readonly type: string | null;
  readonly title: string | null;
  readonly detail: string | null;
  readonly erroresPorCampo: Record<string, string[]>;

  constructor(status: number, problema?: DetalleProblemaApi) {
    const mensaje = problema?.detail?.trim() || mensajePorEstado(status);
    super(mensaje);
    this.name = "ErrorApi";
    this.status = status;
    this.type = problema?.type ?? null;
    this.title = problema?.title ?? null;
    this.detail = problema?.detail ?? null;
    this.erroresPorCampo = problema?.errors ?? {};
  }
}

export const MENSAJE_SIN_CONEXION = "No se pudo conectar. Intenta de nuevo.";
export const MENSAJE_ERROR_INESPERADO = "Ocurrió un error inesperado. Intenta de nuevo.";

const REGEX_CODIGO_HTTP = /\b(400|401|403|404|409|429|500|502|503)\b/;
const REGEX_PREFIJO_TECNICO = /^(red|servidor|http|error\s+http)\s*:/i;

function limpiarMensajeUsuario(texto: string): string {
  const limpio = texto.trim();
  if (!limpio) return "";
  if (REGEX_PREFIJO_TECNICO.test(limpio) || REGEX_CODIGO_HTTP.test(limpio)) {
    return "";
  }
  return limpio;
}

export function mensajePorEstado(status: number): string {
  switch (status) {
    case 401:
      return "Inicia sesión para continuar.";
    case 403:
      return "Debes cambiar tu usuario y contraseña antes de continuar.";
    case 404:
      return "No se encontró la información solicitada.";
    case 409:
      return "No se pudo completar la acción porque hay un conflicto con los datos actuales.";
    case 429:
      return "Hiciste demasiados intentos. Espera un minuto e intenta de nuevo.";
    default:
      return MENSAJE_ERROR_INESPERADO;
  }
}

/**
 * Devuelve un mensaje en español apto para la interfaz, sin exponer jamás
 * códigos HTTP ni etiquetas técnicas como "Red:" o "Servidor:".
 */
export function obtenerMensajeErrorAmigable(error: unknown): string {
  if (error instanceof ErrorApi) {
    const detalleLimpio = error.detail ? limpiarMensajeUsuario(error.detail) : "";
    if (detalleLimpio) return detalleLimpio;
    return mensajePorEstado(error.status);
  }

  if (error instanceof TypeError) {
    return MENSAJE_SIN_CONEXION;
  }

  if (error instanceof Error) {
    const limpio = limpiarMensajeUsuario(error.message);
    if (limpio) return limpio;
  }

  return MENSAJE_ERROR_INESPERADO;
}
