import type { InputHTMLAttributes, ReactNode } from "react";
import { cn } from "@/lib/cn";

export function clasesControl(className?: string): string {
  return cn(
    "min-h-11 w-full rounded-[var(--radio-tarjeta)] border border-borde bg-tarjeta px-3 text-[14px] text-texto placeholder:text-texto-secundario read-only:bg-superficie-suave disabled:opacity-60",
    className,
  );
}

export function clasesTextarea(className?: string): string {
  return cn(clasesControl(), "min-h-[88px] resize-y py-2.5", className);
}

export interface PropiedadesCampoFormulario {
  id: string;
  etiqueta: string;
  ayuda?: string;
  error?: string;
  className?: string;
  children: ReactNode;
}

export function CampoFormulario({
  id,
  etiqueta,
  ayuda,
  error,
  className,
  children,
}: PropiedadesCampoFormulario) {
  return (
    <div className={cn("grid gap-1.5", className)}>
      <label htmlFor={id} className="text-[12px] font-medium text-texto-pequeno">
        {etiqueta}
      </label>
      {children}
      {ayuda && !error && <p className="m-0 text-[12px] text-texto-pequeno">{ayuda}</p>}
      {error && (
        <p role="alert" className="m-0 text-[12px] font-medium text-peligro">
          {error}
        </p>
      )}
    </div>
  );
}

export interface PropiedadesInterruptor extends Omit<
  InputHTMLAttributes<HTMLInputElement>,
  "type"
> {
  id: string;
  titulo: string;
  descripcion?: string;
}

export function Interruptor({
  id,
  titulo,
  descripcion,
  className,
  ...resto
}: PropiedadesInterruptor) {
  return (
    <div
      className={cn(
        "flex min-h-[52px] items-center justify-between gap-4 rounded-[var(--radio-tarjeta)] border border-borde bg-tarjeta px-3 py-2.5",
        className,
      )}
    >
      <label htmlFor={id} className="grid cursor-pointer gap-0.5">
        <strong className="text-[14px] font-semibold text-texto">{titulo}</strong>
        {descripcion && <small className="text-[12px] text-texto-pequeno">{descripcion}</small>}
      </label>
      <label
        htmlFor={id}
        className="relative inline-flex min-h-11 min-w-[54px] flex-none cursor-pointer items-center justify-center"
      >
        <input id={id} type="checkbox" className="peer sr-only" {...resto} />
        <span
          aria-hidden="true"
          className="relative h-7 w-12 rounded-full bg-borde transition-colors peer-checked:bg-whatsapp peer-focus-visible:outline-2 peer-focus-visible:outline-offset-2 peer-focus-visible:outline-acento after:absolute after:top-[3px] after:left-[3px] after:h-[22px] after:w-[22px] after:rounded-full after:bg-white after:shadow after:transition-transform after:content-[''] peer-checked:after:translate-x-5"
        />
      </label>
    </div>
  );
}
