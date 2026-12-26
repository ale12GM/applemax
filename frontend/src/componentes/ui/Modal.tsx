"use client";

import { useEffect, useId, useRef, type ReactNode } from "react";
import { X } from "lucide-react";
import { cn } from "@/lib/cn";

export interface PropiedadesModal {
  abierto: boolean;
  titulo: string;
  alCerrar: () => void;
  children: ReactNode;
  className?: string;
}

const SELECTOR_ENFOCABLES =
  'a[href], button:not([disabled]), textarea:not([disabled]), input:not([disabled]), select:not([disabled]), [tabindex]:not([tabindex="-1"])';

export function Modal({ abierto, titulo, alCerrar, children, className }: PropiedadesModal) {
  const idTitulo = useId();
  const refCaja = useRef<HTMLDivElement>(null);
  const alCerrarRef = useRef(alCerrar);

  useEffect(() => {
    alCerrarRef.current = alCerrar;
  }, [alCerrar]);

  useEffect(() => {
    if (!abierto) return;

    const elementoPrevio =
      document.activeElement instanceof HTMLElement ? document.activeElement : null;
    const overflowPrevio = document.body.style.overflow;
    document.body.style.overflow = "hidden";

    const caja = refCaja.current;
    if (caja) {
      const primerEnfocable = caja.querySelector<HTMLElement>(SELECTOR_ENFOCABLES);
      (primerEnfocable ?? caja).focus();
    }

    const manejarTecla = (evento: KeyboardEvent) => {
      if (evento.key === "Escape") {
        evento.preventDefault();
        alCerrarRef.current();
        return;
      }

      if (evento.key !== "Tab" || !caja) return;
      const enfocables = Array.from(caja.querySelectorAll<HTMLElement>(SELECTOR_ENFOCABLES));
      if (enfocables.length === 0) {
        evento.preventDefault();
        return;
      }
      const primero = enfocables[0];
      const ultimo = enfocables[enfocables.length - 1];
      const activo = document.activeElement;

      if (evento.shiftKey && activo === primero) {
        evento.preventDefault();
        ultimo?.focus();
      } else if (!evento.shiftKey && activo === ultimo) {
        evento.preventDefault();
        primero?.focus();
      }
    };

    document.addEventListener("keydown", manejarTecla);
    return () => {
      document.removeEventListener("keydown", manejarTecla);
      document.body.style.overflow = overflowPrevio;
      elementoPrevio?.focus();
    };
  }, [abierto]);

  if (!abierto) return null;

  return (
    <div
      className="fixed inset-0 z-50 grid place-items-center bg-black/50 p-4"
      onMouseDown={(evento) => {
        if (evento.target === evento.currentTarget) {
          alCerrar();
        }
      }}
    >
      <div
        ref={refCaja}
        role="dialog"
        aria-modal="true"
        aria-labelledby={idTitulo}
        tabIndex={-1}
        className={cn(
          "max-h-[90vh] w-full max-w-[440px] overflow-y-auto rounded-[var(--radio-modal)] border border-borde bg-tarjeta p-5 shadow-[var(--sombra-modal)]",
          className,
        )}
      >
        <div className="mb-3.5 flex items-center justify-between gap-3">
          <h2 id={idTitulo} className="m-0 text-[18px] font-bold text-texto">
            {titulo}
          </h2>
          <button
            type="button"
            onClick={alCerrar}
            aria-label="Cerrar ventana"
            className="inline-grid h-11 w-11 flex-none place-items-center rounded-[var(--radio-boton)] text-texto hover:bg-superficie-suave cursor-pointer"
          >
            <X size={20} strokeWidth={1.8} aria-hidden="true" />
          </button>
        </div>
        {children}
      </div>
    </div>
  );
}
