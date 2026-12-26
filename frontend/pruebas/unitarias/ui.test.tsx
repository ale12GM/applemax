import { fireEvent, render, screen } from "@testing-library/react";
import { describe, expect, it, vi } from "vitest";
import {
  Aviso,
  Boton,
  CampoFormulario,
  Chip,
  Etiqueta,
  Interruptor,
  Modal,
  clasesControl,
} from "@/componentes/ui";

describe("componentes ui", () => {
  it("renderiza Boton en estado de carga deshabilitado con aria-busy", () => {
    render(<Boton cargando>Guardar</Boton>);
    const boton = screen.getByRole("button", { name: "Guardar" });
    expect(boton).toBeDisabled();
    expect(boton).toHaveAttribute("aria-busy", "true");
  });

  it("refleja el estado activo de Chip con aria-pressed", () => {
    render(<Chip activo>iPhone 15</Chip>);
    expect(screen.getByRole("button", { name: "iPhone 15" })).toHaveAttribute(
      "aria-pressed",
      "true",
    );
  });

  it("renderiza Etiqueta y CampoFormulario con mensaje de error accesible", () => {
    render(
      <>
        <Etiqueta>Reservado</Etiqueta>
        <CampoFormulario id="bateria" etiqueta="Batería (%)" error="Debe estar entre 0 y 100.">
          <input id="bateria" className={clasesControl()} />
        </CampoFormulario>
      </>,
    );
    expect(screen.getByText("Reservado")).toBeInTheDocument();
    expect(screen.getByLabelText("Batería (%)")).toBeInTheDocument();
    expect(screen.getByRole("alert")).toHaveTextContent("Debe estar entre 0 y 100.");
  });

  it("permite alternar Interruptor mediante su etiqueta accesible", () => {
    const alCambiar = vi.fn();
    render(
      <Interruptor
        id="mostrar-bs"
        titulo="Mostrar precios en Bolivianos (Bs.)"
        checked={false}
        onChange={alCambiar}
      />,
    );
    fireEvent.click(screen.getByLabelText("Mostrar precios en Bolivianos (Bs.)"));
    expect(alCambiar).toHaveBeenCalledTimes(1);
  });

  it("cierra Modal al presionar Escape y al pulsar el botón cerrar", () => {
    const alCerrar = vi.fn();
    render(
      <Modal abierto titulo="Agregar iPhone" alCerrar={alCerrar}>
        <p>Contenido de prueba</p>
      </Modal>,
    );
    expect(screen.getByRole("dialog", { name: "Agregar iPhone" })).toBeInTheDocument();

    fireEvent.keyDown(document, { key: "Escape" });
    expect(alCerrar).toHaveBeenCalledTimes(1);

    fireEvent.click(screen.getByRole("button", { name: "Cerrar ventana" }));
    expect(alCerrar).toHaveBeenCalledTimes(2);
  });

  it("muestra Aviso con role status y lo oculta cuando no hay mensaje", () => {
    const { rerender } = render(<Aviso mensaje={null} />);
    expect(screen.queryByRole("status")).not.toBeInTheDocument();

    rerender(<Aviso mensaje="Cambios guardados" />);
    expect(screen.getByRole("status")).toHaveTextContent("Cambios guardados");
  });
});
