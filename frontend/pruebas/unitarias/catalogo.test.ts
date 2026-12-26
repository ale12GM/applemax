import { describe, expect, it } from "vitest";
import {
  FILTROS_VACIOS,
  construirChipsGeneracion,
  construirQueryFiltros,
  contarFiltrosPanelActivos,
  filtrarEquiposCatalogo,
  formatearEtiquetaRangoPrecio,
  leerFiltrosDesdeSearchParams,
  normalizarTextoBusqueda,
  obtenerGeneracionModelo,
  obtenerIdRangoDesdeLimites,
  type ModeloPublicoDto,
  type TarjetaEquipoDto,
} from "@/lib/catalogo";

const modelos: ModeloPublicoDto[] = [
  { id: 1, nombre: "iPhone 17 Pro Max", orden: 1 },
  { id: 2, nombre: "iPhone 15 Pro", orden: 2 },
  { id: 3, nombre: "iPhone 14", orden: 3 },
  { id: 4, nombre: "iPhone SE (3.ª generación)", orden: 4 },
];

const equipos: TarjetaEquipoDto[] = [
  {
    id: "a1b2c3",
    slug: "iphone-15-pro-256-gb-a1b2c3",
    modeloId: 2,
    modelo: "iPhone 15 Pro",
    capacidadGb: 256,
    color: "Titanio Natural",
    condicion: "seminuevo",
    bateria: 94,
    precioUsd: 950,
    estado: "disponible",
    portada: null,
  },
  {
    id: "d4e5f6",
    slug: "iphone-14-128-gb-d4e5f6",
    modeloId: 3,
    modelo: "iPhone 14",
    capacidadGb: 128,
    color: "Azul Pacífico",
    condicion: "usado",
    bateria: 86,
    precioUsd: 550,
    estado: "reservado",
    portada: null,
  },
  {
    id: "789abc",
    slug: "iphone-se-3-64-gb-789abc",
    modeloId: 4,
    modelo: "iPhone SE (3.ª generación)",
    capacidadGb: 64,
    color: "Negro",
    condicion: "nuevo",
    bateria: 100,
    precioUsd: 380,
    estado: "disponible",
    portada: null,
  },
];

describe("catalogo", () => {
  it("agrupa modelos por generación según P-11", () => {
    expect(obtenerGeneracionModelo("iPhone 17 Pro Max")).toBe("iPhone 17");
    expect(obtenerGeneracionModelo("iPhone 16e")).toBe("iPhone 16");
    expect(obtenerGeneracionModelo("iPhone Air")).toBe("iPhone Air");
    expect(obtenerGeneracionModelo("iPhone SE (3.ª generación)")).toBe("iPhone SE");
    expect(obtenerGeneracionModelo("iPhone 14")).toBe("iPhone 14");
  });

  it("construye chips solo para generaciones con equipos visibles y en orden", () => {
    expect(construirChipsGeneracion(equipos, modelos)).toEqual([
      "Todos",
      "iPhone 15",
      "iPhone 14",
      "iPhone SE",
    ]);
    expect(construirChipsGeneracion([], modelos)).toEqual(["Todos"]);
  });

  it("normaliza búsqueda multi-término sin distinguir mayúsculas ni tildes", () => {
    expect(normalizarTextoBusqueda("  iPhone 14  Azúl  Pacífico ")).toBe("iphone 14 azul pacifico");
    const filtrados = filtrarEquiposCatalogo(equipos, {
      ...FILTROS_VACIOS,
      q: "pacifico iphone 14",
    });
    expect(filtrados.map((e) => e.id)).toEqual(["d4e5f6"]);
  });

  it("combina filtros de modelo, capacidad, condición, precio y batería", () => {
    const porCondicionYBateria = filtrarEquiposCatalogo(equipos, {
      ...FILTROS_VACIOS,
      condicion: "seminuevo",
      bateriaMin: "90",
      precioMin: "800",
      precioMax: "1000",
    });
    expect(porCondicionYBateria.map((e) => e.id)).toEqual(["a1b2c3"]);

    const porModelo = filtrarEquiposCatalogo(equipos, {
      ...FILTROS_VACIOS,
      modelo: "4",
      capacidad: "64",
    });
    expect(porModelo.map((e) => e.id)).toEqual(["789abc"]);
  });

  it("formatea rangos de precio en USD o su equivalente visual en Bs.", () => {
    expect(formatearEtiquetaRangoPrecio(null, 400, { mostrarEnBs: false, tipoCambioBs: 10 })).toBe(
      "Hasta 400 USD",
    );
    expect(
      formatearEtiquetaRangoPrecio(null, 400, { mostrarEnBs: true, tipoCambioBs: 10 }),
    ).toMatch(/^Hasta Bs\.\s*4[.,\s]?000$/);
    expect(
      formatearEtiquetaRangoPrecio(1500, null, { mostrarEnBs: false, tipoCambioBs: null }),
    ).toMatch(/^Más de 1[.,\s]?500 USD$/);
    expect(obtenerIdRangoDesdeLimites("800", "1000")).toBe("800-1000");
    expect(obtenerIdRangoDesdeLimites("500", "700")).toBe("__personalizado__");
  });

  it("lee y serializa filtros en searchParams de forma segura", () => {
    const leidos = leerFiltrosDesdeSearchParams({
      q: "  azul ",
      modelo: "3",
      capacidad: "128",
      condicion: "invalida",
      bateriaMin: "150",
      precioMin: "-5",
      precioMax: "600",
    });
    expect(leidos).toEqual({
      q: "azul",
      modelo: "3",
      capacidad: "128",
      condicion: "",
      precioMin: "",
      precioMax: "600",
      bateriaMin: "",
    });
    expect(contarFiltrosPanelActivos(leidos)).toBe(3);
    expect(construirQueryFiltros(leidos)).toBe("q=azul&modelo=3&capacidad=128&precioMax=600");
  });
});
