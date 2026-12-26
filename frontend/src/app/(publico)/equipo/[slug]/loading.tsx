import { Esqueleto, Panel } from "@/componentes/ui";

export default function CargandoEquipo() {
  return (
    <div aria-busy="true" aria-label="Cargando equipo">
      <Esqueleto className="mb-4 h-11 w-44 rounded-[var(--radio-boton)]" />
      <div className="grid grid-cols-1 gap-5 min-[800px]:grid-cols-2">
        <Esqueleto className="h-[340px] w-full rounded-[var(--radio-tarjeta)]" />
        <Panel className="mb-0">
          <div className="grid gap-3">
            <Esqueleto className="h-7 w-2/3" />
            <Esqueleto className="h-8 w-1/3" />
            <Esqueleto className="h-10 w-full" />
            <Esqueleto className="h-10 w-full" />
            <Esqueleto className="h-10 w-full" />
            <Esqueleto className="h-11 w-full rounded-[var(--radio-boton)]" />
          </div>
        </Panel>
      </div>
    </div>
  );
}
