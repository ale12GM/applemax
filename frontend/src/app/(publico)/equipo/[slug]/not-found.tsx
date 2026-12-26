import Link from "next/link";
import { AlertTriangle } from "lucide-react";
import { Panel, clasesBoton } from "@/componentes/ui";

export default function EquipoNoDisponible() {
  return (
    <Panel centrado className="mt-6 px-5 py-8">
      <div className="mb-3.5 inline-grid h-14 w-14 place-items-center rounded-full bg-superficie-suave text-texto">
        <AlertTriangle size={26} strokeWidth={1.8} aria-hidden="true" />
      </div>
      <h1 className="m-0 mb-2 text-[20px] font-bold text-texto">
        Este equipo ya no está disponible.
      </h1>
      <p className="mx-auto mt-0 mb-5 max-w-[340px] text-[12px] text-texto-pequeno">
        Puede haber sido vendido o el enlace ya no existe. Revisa los demás equipos disponibles en
        el catálogo.
      </p>
      <Link href="/" className={clasesBoton({ variante: "principal" })}>
        Volver al catálogo
      </Link>
    </Panel>
  );
}
