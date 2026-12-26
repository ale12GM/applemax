"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import { cn } from "@/lib/cn";
import { esRutaActiva, type ElementoNavegacion } from "./navegacionPublica";

export interface PropiedadesPestanasEncabezado {
  elementos: ElementoNavegacion[];
  etiquetaAria?: string;
}

export function PestanasEncabezado({
  elementos,
  etiquetaAria = "Navegación principal",
}: PropiedadesPestanasEncabezado) {
  const pathname = usePathname();

  return (
    <nav aria-label={etiquetaAria} className="hidden items-center gap-1 min-[1000px]:flex">
      {elementos.map((elemento) => {
        const activa = esRutaActiva(pathname, elemento.href);
        return (
          <Link
            key={elemento.href}
            href={elemento.href}
            aria-current={activa ? "page" : undefined}
            className={cn(
              "inline-flex h-11 items-center rounded-full px-4 text-[14px] font-semibold whitespace-nowrap transition",
              activa
                ? "bg-[color-mix(in_srgb,currentColor_24%,transparent)] opacity-100"
                : "opacity-75 hover:bg-[color-mix(in_srgb,currentColor_14%,transparent)] hover:opacity-95",
            )}
          >
            {elemento.etiqueta}
          </Link>
        );
      })}
    </nav>
  );
}
