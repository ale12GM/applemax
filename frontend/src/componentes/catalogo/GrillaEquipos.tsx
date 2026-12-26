import type { components } from "@/contratos/api";
import { Esqueleto } from "@/componentes/ui";
import { TarjetaEquipo } from "./TarjetaEquipo";

export interface PropiedadesGrillaEquipos {
  equipos: ReadonlyArray<components["schemas"]["TarjetaEquipoDto"]>;
  tienda: Pick<components["schemas"]["TiendaPublicaDto"], "mostrarEnBs" | "tipoCambioBs">;
}

export function GrillaEquipos({ equipos, tienda }: PropiedadesGrillaEquipos) {
  return (
    <div className="grid grid-cols-2 gap-3 min-[700px]:grid-cols-3 min-[700px]:gap-4 min-[1000px]:grid-cols-4 min-[1000px]:gap-5">
      {equipos.map((equipo, indice) => (
        <TarjetaEquipo key={equipo.id} equipo={equipo} tienda={tienda} precargar={indice < 4} />
      ))}
    </div>
  );
}

export function GrillaEquiposEsqueleto({ cantidad = 8 }: { cantidad?: number }) {
  return (
    <div
      aria-busy="true"
      aria-label="Cargando equipos"
      className="grid grid-cols-2 gap-3 min-[700px]:grid-cols-3 min-[700px]:gap-4 min-[1000px]:grid-cols-4 min-[1000px]:gap-5"
    >
      {Array.from({ length: cantidad }).map((_, indice) => (
        <div
          key={indice}
          className="flex flex-col items-center gap-2.5 rounded-[var(--radio-tarjeta)] border border-borde-tarjeta bg-tarjeta p-3 shadow-[var(--sombra-tarjeta-1),var(--sombra-tarjeta-2)]"
        >
          <Esqueleto className="h-4 w-3/4" />
          <Esqueleto className="h-3 w-1/2" />
          <Esqueleto className="my-1.5 h-[132px] w-full max-w-[112px]" />
          <Esqueleto className="h-9 w-full rounded-full" />
        </div>
      ))}
    </div>
  );
}
