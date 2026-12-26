"use client";

import { useEffect } from "react";
import { cn } from "@/lib/cn";

export interface PropiedadesAviso {
  mensaje: string | null;
  duracionMs?: number;
  alOcultar?: () => void;
  className?: string;
}

export function Aviso({ mensaje, duracionMs = 2200, alOcultar, className }: PropiedadesAviso) {
  useEffect(() => {
    if (!mensaje || !alOcultar) return;
    const temporizador = window.setTimeout(alOcultar, duracionMs);
    return () => window.clearTimeout(temporizador);
  }, [mensaje, duracionMs, alOcultar]);

  if (!mensaje) return null;

  return (
    <div
      role="status"
      aria-live="polite"
      className={cn(
        "fixed bottom-[calc(92px+env(safe-area-inset-bottom,0px))] left-1/2 z-[70] max-w-[calc(100%-32px)] -translate-x-1/2 rounded-[var(--radio-boton)] bg-aviso px-[18px] py-3 text-[13px] font-semibold text-white shadow-[0_10px_28px_rgba(0,0,0,0.28)] min-[1000px]:bottom-6",
        className,
      )}
    >
      {mensaje}
    </div>
  );
}
