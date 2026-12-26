import { describe, expect, it } from "vitest";
import { CLAVE_TEMA_CLIENTE, generarScriptTema } from "@/lib/tema";

describe("tema", () => {
  it("genera el script inline anti-parpadeo respetando el tema predeterminado", () => {
    const scriptSistema = generarScriptTema("sistema");
    expect(scriptSistema).toContain(CLAVE_TEMA_CLIENTE);
    expect(scriptSistema).toContain("prefers-color-scheme: dark");
    expect(scriptSistema).toContain('setAttribute("data-tema"');

    const scriptOscuro = generarScriptTema("oscuro");
    expect(scriptOscuro).toContain('"oscuro"');
  });
});
