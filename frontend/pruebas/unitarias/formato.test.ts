import { describe, expect, it } from "vitest";
import {
  convertirUsdABs,
  formatearCapacidad,
  formatearCondicion,
  formatearEstado,
  formatearPrecio,
  obtenerIniciales,
} from "@/lib/formato";

describe("formato", () => {
  it("formatea capacidades en GB y TB", () => {
    expect(formatearCapacidad(64)).toBe("64 GB");
    expect(formatearCapacidad(256)).toBe("256 GB");
    expect(formatearCapacidad(1024)).toBe("1 TB");
    expect(formatearCapacidad("2048")).toBe("2 TB");
  });

  it("convierte precios USD a Bolivianos redondeando al entero", () => {
    expect(convertirUsdABs(100, 6.96)).toBe(696);
    expect(convertirUsdABs("799", "10.5")).toBe(8390);
  });

  it("formatea precios según configuración de moneda", () => {
    expect(formatearPrecio(850, { mostrarEnBs: false, tipoCambioBs: 10 })).toBe("850 USD");
    expect(formatearPrecio(850, { mostrarEnBs: true, tipoCambioBs: null })).toBe("850 USD");
    expect(formatearPrecio(850, { mostrarEnBs: true, tipoCambioBs: 10 })).toMatch(
      /^Bs\.\s*8[.,\s]?500$/,
    );
  });

  it("traduce condición y estado al español legible", () => {
    expect(formatearCondicion("seminuevo")).toBe("Seminuevo");
    expect(formatearEstado("reservado")).toBe("Reservado");
    expect(formatearEstado("vendido")).toBe("Vendido");
  });

  it("obtiene iniciales limpias para el logo de respaldo", () => {
    expect(obtenerIniciales("Manzana Shop")).toBe("MS");
    expect(obtenerIniciales("Apple")).toBe("AP");
    expect(obtenerIniciales("   ")).toBe("MS");
  });
});
