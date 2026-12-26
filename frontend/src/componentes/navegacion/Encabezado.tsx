import Image from "next/image";
import Link from "next/link";
import { Search } from "lucide-react";
import { urlCloudinary } from "@/lib/cloudinary";
import { obtenerIniciales } from "@/lib/formato";
import { BotonTema } from "./BotonTema";
import { PestanasEncabezado } from "./PestanasEncabezado";
import type { ElementoNavegacion } from "./navegacionPublica";

export interface PropiedadesEncabezado {
  nombreTienda: string;
  titulo?: string;
  logoPublicId?: string | null;
  enlaceInicio?: string;
  pestanas?: ElementoNavegacion[];
  mostrarBuscar?: boolean;
}

export function Encabezado({
  nombreTienda,
  titulo,
  logoPublicId,
  enlaceInicio = "/",
  pestanas,
  mostrarBuscar = false,
}: PropiedadesEncabezado) {
  const textoTitulo = titulo ?? nombreTienda;
  const iniciales = obtenerIniciales(nombreTienda);
  const urlLogo = logoPublicId ? urlCloudinary(logoPublicId, "logo") : "";

  return (
    <header className="sticky top-[env(safe-area-inset-top,0px)] z-30 h-[var(--alto-header)] bg-header text-texto-header">
      <div className="mx-auto flex h-full max-w-[var(--ancho-maximo)] items-center gap-2 pr-3 pl-4">
        <Link
          href={enlaceInicio}
          className="flex min-w-0 flex-1 items-center gap-2.5 rounded-[var(--radio-logo)]"
        >
          <span className="grid h-9 w-9 flex-none place-items-center overflow-hidden rounded-[var(--radio-logo)] bg-[color-mix(in_srgb,currentColor_22%,transparent)] text-[12px] font-bold">
            {urlLogo && logoPublicId ? (
              <Image
                src={logoPublicId}
                alt={`Logo de ${nombreTienda}`}
                width={36}
                height={36}
                className="h-full w-full object-cover"
              />
            ) : (
              <span aria-hidden="true">{iniciales}</span>
            )}
          </span>
          <span className="truncate text-[18px] font-bold sm:text-[20px]">{textoTitulo}</span>
        </Link>

        {pestanas && pestanas.length > 0 && <PestanasEncabezado elementos={pestanas} />}

        {mostrarBuscar && (
          <Link
            href="/buscar"
            aria-label="Buscar equipos"
            className="inline-grid h-11 w-11 flex-none place-items-center rounded-[var(--radio-boton)] text-inherit transition-colors hover:bg-[color-mix(in_srgb,currentColor_16%,transparent)]"
          >
            <Search size={22} strokeWidth={1.8} aria-hidden="true" />
          </Link>
        )}

        <BotonTema />
      </div>
    </header>
  );
}
