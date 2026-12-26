import type { Metadata } from "next";
import Image from "next/image";
import { MessageCircle } from "lucide-react";
import { Panel, clasesBoton } from "@/componentes/ui";
import { obtenerTiendaPublicaSegura } from "@/lib/api/publico";
import { urlCloudinary } from "@/lib/cloudinary";
import { obtenerIniciales } from "@/lib/formato";
import { armarLinkWhatsappTienda, limpiarTelefonoWhatsapp } from "@/lib/whatsapp";

export const revalidate = 60;

export const metadata: Metadata = {
  title: "Tienda",
  description: "Información de contacto y atención de la tienda.",
};

export default async function PaginaTienda() {
  const tienda = await obtenerTiendaPublicaSegura();
  const iniciales = obtenerIniciales(tienda.nombre);
  const urlLogo = tienda.logoPublicId ? urlCloudinary(tienda.logoPublicId, "logo") : "";
  const telefonoLimpio = limpiarTelefonoWhatsapp(tienda.whatsapp);
  const whatsappFormateado = telefonoLimpio ? `+${telefonoLimpio}` : "No configurado";
  const linkWhatsapp = armarLinkWhatsappTienda(tienda);

  return (
    <Panel centrado className="mt-2 px-5 py-7">
      <div className="mx-auto mb-3 grid h-[72px] w-[72px] place-items-center overflow-hidden rounded-[var(--radio-logo)] bg-superficie-suave text-[24px] font-bold text-texto">
        {urlLogo && tienda.logoPublicId ? (
          <Image
            src={tienda.logoPublicId}
            alt={`Logo de ${tienda.nombre}`}
            width={144}
            height={144}
            className="h-full w-full object-cover"
          />
        ) : (
          <span aria-hidden="true">{iniciales}</span>
        )}
      </div>

      <h1 className="m-0 mb-2 text-[22px] font-bold text-texto">{tienda.nombre}</h1>

      {tienda.descripcion?.trim() && (
        <p className="mx-auto mt-0 mb-4 max-w-[400px] whitespace-pre-line text-texto-secundario">
          {tienda.descripcion.trim()}
        </p>
      )}

      <p className={linkWhatsapp ? "mt-0 mb-[18px] text-texto" : "m-0 text-texto"}>
        WhatsApp: <strong>{whatsappFormateado}</strong>
      </p>

      {linkWhatsapp && (
        <a
          href={linkWhatsapp}
          target="_blank"
          rel="noopener noreferrer"
          className={clasesBoton({ variante: "whatsapp" })}
        >
          <MessageCircle size={18} strokeWidth={1.8} aria-hidden="true" />
          <span>Escribir por WhatsApp</span>
        </a>
      )}
    </Panel>
  );
}
