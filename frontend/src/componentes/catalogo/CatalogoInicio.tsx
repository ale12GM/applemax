"use client";

import { useMemo, useState } from "react";
import type { components } from "@/contratos/api";
import { Boton, Panel } from "@/componentes/ui";
import { CHIP_TODOS, construirChipsGeneracion, obtenerGeneracionModelo } from "@/lib/catalogo";
import { FiltroChips } from "./FiltroChips";
import { GrillaEquipos } from "./GrillaEquipos";

export interface PropiedadesCatalogoInicio {
  equipos: ReadonlyArray<components["schemas"]["TarjetaEquipoDto"]>;
  modelos: ReadonlyArray<components["schemas"]["ModeloPublicoDto"]>;
  tienda: Pick<components["schemas"]["TiendaPublicaDto"], "mostrarEnBs" | "tipoCambioBs">;
}

export function CatalogoInicio({ equipos, modelos, tienda }: PropiedadesCatalogoInicio) {
  const [chipActivo, setChipActivo] = useState(CHIP_TODOS);

  const chips = useMemo(() => construirChipsGeneracion(equipos, modelos), [equipos, modelos]);
  const chipSeguro = chips.includes(chipActivo) ? chipActivo : CHIP_TODOS;

  const equiposFiltrados = useMemo(() => {
    if (chipSeguro === CHIP_TODOS) return equipos;
    return equipos.filter((equipo) => obtenerGeneracionModelo(equipo.modelo) === chipSeguro);
  }, [equipos, chipSeguro]);

  return (
    <>
      <FiltroChips chips={chips} activo={chipSeguro} alSeleccionar={setChipActivo} />

      {equipos.length === 0 ? (
        <Panel centrado>
          <p className="m-0 text-texto-secundario">
            Por ahora no hay equipos disponibles. Vuelve pronto.
          </p>
        </Panel>
      ) : equiposFiltrados.length === 0 ? (
        <Panel centrado>
          <p className="m-0 mb-3 text-texto-secundario">No hay equipos con esos filtros.</p>
          <Boton variante="secundario" onClick={() => setChipActivo(CHIP_TODOS)}>
            Ver todos
          </Boton>
        </Panel>
      ) : (
        <GrillaEquipos equipos={equiposFiltrados} tienda={tienda} />
      )}
    </>
  );
}
