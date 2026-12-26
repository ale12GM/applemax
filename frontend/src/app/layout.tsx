import type { Metadata, Viewport } from "next";
import { Inter } from "next/font/google";
import type { ReactNode } from "react";
import { obtenerTiendaPublicaSegura } from "@/lib/api/publico";
import { generarEstilosTema } from "@/lib/colores";
import { obtenerUrlSitio } from "@/lib/sitio";
import { generarScriptTema } from "@/lib/tema";
import "@/estilos/globals.css";

const inter = Inter({
  subsets: ["latin"],
  weight: ["400", "600", "700"],
  variable: "--font-inter",
  display: "swap",
});

export const viewport: Viewport = {
  width: "device-width",
  initialScale: 1,
  viewportFit: "cover",
};

export async function generateMetadata(): Promise<Metadata> {
  const tienda = await obtenerTiendaPublicaSegura();
  return {
    metadataBase: new URL(obtenerUrlSitio()),
    title: {
      default: tienda.nombre,
      template: `%s · ${tienda.nombre}`,
    },
    description: tienda.descripcion ?? "iPhone nuevos y usados con el estado real de cada equipo.",
  };
}

export default async function RootLayout({ children }: { children: ReactNode }) {
  const tienda = await obtenerTiendaPublicaSegura();
  const cssTema = generarEstilosTema(tienda.colores);
  const scriptTema = generarScriptTema(tienda.temaPredeterminado);

  return (
    <html lang="es" className={inter.variable} suppressHydrationWarning>
      <head>
        <style id="tema-tienda-estilos" dangerouslySetInnerHTML={{ __html: cssTema }} />
        <script dangerouslySetInnerHTML={{ __html: scriptTema }} />
      </head>
      <body className="min-h-screen bg-fondo text-texto">{children}</body>
    </html>
  );
}
