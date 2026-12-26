import type { components } from "@/contratos/api";
import { formatearPrecio } from "@/lib/formato";

export interface PropiedadesPildoraPrecio {
  precioUsd: number | string;
  tienda: Pick<components["schemas"]["TiendaPublicaDto"], "mostrarEnBs" | "tipoCambioBs">;
}

export function PildoraPrecio({ precioUsd, tienda }: PropiedadesPildoraPrecio) {
  const texto = formatearPrecio(precioUsd, {
    mostrarEnBs: tienda.mostrarEnBs,
    tipoCambioBs: tienda.tipoCambioBs,
  });

  return (
    <div className="w-full rounded-full border border-borde bg-pildora px-2.5 py-2 text-center text-[13px] font-bold text-texto shadow-[var(--sombra-pildora)]">
      {texto}
    </div>
  );
}
