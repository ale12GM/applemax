import { GrillaEquiposEsqueleto } from "@/componentes/catalogo";
import { Esqueleto, Panel } from "@/componentes/ui";

export default function CargandoBuscar() {
  return (
    <>
      <Panel>
        <div aria-hidden="true" className="grid gap-3">
          <div className="flex gap-2">
            <Esqueleto className="h-11 flex-1" />
            <Esqueleto className="h-11 w-24" />
            <Esqueleto className="h-11 w-28" />
          </div>
          <div className="grid grid-cols-1 gap-3 min-[600px]:grid-cols-2 min-[960px]:grid-cols-3">
            <Esqueleto className="h-16 w-full" />
            <Esqueleto className="h-16 w-full" />
            <Esqueleto className="h-16 w-full" />
          </div>
        </div>
      </Panel>
      <GrillaEquiposEsqueleto cantidad={6} />
    </>
  );
}
