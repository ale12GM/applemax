import { describe, expect, it } from "vitest";
import {
  ErrorApi,
  MENSAJE_ERROR_INESPERADO,
  MENSAJE_SIN_CONEXION,
  obtenerMensajeErrorAmigable,
} from "@/lib/api/errores";

describe("errores API", () => {
  it("devuelve el detalle en español cuando es seguro mostrarlo", () => {
    const error = new ErrorApi(409, {
      detail: "No se puede eliminar este modelo porque tiene equipos asociados.",
    });
    expect(obtenerMensajeErrorAmigable(error)).toBe(
      "No se puede eliminar este modelo porque tiene equipos asociados.",
    );
  });

  it("nunca expone códigos HTTP ni prefijos técnicos", () => {
    const errorHttp = new ErrorApi(500, { detail: "Error HTTP 500 interno" });
    expect(obtenerMensajeErrorAmigable(errorHttp)).toBe(MENSAJE_ERROR_INESPERADO);
    expect(obtenerMensajeErrorAmigable(errorHttp)).not.toContain("500");

    expect(obtenerMensajeErrorAmigable(new Error("Red: failed"))).toBe(MENSAJE_ERROR_INESPERADO);
    expect(obtenerMensajeErrorAmigable(new TypeError("Failed to fetch"))).toBe(
      MENSAJE_SIN_CONEXION,
    );
  });

  it("traduce 429 a un mensaje amigable sin el código", () => {
    const error = new ErrorApi(429);
    const mensaje = obtenerMensajeErrorAmigable(error);
    expect(mensaje).toContain("demasiados intentos");
    expect(mensaje).not.toContain("429");
  });
});
