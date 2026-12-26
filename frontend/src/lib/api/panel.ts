import type { components } from "@/contratos/api";
import { peticionCliente } from "./cliente";

export type SesionDto = components["schemas"]["SesionDto"];
export type IniciarSesionDto = components["schemas"]["IniciarSesionDto"];
export type ActualizarCuentaDto = components["schemas"]["ActualizarCuentaDto"];
export type TiendaPanelDto = components["schemas"]["TiendaPanelDto"];
export type ActualizarTiendaDto = components["schemas"]["ActualizarTiendaDto"];
export type RestablecerColoresDto = components["schemas"]["RestablecerColoresDto"];
export type ModeloPanelDto = components["schemas"]["ModeloPanelDto"];
export type CrearModeloDto = components["schemas"]["CrearModeloDto"];
export type ActualizarModeloDto = components["schemas"]["ActualizarModeloDto"];
export type EquipoPanelDto = components["schemas"]["EquipoPanelDto"];
export type GuardarEquipoDto = components["schemas"]["GuardarEquipoDto"];
export type CambiarEstadoEquipoDto = components["schemas"]["CambiarEstadoEquipoDto"];
export type SolicitarFirmaSubidaDto = components["schemas"]["SolicitarFirmaSubidaDto"];
export type FirmaSubidaDto = components["schemas"]["FirmaSubidaDto"];
export type RegistrarFotoDto = components["schemas"]["RegistrarFotoDto"];
export type ReordenarFotosDto = components["schemas"]["ReordenarFotosDto"];
export type FotoDto = components["schemas"]["FotoDto"];
export type UsoCloudinaryDto = components["schemas"]["UsoCloudinaryDto"];

// Autenticación
export const iniciarSesion = (datos: IniciarSesionDto) =>
  peticionCliente<SesionDto>("/api/autenticacion/iniciar-sesion", {
    metodo: "POST",
    cuerpo: datos,
  });

export const cerrarSesion = () =>
  peticionCliente<void>("/api/autenticacion/cerrar-sesion", { metodo: "POST" });

export const obtenerSesion = () => peticionCliente<SesionDto>("/api/autenticacion/sesion");

// Cuenta y uso de Cloudinary
export const actualizarCuenta = (datos: ActualizarCuentaDto) =>
  peticionCliente<SesionDto>("/api/panel/cuenta", { metodo: "PUT", cuerpo: datos });

export const obtenerUsoCloudinary = () =>
  peticionCliente<UsoCloudinaryDto>("/api/panel/cloudinary/uso");

// Tienda
export const obtenerTiendaPanel = () => peticionCliente<TiendaPanelDto>("/api/panel/tienda");

export const actualizarTienda = (datos: ActualizarTiendaDto) =>
  peticionCliente<TiendaPanelDto>("/api/panel/tienda", { metodo: "PUT", cuerpo: datos });

export const restablecerColoresTienda = (datos: RestablecerColoresDto) =>
  peticionCliente<TiendaPanelDto>("/api/panel/tienda/colores/restablecer", {
    metodo: "POST",
    cuerpo: datos,
  });

// Modelos
export const obtenerModelosPanel = () => peticionCliente<ModeloPanelDto[]>("/api/panel/modelos");

export const crearModelo = (datos: CrearModeloDto) =>
  peticionCliente<ModeloPanelDto>("/api/panel/modelos", { metodo: "POST", cuerpo: datos });

export const actualizarModelo = (id: number | string, datos: ActualizarModeloDto) =>
  peticionCliente<ModeloPanelDto>(`/api/panel/modelos/${encodeURIComponent(String(id))}`, {
    metodo: "PUT",
    cuerpo: datos,
  });

export const eliminarModelo = (id: number | string) =>
  peticionCliente<void>(`/api/panel/modelos/${encodeURIComponent(String(id))}`, {
    metodo: "DELETE",
  });

// Equipos
export const obtenerEquiposPanel = () => peticionCliente<EquipoPanelDto[]>("/api/panel/equipos");

export const obtenerEquipoPanel = (id: string) =>
  peticionCliente<EquipoPanelDto>(`/api/panel/equipos/${encodeURIComponent(id)}`);

export const crearEquipo = (datos: GuardarEquipoDto) =>
  peticionCliente<EquipoPanelDto>("/api/panel/equipos", { metodo: "POST", cuerpo: datos });

export const actualizarEquipo = (id: string, datos: GuardarEquipoDto) =>
  peticionCliente<EquipoPanelDto>(`/api/panel/equipos/${encodeURIComponent(id)}`, {
    metodo: "PUT",
    cuerpo: datos,
  });

export const cambiarEstadoEquipo = (id: string, datos: CambiarEstadoEquipoDto) =>
  peticionCliente<void>(`/api/panel/equipos/${encodeURIComponent(id)}/estado`, {
    metodo: "PATCH",
    cuerpo: datos,
  });

export const eliminarEquipo = (id: string) =>
  peticionCliente<void>(`/api/panel/equipos/${encodeURIComponent(id)}`, { metodo: "DELETE" });

// Fotos
export const solicitarFirmaSubida = (datos: SolicitarFirmaSubidaDto) =>
  peticionCliente<FirmaSubidaDto>("/api/panel/fotos/firma", { metodo: "POST", cuerpo: datos });

export const registrarFotoEquipo = (equipoId: string, datos: RegistrarFotoDto) =>
  peticionCliente<FotoDto>(`/api/panel/equipos/${encodeURIComponent(equipoId)}/fotos`, {
    metodo: "POST",
    cuerpo: datos,
  });

export const reordenarFotosEquipo = (equipoId: string, datos: ReordenarFotosDto) =>
  peticionCliente<void>(`/api/panel/equipos/${encodeURIComponent(equipoId)}/fotos/orden`, {
    metodo: "PUT",
    cuerpo: datos,
  });

export const eliminarFotoEquipo = (equipoId: string, fotoId: string) =>
  peticionCliente<void>(
    `/api/panel/equipos/${encodeURIComponent(equipoId)}/fotos/${encodeURIComponent(fotoId)}`,
    { metodo: "DELETE" },
  );
