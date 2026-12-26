import type { ButtonHTMLAttributes } from "react";
import { cn } from "@/lib/cn";

export type VarianteBoton = "principal" | "secundario" | "whatsapp" | "peligro" | "peligroBorde";

const CLASES_VARIANTE: Record<VarianteBoton, string> = {
  principal: "bg-acento text-texto-acento border-transparent hover:opacity-90",
  secundario: "bg-tarjeta text-texto border-borde hover:bg-superficie-suave",
  whatsapp: "bg-whatsapp text-white border-transparent hover:opacity-90",
  peligro: "bg-peligro text-white border-transparent hover:opacity-90",
  peligroBorde: "bg-tarjeta text-peligro border-borde hover:bg-peligro-fondo",
};

export function clasesBoton({
  variante = "principal",
  anchoCompleto = false,
  className,
}: {
  variante?: VarianteBoton;
  anchoCompleto?: boolean;
  className?: string;
} = {}): string {
  return cn(
    "inline-flex min-h-11 items-center justify-center gap-2 rounded-[var(--radio-boton)] border px-[18px] text-[14px] font-bold whitespace-nowrap transition active:scale-[0.99] disabled:cursor-not-allowed disabled:opacity-55 cursor-pointer",
    CLASES_VARIANTE[variante],
    anchoCompleto && "w-full",
    className,
  );
}

export interface PropiedadesBoton extends ButtonHTMLAttributes<HTMLButtonElement> {
  variante?: VarianteBoton;
  anchoCompleto?: boolean;
  cargando?: boolean;
}

export function Boton({
  variante = "principal",
  anchoCompleto = false,
  cargando = false,
  disabled,
  type = "button",
  className,
  children,
  ...resto
}: PropiedadesBoton) {
  return (
    <button
      type={type}
      disabled={disabled || cargando}
      aria-busy={cargando || undefined}
      className={clasesBoton({ variante, anchoCompleto, className })}
      {...resto}
    >
      {cargando && <span className="spinner-icono" aria-hidden="true" />}
      {children}
    </button>
  );
}
