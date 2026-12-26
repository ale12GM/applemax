import { describe, expect, it } from "vitest";
import {
  COLORES_PREDETERMINADOS,
  calcularVariablesModo,
  esHexValido,
  generarEstilosTema,
  luminanciaRelativa,
  mezclarHex,
  normalizarHex,
  textoContrastado,
} from "@/lib/colores";

describe("colores", () => {
  it("valida y normaliza códigos hexadecimales de 3 y 6 dígitos", () => {
    expect(esHexValido("#fff")).toBe(true);
    expect(esHexValido("#1a7f4b")).toBe(true);
    expect(esHexValido("111111")).toBe(false);
    expect(esHexValido("red")).toBe(false);
    expect(normalizarHex("#abc", "#000000")).toBe("#AABBCC");
    expect(normalizarHex("invalido", "#1A1A1A")).toBe("#1A1A1A");
  });

  it("calcula luminancia y contraste automático según la regla > 0.4", () => {
    expect(luminanciaRelativa("#FFFFFF")).toBeCloseTo(1, 3);
    expect(luminanciaRelativa("#000000")).toBeCloseTo(0, 3);
    expect(textoContrastado("#FFFFFF")).toBe("#111111");
    expect(textoContrastado("#F5F5F7")).toBe("#111111");
    expect(textoContrastado("#1A1A1A")).toBe("#FFFFFF");
    expect(textoContrastado("#1A7F4B")).toBe("#FFFFFF");
  });

  it("mezcla dos colores hexadecimales respetando los límites", () => {
    expect(mezclarHex("#000000", "#FFFFFF", 0.5)).toBe("#808080");
    expect(mezclarHex("#000000", "#FFFFFF", 0)).toBe("#FFFFFF");
    expect(mezclarHex("#000000", "#FFFFFF", 1)).toBe("#000000");
  });

  it("conserva los tokens aprobados cuando fondo y tarjeta son predeterminados", () => {
    const claro = calcularVariablesModo("claro", COLORES_PREDETERMINADOS.claro);
    expect(claro["--color-texto"]).toBe("#111111");
    expect(claro["--color-texto-secundario"]).toBe("#8E8E93");
    expect(claro["--color-texto-pequeno"]).toBe("#6E6E73");
    expect(claro["--color-borde"]).toBe("#E5E5EA");
    expect(claro["--color-borde-tarjeta"]).toBe("transparent");
    expect(claro["--color-pildora"]).toBe("#FFFFFF");
    expect(claro["--color-texto-header"]).toBe("#FFFFFF");
    expect(claro["--color-texto-acento"]).toBe("#FFFFFF");

    const oscuro = calcularVariablesModo("oscuro", COLORES_PREDETERMINADOS.oscuro);
    expect(oscuro["--color-pildora"]).toBe("#2C2C2E");
    expect(oscuro["--color-borde-tarjeta"]).toBe("#2C2C2E");
    expect(oscuro["--color-texto-acento"]).toBe("#111111");
  });

  it("deriva texto, bordes y píldora cuando el vendedor cambia la tarjeta (P-12)", () => {
    const personalizado = calcularVariablesModo("claro", {
      header: "#F2F2F7",
      fondo: "#EFEFF4",
      tarjeta: "#101828",
      acento: "#FFD60A",
    });

    expect(personalizado["--color-texto-header"]).toBe("#111111");
    expect(personalizado["--color-texto-acento"]).toBe("#111111");
    expect(personalizado["--color-texto"]).toBe("#FFFFFF");
    expect(personalizado["--color-texto-secundario"]).toBe(mezclarHex("#FFFFFF", "#101828", 0.56));
    expect(personalizado["--color-texto-pequeno"]).toBe(mezclarHex("#FFFFFF", "#101828", 0.68));
    expect(personalizado["--color-borde"]).toBe(mezclarHex("#FFFFFF", "#101828", 0.14));
    expect(personalizado["--color-borde-tarjeta"]).toBe(mezclarHex("#FFFFFF", "#101828", 0.11));
    expect(personalizado["--color-pildora"]).toBe(mezclarHex("#FFFFFF", "#101828", 0.1));
  });

  it("genera CSS seguro para ambos modos sin inyectar valores inválidos", () => {
    const css = generarEstilosTema({
      claro: {
        header: "red;background:url(x)",
        fondo: "#F9F9F9",
        tarjeta: "#FFFFFF",
        acento: "#111111",
      },
      oscuro: COLORES_PREDETERMINADOS.oscuro,
    });
    expect(css).toContain(':root,:root[data-tema="claro"]');
    expect(css).toContain(':root[data-tema="oscuro"]');
    expect(css).not.toContain("url(x)");
    expect(css).toContain("--color-header:#1A1A1A;");
  });
});
