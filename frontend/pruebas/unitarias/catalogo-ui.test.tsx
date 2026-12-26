import { fireEvent, render, screen } from "@testing-library/react";
import { afterEach, describe, expect, it, vi } from "vitest";
import { CatalogoInicio, Galeria, TarjetaEquipo, VistaBuscar } from "@/componentes/catalogo";
import { FILTROS_VACIOS, type ModeloPublicoDto, type TarjetaEquipoDto } from "@/lib/catalogo";
import { loaderCloudinary } from "@/lib/cloudinary";

vi.mock("next/navigation", () => ({
  usePathname: () => "/buscar",
}));

vi.mock("next/image", () => ({
  default: ({
    src,
    alt,
    width,
    height,
    className,
  }: {
    src: string;
    alt: string;
    width: number;
    height: number;
    className?: string;
  }) => (
    // eslint-disable-next-line @next/next/no-img-element
    <img
      src={loaderCloudinary({ src, width })}
      alt={alt}
      width={width}
      height={height}
      className={className}
    />
  ),
}));

const envOriginal = process.env.NEXT_PUBLIC_CLOUDINARY_CLOUD_NAME;

afterEach(() => {
  if (envOriginal === undefined) {
    delete process.env.NEXT_PUBLIC_CLOUDINARY_CLOUD_NAME;
  } else {
    process.env.NEXT_PUBLIC_CLOUDINARY_CLOUD_NAME = envOriginal;
  }
});

const modelos: ModeloPublicoDto[] = [
  { id: 1, nombre: "iPhone 15 Pro", orden: 1 },
  { id: 2, nombre: "iPhone 14", orden: 2 },
];

const equipos: TarjetaEquipoDto[] = [
  {
    id: "a1b2c3",
    slug: "iphone-15-pro-256-gb-a1b2c3",
    modeloId: 1,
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
    modeloId: 2,
    modelo: "iPhone 14",
    capacidadGb: 128,
    color: "Azul",
    condicion: "usado",
    bateria: 86,
    precioUsd: 550,
    estado: "reservado",
    portada: null,
  },
];

const tiendaUsd = { mostrarEnBs: false, tipoCambioBs: 10 };

describe("componentes catalogo", () => {
  it("renderiza TarjetaEquipo con enlace por slug, sin condición y con etiqueta Reservado cuando aplica", () => {
    const { container } = render(<TarjetaEquipo equipo={equipos[1]!} tienda={tiendaUsd} />);

    const enlace = screen.getByRole("link");
    expect(enlace).toHaveAttribute("href", "/equipo/iphone-14-128-gb-d4e5f6");
    expect(screen.getByText("Reservado")).toBeInTheDocument();
    expect(screen.getByText("iPhone 14")).toBeInTheDocument();
    expect(screen.getByText("86 %")).toBeInTheDocument();
    expect(screen.getByText("128 GB")).toBeInTheDocument();
    expect(screen.getByText("550 USD")).toBeInTheDocument();
    expect(container.textContent).not.toMatch(/usado|seminuevo|nuevo/i);
    expect(container.textContent).not.toMatch(/imei/i);
  });

  it("filtra por chip de generación y muestra estado vacío del catálogo en CatalogoInicio", () => {
    const { rerender } = render(
      <CatalogoInicio equipos={equipos} modelos={modelos} tienda={tiendaUsd} />,
    );

    fireEvent.click(screen.getByRole("button", { name: "iPhone 15" }));
    expect(screen.getByRole("link", { name: /iPhone 15 Pro/ })).toBeInTheDocument();
    expect(screen.queryByRole("link", { name: /iPhone 14/ })).not.toBeInTheDocument();

    rerender(<CatalogoInicio equipos={[]} modelos={[]} tienda={tiendaUsd} />);
    expect(
      screen.getByText("Por ahora no hay equipos disponibles. Vuelve pronto."),
    ).toBeInTheDocument();
  });

  it("oculta filtros al enviar búsqueda, muestra chips removibles y permite quitarlos en VistaBuscar", () => {
    const replaceStateSpy = vi.spyOn(window.history, "replaceState");

    render(
      <VistaBuscar
        equipos={equipos}
        modelos={modelos}
        tienda={{ mostrarEnBs: true, tipoCambioBs: 10 }}
        filtrosIniciales={FILTROS_VACIOS}
      />,
    );

    expect(
      screen.getByText(/Precios referenciales convertidos con tipo de cambio 1 USD = 10 Bs\./),
    ).toBeInTheDocument();

    fireEvent.change(screen.getByLabelText("Buscar modelo o color"), {
      target: { value: "azul" },
    });
    expect(screen.getByText("1 equipo encontrado")).toBeInTheDocument();
    expect(screen.getByRole("button", { name: 'Quitar filtro Texto: "azul"' })).toBeInTheDocument();
    expect(replaceStateSpy).toHaveBeenCalledWith(null, "", "/buscar?q=azul");

    fireEvent.click(screen.getByRole("button", { name: "Buscar" }));
    expect(screen.queryByLabelText("Condición")).not.toBeInTheDocument();

    fireEvent.click(screen.getByRole("button", { name: "Quitar todos" }));
    expect(screen.getByText("2 equipos encontrados")).toBeInTheDocument();

    replaceStateSpy.mockRestore();
  });

  it("permite cambiar la foto activa desde las miniaturas en Galeria", () => {
    process.env.NEXT_PUBLIC_CLOUDINARY_CLOUD_NAME = "demo";
    render(
      <Galeria
        fotos={[
          { id: "f1", publicId: "manzana-shop/equipos/foto1", orden: 0, ancho: 1200, alto: 1200 },
          { id: "f2", publicId: "manzana-shop/equipos/foto2", orden: 1, ancho: 1200, alto: 1200 },
        ]}
        tituloEquipo="iPhone 15 Pro 256 GB"
        color="Titanio Natural"
        estado="reservado"
      />,
    );

    expect(screen.getByText("1/2")).toBeInTheDocument();
    expect(screen.getByText("Reservado")).toBeInTheDocument();

    const segundaMiniatura = screen.getByRole("button", { name: "Ver foto 2 de 2" });
    fireEvent.click(segundaMiniatura);
    expect(screen.getByText("2/2")).toBeInTheDocument();
    expect(segundaMiniatura).toHaveAttribute("aria-pressed", "true");
  });
});
