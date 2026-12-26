"use client";

import { Chip } from "@/componentes/ui";

export interface PropiedadesFiltroChips {
  chips: ReadonlyArray<string>;
  activo: string;
  alSeleccionar: (chip: string) => void;
}

export function FiltroChips({ chips, activo, alSeleccionar }: PropiedadesFiltroChips) {
  return (
    <div
      role="group"
      aria-label="Filtrar por generación de modelo"
      className="flex gap-2 overflow-x-auto pt-0.5 pb-3.5"
    >
      {chips.map((chip) => (
        <Chip key={chip} activo={chip === activo} onClick={() => alSeleccionar(chip)}>
          {chip}
        </Chip>
      ))}
    </div>
  );
}
