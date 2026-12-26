import type { HTMLAttributes } from "react";
import { cn } from "@/lib/cn";

export interface PropiedadesPanel extends HTMLAttributes<HTMLDivElement> {
  centrado?: boolean;
}

export function Panel({ centrado = false, className, children, ...resto }: PropiedadesPanel) {
  return (
    <div
      className={cn(
        "mb-4 rounded-[var(--radio-tarjeta)] border border-borde-tarjeta bg-tarjeta p-4 shadow-[var(--sombra-tarjeta-1),var(--sombra-tarjeta-2)]",
        centrado && "mx-auto max-w-[520px] text-center",
        className,
      )}
      {...resto}
    >
      {children}
    </div>
  );
}
