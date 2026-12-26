import { ErrorApi, type DetalleProblemaApi } from "./errores";

const METODOS_MUTABLES = new Set(["POST", "PUT", "PATCH", "DELETE"]);

export interface OpcionesPeticion {
  metodo?: "GET" | "POST" | "PUT" | "PATCH" | "DELETE";
  cuerpo?: unknown;
  cabeceras?: HeadersInit;
  signal?: AbortSignal;
  revalidate?: number | false;
}

function obtenerUrlApiServidor(): string {
  return (process.env.API_URL ?? "http://localhost:5080").replace(/\/+$/, "");
}

async function leerError(respuesta: Response): Promise<ErrorApi> {
  let problema: DetalleProblemaApi | undefined;
  try {
    const texto = await respuesta.text();
    if (texto) {
      problema = JSON.parse(texto) as DetalleProblemaApi;
    }
  } catch {
    problema = undefined;
  }
  return new ErrorApi(respuesta.status, problema);
}

async function ejecutarPeticion<T>(
  url: string,
  opciones: OpcionesPeticion,
  esCliente: boolean,
): Promise<T> {
  const metodo = opciones.metodo ?? "GET";
  const headers = new Headers(opciones.cabeceras);
  const tieneCuerpo = opciones.cuerpo !== undefined;

  if (tieneCuerpo && !headers.has("Content-Type")) {
    headers.set("Content-Type", "application/json");
  }

  if (esCliente && METODOS_MUTABLES.has(metodo)) {
    headers.set("X-Solicitud", "panel");
  }

  const init: RequestInit & { next?: { revalidate: number | false } } = {
    method: metodo,
    headers,
    signal: opciones.signal,
    body: tieneCuerpo ? JSON.stringify(opciones.cuerpo) : undefined,
  };

  if (esCliente) {
    init.credentials = "same-origin";
  } else if (opciones.revalidate !== undefined) {
    init.next = { revalidate: opciones.revalidate };
  }

  const respuesta = await fetch(url, init);
  if (!respuesta.ok) {
    throw await leerError(respuesta);
  }

  if (respuesta.status === 204) {
    return undefined as T;
  }

  const texto = await respuesta.text();
  if (!texto) {
    return undefined as T;
  }

  return JSON.parse(texto) as T;
}

/**
 * Llamadas desde el navegador siempre por mismo origen (/backend/*).
 */
export function peticionCliente<T>(ruta: string, opciones: OpcionesPeticion = {}): Promise<T> {
  const rutaNormalizada = ruta.startsWith("/") ? ruta : `/${ruta}`;
  return ejecutarPeticion<T>(`/backend${rutaNormalizada}`, opciones, true);
}

/**
 * Llamadas desde Server Components hacia API_URL con revalidación corta (60 s por defecto).
 */
export function peticionServidor<T>(ruta: string, opciones: OpcionesPeticion = {}): Promise<T> {
  const rutaNormalizada = ruta.startsWith("/") ? ruta : `/${ruta}`;
  const revalidate = opciones.revalidate ?? 60;
  return ejecutarPeticion<T>(
    `${obtenerUrlApiServidor()}${rutaNormalizada}`,
    { ...opciones, revalidate },
    false,
  );
}
