import type { Metadata } from "next";
import Link from "next/link";
import { notFound } from "next/navigation";
import { ArrowLeft, MessageCircle } from "lucide-react";
import { Galeria } from "@/componentes/catalogo";
import { Etiqueta, Panel, clasesBoton } from "@/componentes/ui";
import { obtenerEquipoPublicoODetalle, obtenerTiendaPublicaSegura } from "@/lib/api/publico";
import { urlCloudinary } from "@/lib/cloudinary";
import {
  formatearCapacidad,
  formatearCondicion,
  formatearPrecio,
  normalizarNumero,
} from "@/lib/formato";
import { construirUrlEquipoPublico } from "@/lib/sitio";
import { armarLinkWhatsappEquipo } from "@/lib/whatsapp";

export const revalidate = 60;

export interface PropiedadesPaginaEquipo {
  params: Promise<{ slug: string }>;
}

export async function generateMetadata({ params }: PropiedadesPaginaEquipo): Promise<Metadata> {
  const { slug } = await params;
  const [tienda, resultado] = await Promise.all([
    obtenerTiendaPublicaSegura(),
    obtenerEquipoPublicoODetalle(slug),
  ]);

  if (resultado.tipo !== "ok") {
    return {
      title: "Equipo no disponible",
      description: `Revisa los equipos disponibles en ${tienda.nombre}.`,
    };
  }

  const { equipo } = resultado;
  const capacidad = formatearCapacidad(equipo.capacidadGb);
  const precio = formatearPrecio(equipo.precioUsd, {
    mostrarEnBs: tienda.mostrarEnBs,
    tipoCambioBs: tienda.tipoCambioBs,
  });
  const titulo = `${equipo.modelo} ${capacidad} · ${precio}`;
  const descripcion = `Batería ${equipo.bateria} % · ${tienda.nombre}`;
  const imagenPublicId = equipo.portada?.publicId ?? tienda.logoPublicId;
  const imagenOg = imagenPublicId ? urlCloudinary(imagenPublicId, "og") : "";

  return {
    title: titulo,
    description: descripcion,
    openGraph: {
      title: titulo,
      description: descripcion,
      type: "website",
      url: construirUrlEquipoPublico(equipo.slug),
      siteName: tienda.nombre,
      ...(imagenOg ? { images: [{ url: imagenOg, width: 1200, height: 630 }] } : {}),
    },
  };
}

function FilaEspecificacion({ etiqueta, valor }: { etiqueta: string; valor: string }) {
  return (
    <div className="flex items-baseline justify-between gap-4 border-b border-borde py-3 last:border-b-0">
      <span className="text-texto-pequeno">{etiqueta}</span>
      <span className="text-right font-semibold text-texto">{valor}</span>
    </div>
  );
}

export default async function PaginaEquipo({ params }: PropiedadesPaginaEquipo) {
  const { slug } = await params;
  const [tienda, resultado] = await Promise.all([
    obtenerTiendaPublicaSegura(),
    obtenerEquipoPublicoODetalle(slug),
  ]);

  if (resultado.tipo === "no_encontrado") {
    notFound();
  }

  if (resultado.tipo === "error") {
    return (
      <Panel centrado className="mt-6">
        <p className="m-0 mb-4 text-texto-secundario">{resultado.mensaje}</p>
        <Link href="/" className={clasesBoton({ variante: "secundario" })}>
          <ArrowLeft size={18} strokeWidth={1.8} aria-hidden="true" />
          <span>Volver al catálogo</span>
        </Link>
      </Panel>
    );
  }

  const { equipo } = resultado;
  const capacidad = formatearCapacidad(equipo.capacidadGb);
  const precio = formatearPrecio(equipo.precioUsd, {
    mostrarEnBs: tienda.mostrarEnBs,
    tipoCambioBs: tienda.tipoCambioBs,
  });
  const tc = tienda.tipoCambioBs === null ? 0 : normalizarNumero(tienda.tipoCambioBs);
  const mostrarNotaBs = tienda.mostrarEnBs && tc > 0;
  const textoPiezas = equipo.piezasCambiadas?.trim() ? equipo.piezasCambiadas.trim() : "Ninguna";

  const linkWhatsapp = armarLinkWhatsappEquipo({
    modelo: equipo.modelo,
    capacidadGb: equipo.capacidadGb,
    precioUsd: equipo.precioUsd,
    urlEquipo: construirUrlEquipoPublico(equipo.slug),
    tienda,
  });

  return (
    <>
      <div className="mb-4">
        <Link href="/" className={clasesBoton({ variante: "secundario" })}>
          <ArrowLeft size={18} strokeWidth={1.8} aria-hidden="true" />
          <span>Volver al catálogo</span>
        </Link>
      </div>

      <div className="grid grid-cols-1 items-start gap-5 min-[800px]:grid-cols-2">
        <Galeria
          fotos={equipo.fotos}
          tituloEquipo={`${equipo.modelo} ${capacidad}`}
          color={equipo.color}
          estado={equipo.estado}
        />

        <Panel className="mb-0">
          {equipo.estado === "reservado" && (
            <div className="mb-3">
              <Etiqueta>Reservado</Etiqueta>
            </div>
          )}

          <h1 className="m-0 text-[22px] font-bold text-texto">
            {equipo.modelo} · {capacidad}
          </h1>

          <p className="mt-2 mb-1 text-[24px] font-bold text-texto">{precio}</p>

          {mostrarNotaBs ? (
            <p className="m-0 mb-3 text-[12px] text-texto-pequeno">
              Precio referencial en Bolivianos (1 USD = {tc} Bs.)
            </p>
          ) : (
            <div className="mb-3" />
          )}

          <div>
            <FilaEspecificacion etiqueta="Condición" valor={formatearCondicion(equipo.condicion)} />
            <FilaEspecificacion etiqueta="Batería" valor={`${equipo.bateria} %`} />
            <FilaEspecificacion etiqueta="Capacidad" valor={capacidad} />
            <FilaEspecificacion etiqueta="Color" valor={equipo.color} />
            <FilaEspecificacion etiqueta="Piezas cambiadas" valor={textoPiezas} />
          </div>

          {equipo.descripcion?.trim() ? (
            <p className="mt-3.5 mb-4 whitespace-pre-line text-texto-secundario">
              {equipo.descripcion.trim()}
            </p>
          ) : (
            <div className="h-4" />
          )}

          {linkWhatsapp && (
            <a
              href={linkWhatsapp}
              target="_blank"
              rel="noopener noreferrer"
              className={clasesBoton({ variante: "whatsapp", anchoCompleto: true })}
            >
              <MessageCircle size={18} strokeWidth={1.8} aria-hidden="true" />
              <span>Consultar por WhatsApp</span>
            </a>
          )}
        </Panel>
      </div>
    </>
  );
}
