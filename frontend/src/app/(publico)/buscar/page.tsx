import type { Metadata } from "next";
import { VistaBuscar } from "@/componentes/catalogo";
import { Panel } from "@/componentes/ui";
import { obtenerCatalogoPublicoSeguro } from "@/lib/api/publico";
import { leerFiltrosDesdeSearchParams } from "@/lib/catalogo";

export const revalidate = 60;

export const metadata: Metadata = {
  title: "Buscar",
  description: "Busca y filtra iPhone por modelo, capacidad, condición, precio y batería.",
};

export interface PropiedadesPaginaBuscar {
  searchParams: Promise<Record<string, string | string[] | undefined>>;
}

export default async function PaginaBuscar({ searchParams }: PropiedadesPaginaBuscar) {
  const [params, catalogo] = await Promise.all([searchParams, obtenerCatalogoPublicoSeguro()]);

  if (catalogo.errorCarga) {
    return (
      <Panel centrado className="mt-6">
        <p className="m-0 text-texto-secundario">
          {catalogo.mensajeError ?? "No se pudo conectar. Intenta de nuevo."}
        </p>
      </Panel>
    );
  }

  const filtrosIniciales = leerFiltrosDesdeSearchParams(params);

  return (
    <VistaBuscar
      equipos={catalogo.equipos}
      modelos={catalogo.modelos}
      tienda={catalogo.tienda}
      filtrosIniciales={filtrosIniciales}
    />
  );
}
