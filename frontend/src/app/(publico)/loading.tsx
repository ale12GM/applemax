import { GrillaEquiposEsqueleto } from "@/componentes/catalogo";
import { Esqueleto } from "@/componentes/ui";

export default function CargandoInicio() {
  return (
    <>
      <div aria-hidden="true" className="flex gap-2 overflow-hidden pt-0.5 pb-3.5">
        <Esqueleto className="h-11 w-20 flex-none rounded-full" />
        <Esqueleto className="h-11 w-28 flex-none rounded-full" />
        <Esqueleto className="h-11 w-28 flex-none rounded-full" />
        <Esqueleto className="h-11 w-28 flex-none rounded-full" />
      </div>
      <GrillaEquiposEsqueleto />
    </>
  );
}
