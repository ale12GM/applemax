import { describe, expect, it } from "vitest";
import {
  armarLinkWhatsappEquipo,
  armarLinkWhatsappTienda,
  armarMensajeEquipo,
  armarMensajeTienda,
  limpiarTelefonoWhatsapp,
  type ConfiguracionWhatsappTienda,
} from "@/lib/whatsapp";

const tiendaBase: ConfiguracionWhatsappTienda = {
  nombre: "Manzana Shop",
  whatsapp: "+591 700-12345",
  mostrarWhatsapp: true,
  mostrarEnBs: false,
  tipoCambioBs: 10,
};

describe("whatsapp", () => {
  it("limpia el número telefónico dejando solo dígitos", () => {
    expect(limpiarTelefonoWhatsapp("+591 700-12345")).toBe("59170012345");
  });

  it("arma el mensaje del equipo en USD o Bs. según la configuración", () => {
    expect(
      armarMensajeEquipo({
        modelo: "iPhone 15 Pro",
        capacidadGb: 256,
        precioUsd: 850,
        urlEquipo: "https://manzanashop.bo/equipo/iphone-15-pro-256-gb-a8f3c1",
        tienda: tiendaBase,
      }),
    ).toBe(
      "Hola, me interesa el iPhone 15 Pro 256 GB (850 USD). https://manzanashop.bo/equipo/iphone-15-pro-256-gb-a8f3c1",
    );

    const mensajeBs = armarMensajeEquipo({
      modelo: "iPhone 15 Pro",
      capacidadGb: 1024,
      precioUsd: 850,
      urlEquipo: "https://manzanashop.bo/equipo/iphone-15-pro-1-tb-a8f3c1",
      tienda: { ...tiendaBase, mostrarEnBs: true, tipoCambioBs: 10 },
    });
    expect(mensajeBs).toContain("1 TB");
    expect(mensajeBs).toContain("Bs.");
  });

  it("devuelve null cuando mostrarWhatsapp es false o el teléfono está vacío", () => {
    expect(armarLinkWhatsappTienda({ ...tiendaBase, mostrarWhatsapp: false })).toBeNull();
    expect(
      armarLinkWhatsappEquipo({
        modelo: "iPhone 15",
        capacidadGb: 128,
        precioUsd: 650,
        urlEquipo: "https://manzanashop.bo/equipo/iphone-15-128-gb-abc123",
        tienda: { ...tiendaBase, whatsapp: "   " },
      }),
    ).toBeNull();
  });

  it("construye enlaces wa.me codificados correctamente", () => {
    const linkTienda = armarLinkWhatsappTienda(tiendaBase);
    expect(linkTienda).toBe(
      `https://wa.me/59170012345?text=${encodeURIComponent(armarMensajeTienda("Manzana Shop"))}`,
    );
  });
});
