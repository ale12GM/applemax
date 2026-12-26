import { NextResponse, type NextRequest } from "next/server";

export const NOMBRE_COOKIE_SESION = "manzana_sesion";
const RUTA_INICIAR_SESION = "/panel/iniciar-sesion";

export function proxy(solicitud: NextRequest) {
  const { pathname } = solicitud.nextUrl;

  if (pathname === RUTA_INICIAR_SESION) {
    return NextResponse.next();
  }

  const cookieSesion = solicitud.cookies.get(NOMBRE_COOKIE_SESION)?.value;
  if (!cookieSesion) {
    const urlDestino = new URL(RUTA_INICIAR_SESION, solicitud.url);
    return NextResponse.redirect(urlDestino);
  }

  return NextResponse.next();
}

export const config = {
  matcher: ["/panel", "/panel/:path*"],
};
