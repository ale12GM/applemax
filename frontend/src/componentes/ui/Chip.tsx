import type { ButtonHTMLAttributes } from "react";
import { cn } from "@/lib/cn";

export function clasesChip(activo = false, className?: string): string {
  return cn(
    "inline-flex min-h-11 flex-none items-center justify-center gap-1.5 rounded-full border px-4 text-[14px] whitespace-nowrap transition cursor-pointer",
    activo
      ? "border-acento bg-acento text-texto-acento font-semibold"
      : "border-borde bg-tarjeta text-texto font-medium hover:border-texto-secundario",
    className,
  );
}

export interface PropiedadesChip extends ButtonHTMLAttributes<HTMLButtonElement> {
  activo?: boolean;
}

export function Chip({
  activo = false,
  type = "button",
  className,
  children,
  ...resto
}: PropiedadesChip) {
  return (
    <button type={type} aria-pressed={activo} className={clasesChip(activo, className)} {...resto}>
      {children}
    </button>
  );
}
