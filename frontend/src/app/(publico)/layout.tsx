import type { ReactNode } from "react";
import { BarraInferior, Encabezado, NAVEGACION_PUBLICA } from "@/componentes/navegacion";
import { obtenerTiendaPublicaSegura } from "@/lib/api/publico";

export default async function LayoutPublico({ children }: { children: ReactNode }) {
  const tienda = await obtenerTiendaPublicaSegura();

  return (
    <div className="min-h-screen pb-[calc(82px+env(safe-area-inset-bottom,0px))] min-[1000px]:pb-6">
      <Encabezado
        nombreTienda={tienda.nombre}
        logoPublicId={tienda.logoPublicId}
        enlaceInicio="/"
        pestanas={NAVEGACION_PUBLICA}
        mostrarBuscar
      />
      <main className="mx-auto max-w-[var(--ancho-maximo)] p-4">{children}</main>
      <BarraInferior />
    </div>
  );
}
