import type { Metadata } from "next";
import { CatalogoInicio } from "@/componentes/catalogo";
import { Panel } from "@/componentes/ui";
import { obtenerCatalogoPublicoSeguro, obtenerTiendaPublicaSegura } from "@/lib/api/publico";
import { urlCloudinary } from "@/lib/cloudinary";
import { obtenerUrlSitio } from "@/lib/sitio";

export const revalidate = 60;

export async function generateMetadata(): Promise<Metadata> {
  const tienda = await obtenerTiendaPublicaSegura();
  const descripcion =
    tienda.descripcion ?? "iPhone nuevos y usados con el estado real de cada equipo.";
  const imagenLogo = tienda.logoPublicId ? urlCloudinary(tienda.logoPublicId, "og") : "";

  return {
    title: tienda.nombre,
    description: descripcion,
    openGraph: {
      title: tienda.nombre,
      description: descripcion,
      type: "website",
      url: obtenerUrlSitio(),
      siteName: tienda.nombre,
      ...(imagenLogo ? { images: [{ url: imagenLogo, width: 1200, height: 630 }] } : {}),
    },
  };
}

export default async function PaginaInicio() {
  const { tienda, modelos, equipos, errorCarga, mensajeError } =
    await obtenerCatalogoPublicoSeguro();

  if (errorCarga) {
    return (
      <Panel centrado className="mt-6">
        <p className="m-0 text-texto-secundario">
          {mensajeError ?? "No se pudo conectar. Intenta de nuevo."}
        </p>
      </Panel>
    );
  }

  return <CatalogoInicio equipos={equipos} modelos={modelos} tienda={tienda} />;
}
