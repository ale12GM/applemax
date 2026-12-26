import Image from "next/image";
import Link from "next/link";
import { Battery, Cpu, Smartphone } from "lucide-react";
import type { components } from "@/contratos/api";
import { Etiqueta } from "@/componentes/ui";
import { urlCloudinary } from "@/lib/cloudinary";
import { formatearCapacidad } from "@/lib/formato";
import { PildoraPrecio } from "./PildoraPrecio";

export interface PropiedadesTarjetaEquipo {
  equipo: components["schemas"]["TarjetaEquipoDto"];
  tienda: Pick<components["schemas"]["TiendaPublicaDto"], "mostrarEnBs" | "tipoCambioBs">;
  precargar?: boolean;
}

export function TarjetaEquipo({ equipo, tienda, precargar = false }: PropiedadesTarjetaEquipo) {
  const capacidad = formatearCapacidad(equipo.capacidadGb);
  const portada = equipo.portada;
  const tieneUrlFoto = Boolean(portada?.publicId && urlCloudinary(portada.publicId, "tarjeta"));

  return (
    <Link
      href={`/equipo/${encodeURIComponent(equipo.slug)}`}
      className="relative flex w-full flex-col items-center gap-1.5 rounded-[var(--radio-tarjeta)] border border-borde-tarjeta bg-tarjeta p-3 text-center shadow-[var(--sombra-tarjeta-1),var(--sombra-tarjeta-2)] transition-transform duration-150 hover:-translate-y-0.5"
    >
      {equipo.estado === "reservado" && (
        <Etiqueta className="absolute top-2 left-2 z-10">Reservado</Etiqueta>
      )}

      <h3 className="m-0 line-clamp-2 w-full pt-1 text-[13px] font-semibold text-texto">
        {equipo.modelo}
      </h3>

      <div className="flex flex-wrap items-center justify-center gap-x-2.5 gap-y-0.5 text-[11px] text-texto-pequeno">
        <span className="inline-flex items-center gap-1">
          <Battery size={13} strokeWidth={1.8} aria-hidden="true" />
          <span>{equipo.bateria} %</span>
        </span>
        <span className="inline-flex items-center gap-1">
          <Cpu size={13} strokeWidth={1.8} aria-hidden="true" />
          <span>{capacidad}</span>
        </span>
      </div>

      <div className="my-1.5 flex h-[132px] w-full items-center justify-center overflow-hidden rounded-[8px]">
        {tieneUrlFoto && portada ? (
          <Image
            src={portada.publicId}
            alt={`${equipo.modelo} ${capacidad} ${equipo.color}`}
            width={400}
            height={400}
            preload={precargar}
            sizes="(max-width: 699px) 45vw, (max-width: 999px) 30vw, 240px"
            className="h-full w-full object-contain"
          />
        ) : (
          <div
            aria-label={`${equipo.modelo} ${capacidad} ${equipo.color} sin foto`}
            className="grid h-full w-full max-w-[112px] place-items-center rounded-[var(--radio-tarjeta)] bg-superficie-suave text-texto-secundario"
          >
            <Smartphone size={44} strokeWidth={1.5} aria-hidden="true" />
          </div>
        )}
      </div>

      <div className="mt-auto w-full">
        <PildoraPrecio precioUsd={equipo.precioUsd} tienda={tienda} />
      </div>
    </Link>
  );
}
