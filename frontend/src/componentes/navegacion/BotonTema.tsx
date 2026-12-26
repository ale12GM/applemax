"use client";

import { useSyncExternalStore } from "react";
import { Moon, Sun } from "lucide-react";
import { CLAVE_TEMA_CLIENTE, guardarTemaCliente, leerTemaEnDocumento } from "@/lib/tema";
import type { ModoTema } from "@/lib/colores";

function suscribirCambioTema(alCambiar: () => void): () => void {
  if (typeof document === "undefined") {
    return () => {};
  }

  const observador = new MutationObserver(alCambiar);
  observador.observe(document.documentElement, {
    attributes: true,
    attributeFilter: ["data-tema"],
  });

  const manejarStorage = (evento: StorageEvent) => {
    if (
      evento.key === CLAVE_TEMA_CLIENTE &&
      (evento.newValue === "claro" || evento.newValue === "oscuro")
    ) {
      document.documentElement.setAttribute("data-tema", evento.newValue);
    }
  };

  window.addEventListener("storage", manejarStorage);
  return () => {
    observador.disconnect();
    window.removeEventListener("storage", manejarStorage);
  };
}

function obtenerInstantaneaServidor(): ModoTema {
  return "claro";
}

export function BotonTema() {
  const tema = useSyncExternalStore(
    suscribirCambioTema,
    leerTemaEnDocumento,
    obtenerInstantaneaServidor,
  );

  const esOscuro = tema === "oscuro";

  const manejarClick = () => {
    const actual = leerTemaEnDocumento();
    const siguiente: ModoTema = actual === "oscuro" ? "claro" : "oscuro";
    guardarTemaCliente(siguiente);
  };

  return (
    <button
      type="button"
      onClick={manejarClick}
      aria-label={esOscuro ? "Cambiar a modo claro" : "Cambiar a modo oscuro"}
      className="inline-grid h-11 w-11 flex-none place-items-center rounded-[var(--radio-boton)] text-inherit transition-colors hover:bg-[color-mix(in_srgb,currentColor_16%,transparent)] cursor-pointer"
    >
      {esOscuro ? (
        <Sun size={22} strokeWidth={1.8} aria-hidden="true" />
      ) : (
        <Moon size={22} strokeWidth={1.8} aria-hidden="true" />
      )}
    </button>
  );
}
