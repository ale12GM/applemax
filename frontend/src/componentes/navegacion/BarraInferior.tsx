"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import { Home, Search, Store } from "lucide-react";
import { cn } from "@/lib/cn";
import { NAVEGACION_PUBLICA, esRutaActiva, type IconoNavegacion } from "./navegacionPublica";

function IconoBarra({ nombre }: { nombre?: IconoNavegacion }) {
  switch (nombre) {
    case "buscar":
      return <Search size={26} strokeWidth={1.8} aria-hidden="true" />;
    case "tienda":
      return <Store size={26} strokeWidth={1.8} aria-hidden="true" />;
    default:
      return <Home size={26} strokeWidth={1.8} aria-hidden="true" />;
  }
}

export function BarraInferior() {
  const pathname = usePathname();

  return (
    <nav
      aria-label="Navegación inferior"
      className="fixed right-0 bottom-0 left-0 z-30 flex justify-around border-t border-borde bg-tarjeta px-2 pt-1.5 pb-[calc(8px+env(safe-area-inset-bottom,0px))] min-[1000px]:hidden"
    >
      {NAVEGACION_PUBLICA.map((elemento) => {
        const activa = esRutaActiva(pathname, elemento.href);
        return (
          <Link
            key={elemento.href}
            href={elemento.href}
            aria-current={activa ? "page" : undefined}
            className={cn(
              "flex min-h-12 min-w-16 flex-col items-center justify-center gap-0.5 rounded-[var(--radio-tarjeta)] px-2.5 py-0.5 text-[11px] transition-colors",
              activa
                ? "font-semibold text-acento"
                : "font-normal text-texto-secundario hover:text-texto",
            )}
          >
            <IconoBarra nombre={elemento.icono} />
            <span className={activa ? undefined : "text-texto-pequeno"}>{elemento.etiqueta}</span>
          </Link>
        );
      })}
    </nav>
  );
}
