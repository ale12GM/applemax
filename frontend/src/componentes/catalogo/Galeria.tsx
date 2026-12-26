"use client";

import { useState } from "react";
import Image from "next/image";
import { Smartphone } from "lucide-react";
import type { components } from "@/contratos/api";
import { Etiqueta } from "@/componentes/ui";
import { cn } from "@/lib/cn";
import { urlCloudinary } from "@/lib/cloudinary";

export interface PropiedadesGaleria {
  fotos: ReadonlyArray<components["schemas"]["FotoDto"]>;
  tituloEquipo: string;
  color: string;
  estado: components["schemas"]["EstadoEquipoPublico"];
}

export function Galeria({ fotos, tituloEquipo, color, estado }: PropiedadesGaleria) {
  const [indiceActivo, setIndiceActivo] = useState(0);
  const indiceSeguro = indiceActivo < fotos.length ? indiceActivo : 0;
  const fotoActiva = fotos[indiceSeguro] ?? null;
  const tieneUrlPrincipal = Boolean(
    fotoActiva?.publicId && urlCloudinary(fotoActiva.publicId, "detalle"),
  );

  return (
    <div>
      <div className="relative grid min-h-[320px] place-items-center overflow-hidden rounded-[var(--radio-tarjeta)] border border-borde-tarjeta bg-tarjeta p-6 shadow-[var(--sombra-tarjeta-1),var(--sombra-tarjeta-2)]">
        {estado === "reservado" && (
          <Etiqueta className="absolute top-3 left-3 z-10">Reservado</Etiqueta>
        )}

        {tieneUrlPrincipal && fotoActiva ? (
          <Image
            src={fotoActiva.publicId}
            alt={`${tituloEquipo} ${color} — foto ${indiceSeguro + 1} de ${fotos.length}`}
            width={1200}
            height={1200}
            preload
            sizes="(max-width: 799px) 92vw, 560px"
            className="max-h-[440px] w-full object-contain"
          />
        ) : (
          <div
            aria-label={`${tituloEquipo} ${color} sin fotos`}
            className="grid h-[260px] w-full max-w-[200px] place-items-center rounded-[var(--radio-modal)] bg-superficie-suave text-texto-secundario"
          >
            <Smartphone size={72} strokeWidth={1.4} aria-hidden="true" />
          </div>
        )}

        {fotos.length > 0 && (
          <span className="absolute right-3 bottom-3 rounded-full bg-superficie-suave px-2.5 py-1 text-[11px] font-semibold text-texto-pequeno">
            {indiceSeguro + 1}/{fotos.length}
          </span>
        )}
      </div>

      {fotos.length > 1 && (
        <div
          role="group"
          aria-label="Miniaturas del equipo"
          className="mt-3 flex gap-2 overflow-x-auto pb-1"
        >
          {fotos.map((foto, indice) => {
            const esActiva = indice === indiceSeguro;
            const tieneMiniatura = Boolean(urlCloudinary(foto.publicId, "miniatura"));

            return (
              <button
                key={foto.id}
                type="button"
                aria-label={`Ver foto ${indice + 1} de ${fotos.length}`}
                aria-pressed={esActiva}
                onClick={() => setIndiceActivo(indice)}
                className={cn(
                  "grid h-[60px] w-[60px] flex-none place-items-center overflow-hidden rounded-[var(--radio-tarjeta)] border-2 bg-tarjeta text-[11px] font-semibold text-texto-pequeno cursor-pointer transition-colors",
                  esActiva
                    ? "border-acento text-texto"
                    : "border-borde hover:border-texto-secundario",
                )}
              >
                {tieneMiniatura ? (
                  <Image
                    src={foto.publicId}
                    alt={`${tituloEquipo} miniatura ${indice + 1}`}
                    width={160}
                    height={160}
                    sizes="60px"
                    className="h-full w-full object-cover"
                  />
                ) : (
                  <span>{indice + 1}</span>
                )}
              </button>
            );
          })}
        </div>
      )}
    </div>
  );
}
