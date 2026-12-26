import type { HTMLAttributes } from "react";
import { cn } from "@/lib/cn";

export type VarianteEtiqueta = "acento" | "suave" | "exito" | "peligro";

const CLASES_VARIANTE: Record<VarianteEtiqueta, string> = {
  acento: "bg-acento text-texto-acento",
  suave: "bg-superficie-suave text-texto border border-borde",
  exito: "bg-[var(--color-exito-fondo)] text-whatsapp",
  peligro: "bg-peligro-fondo text-peligro",
};

export interface PropiedadesEtiqueta extends HTMLAttributes<HTMLSpanElement> {
  variante?: VarianteEtiqueta;
}

export function Etiqueta({
  variante = "acento",
  className,
  children,
  ...resto
}: PropiedadesEtiqueta) {
  return (
    <span
      className={cn(
        "inline-flex items-center rounded-full px-2 py-[3px] text-[10px] leading-[1.2] font-bold",
        CLASES_VARIANTE[variante],
        className,
      )}
      {...resto}
    >
      {children}
    </span>
  );
}
