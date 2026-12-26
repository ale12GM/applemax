"use client";

import { useMemo, useRef, useState, type FormEvent } from "react";
import { usePathname } from "next/navigation";
import { X } from "lucide-react";
import type { components } from "@/contratos/api";
import { Boton, CampoFormulario, Panel, clasesControl } from "@/componentes/ui";
import {
  BATERIAS_MINIMAS,
  CAPACIDADES_OPCIONES,
  CONDICIONES_OPCIONES,
  FILTROS_VACIOS,
  RANGOS_PRECIO,
  construirQueryFiltros,
  contarFiltrosPanelActivos,
  filtrarEquiposCatalogo,
  formatearEtiquetaRangoPrecio,
  obtenerIdRangoDesdeLimites,
  obtenerLimitesDesdeIdRango,
  type FiltrosCatalogo,
} from "@/lib/catalogo";
import { formatearCapacidad, formatearCondicion, normalizarNumero } from "@/lib/formato";
import { GrillaEquipos } from "./GrillaEquipos";

export interface PropiedadesVistaBuscar {
  equipos: ReadonlyArray<components["schemas"]["TarjetaEquipoDto"]>;
  modelos: ReadonlyArray<components["schemas"]["ModeloPublicoDto"]>;
  tienda: Pick<components["schemas"]["TiendaPublicaDto"], "mostrarEnBs" | "tipoCambioBs">;
  filtrosIniciales: FiltrosCatalogo;
}

interface ChipFiltroAplicado {
  id: string;
  texto: string;
  alQuitar: () => void;
}

export function VistaBuscar({
  equipos,
  modelos,
  tienda,
  filtrosIniciales,
}: PropiedadesVistaBuscar) {
  const pathname = usePathname();
  const refInputBuscar = useRef<HTMLInputElement>(null);
  const refResumen = useRef<HTMLDivElement>(null);

  const [filtros, setFiltros] = useState<FiltrosCatalogo>(filtrosIniciales);
  const [filtrosAbiertos, setFiltrosAbiertos] = useState(true);

  const modelosOrdenados = useMemo(
    () => [...modelos].sort((a, b) => normalizarNumero(a.orden) - normalizarNumero(b.orden)),
    [modelos],
  );

  const resultados = useMemo(() => filtrarEquiposCatalogo(equipos, filtros), [equipos, filtros]);
  const cantidadPanelActivos = contarFiltrosPanelActivos(filtros);
  const idRangoSeleccionado = obtenerIdRangoDesdeLimites(filtros.precioMin, filtros.precioMax);

  const tc = tienda.tipoCambioBs === null ? 0 : normalizarNumero(tienda.tipoCambioBs);
  const mostrarNotaBs = tienda.mostrarEnBs && tc > 0;

  const sincronizarUrl = (siguientes: FiltrosCatalogo) => {
    const query = construirQueryFiltros(siguientes);
    const nuevaUrl = query ? `${pathname}?${query}` : pathname;
    if (typeof window !== "undefined") {
      window.history.replaceState(null, "", nuevaUrl);
    }
  };

  const actualizarFiltros = (cambios: Partial<FiltrosCatalogo>) => {
    const siguientes: FiltrosCatalogo = { ...filtros, ...cambios };
    setFiltros(siguientes);
    sincronizarUrl(siguientes);
  };

  const quitarTodosLosFiltros = () => {
    setFiltros(FILTROS_VACIOS);
    sincronizarUrl(FILTROS_VACIOS);
  };

  const ejecutarBusquedaYCerrar = () => {
    refInputBuscar.current?.blur();
    setFiltrosAbiertos(false);
    sincronizarUrl(filtros);
    refResumen.current?.scrollIntoView?.({ behavior: "smooth", block: "nearest" });
  };

  const manejarSubmit = (evento: FormEvent<HTMLFormElement>) => {
    evento.preventDefault();
    ejecutarBusquedaYCerrar();
  };

  const chipsActivos: ChipFiltroAplicado[] = [];
  if (filtros.q.trim()) {
    chipsActivos.push({
      id: "q",
      texto: `Texto: "${filtros.q.trim()}"`,
      alQuitar: () => actualizarFiltros({ q: "" }),
    });
  }
  if (filtros.modelo) {
    const modeloEncontrado = modelosOrdenados.find((m) => String(m.id) === String(filtros.modelo));
    chipsActivos.push({
      id: "modelo",
      texto: modeloEncontrado?.nombre ?? "Modelo seleccionado",
      alQuitar: () => actualizarFiltros({ modelo: "" }),
    });
  }
  if (filtros.capacidad) {
    chipsActivos.push({
      id: "capacidad",
      texto: formatearCapacidad(filtros.capacidad),
      alQuitar: () => actualizarFiltros({ capacidad: "" }),
    });
  }
  if (filtros.condicion) {
    chipsActivos.push({
      id: "condicion",
      texto: formatearCondicion(filtros.condicion),
      alQuitar: () => actualizarFiltros({ condicion: "" }),
    });
  }
  if (filtros.precioMin || filtros.precioMax) {
    const min = filtros.precioMin ? Number(filtros.precioMin) : null;
    const max = filtros.precioMax ? Number(filtros.precioMax) : null;
    chipsActivos.push({
      id: "precio",
      texto: formatearEtiquetaRangoPrecio(min, max, tienda),
      alQuitar: () => actualizarFiltros({ precioMin: "", precioMax: "" }),
    });
  }
  if (filtros.bateriaMin) {
    chipsActivos.push({
      id: "bateriaMin",
      texto: `Batería ${filtros.bateriaMin} %+`,
      alQuitar: () => actualizarFiltros({ bateriaMin: "" }),
    });
  }

  return (
    <>
      <Panel>
        <form role="search" onSubmit={manejarSubmit} className="flex flex-wrap items-center gap-2">
          <input
            ref={refInputBuscar}
            type="search"
            value={filtros.q}
            onChange={(evento) => actualizarFiltros({ q: evento.target.value })}
            placeholder="Buscar modelo o color (ej. iPhone 14 azul)"
            aria-label="Buscar modelo o color"
            className={clasesControl("min-w-0 flex-[1_1_200px]")}
          />
          <div className="flex flex-wrap gap-2">
            <Boton type="submit">Buscar</Boton>
            <Boton
              variante="secundario"
              aria-expanded={filtrosAbiertos}
              aria-controls="panel-filtros"
              onClick={() => setFiltrosAbiertos((previo) => !previo)}
            >
              <span>{filtrosAbiertos ? "Ocultar filtros" : "Filtros"}</span>
              {cantidadPanelActivos > 0 && (
                <span className="inline-grid h-5 min-w-5 place-items-center rounded-full bg-acento px-1.5 text-[11px] font-bold text-texto-acento">
                  {cantidadPanelActivos}
                </span>
              )}
            </Boton>
          </div>
        </form>

        {filtrosAbiertos && (
          <div id="panel-filtros" className="mt-3 grid gap-3 border-t border-borde pt-3">
            <div className="grid grid-cols-1 gap-3 min-[600px]:grid-cols-2 min-[960px]:grid-cols-3">
              <CampoFormulario id="filtro-modelo" etiqueta="Modelo">
                <select
                  id="filtro-modelo"
                  value={filtros.modelo}
                  onChange={(evento) => actualizarFiltros({ modelo: evento.target.value })}
                  className={clasesControl()}
                >
                  <option value="">Todos los modelos</option>
                  {modelosOrdenados.map((modelo) => (
                    <option key={String(modelo.id)} value={String(modelo.id)}>
                      {modelo.nombre}
                    </option>
                  ))}
                </select>
              </CampoFormulario>

              <CampoFormulario id="filtro-capacidad" etiqueta="Capacidad">
                <select
                  id="filtro-capacidad"
                  value={filtros.capacidad}
                  onChange={(evento) => actualizarFiltros({ capacidad: evento.target.value })}
                  className={clasesControl()}
                >
                  <option value="">Todas</option>
                  {CAPACIDADES_OPCIONES.map((gb) => (
                    <option key={gb} value={String(gb)}>
                      {formatearCapacidad(gb)}
                    </option>
                  ))}
                </select>
              </CampoFormulario>

              <CampoFormulario id="filtro-condicion" etiqueta="Condición">
                <select
                  id="filtro-condicion"
                  value={filtros.condicion}
                  onChange={(evento) => actualizarFiltros({ condicion: evento.target.value })}
                  className={clasesControl()}
                >
                  <option value="">Todas</option>
                  {CONDICIONES_OPCIONES.map((opcion) => (
                    <option key={opcion.valor} value={opcion.valor}>
                      {opcion.etiqueta}
                    </option>
                  ))}
                </select>
              </CampoFormulario>

              <CampoFormulario
                id="filtro-precio"
                etiqueta={`Rango de precio${mostrarNotaBs ? " (Bs.)" : " (USD)"}`}
              >
                <select
                  id="filtro-precio"
                  value={idRangoSeleccionado}
                  onChange={(evento) =>
                    actualizarFiltros(obtenerLimitesDesdeIdRango(evento.target.value))
                  }
                  className={clasesControl()}
                >
                  {RANGOS_PRECIO.map((rango) => (
                    <option key={rango.id || "todos"} value={rango.id}>
                      {formatearEtiquetaRangoPrecio(rango.min, rango.max, tienda)}
                    </option>
                  ))}
                  {idRangoSeleccionado === "__personalizado__" && (
                    <option value="__personalizado__">
                      {formatearEtiquetaRangoPrecio(
                        filtros.precioMin ? Number(filtros.precioMin) : null,
                        filtros.precioMax ? Number(filtros.precioMax) : null,
                        tienda,
                      )}
                    </option>
                  )}
                </select>
              </CampoFormulario>

              <CampoFormulario id="filtro-bateria" etiqueta="Batería mínima">
                <select
                  id="filtro-bateria"
                  value={filtros.bateriaMin}
                  onChange={(evento) => actualizarFiltros({ bateriaMin: evento.target.value })}
                  className={clasesControl()}
                >
                  {BATERIAS_MINIMAS.map((opcion) => (
                    <option key={opcion.valor || "todas"} value={opcion.valor}>
                      {opcion.etiqueta}
                    </option>
                  ))}
                </select>
              </CampoFormulario>
            </div>

            {mostrarNotaBs && (
              <p className="m-0 text-[12px] text-texto-pequeno">
                Precios referenciales convertidos con tipo de cambio 1 USD = {tc} Bs.
              </p>
            )}

            <div className="flex flex-wrap items-center gap-2">
              <Boton onClick={ejecutarBusquedaYCerrar}>Ver resultados</Boton>
              <Boton variante="secundario" onClick={quitarTodosLosFiltros}>
                Quitar filtros
              </Boton>
            </div>
          </div>
        )}
      </Panel>

      {chipsActivos.length > 0 && (
        <div aria-label="Filtros aplicados" className="mb-3 flex flex-wrap items-center gap-2">
          {chipsActivos.map((chip) => (
            <button
              key={chip.id}
              type="button"
              onClick={chip.alQuitar}
              aria-label={`Quitar filtro ${chip.texto}`}
              className="inline-flex min-h-11 items-center gap-1.5 rounded-full border border-borde bg-tarjeta px-3.5 text-[12px] font-semibold text-texto transition-colors hover:border-acento cursor-pointer"
            >
              <span>{chip.texto}</span>
              <X size={14} strokeWidth={2} aria-hidden="true" />
            </button>
          ))}
          <button
            type="button"
            onClick={quitarTodosLosFiltros}
            className="inline-flex min-h-11 items-center rounded-full border border-transparent bg-superficie-suave px-3.5 text-[12px] font-bold text-texto transition-opacity hover:opacity-85 cursor-pointer"
          >
            Quitar todos
          </button>
        </div>
      )}

      <div ref={refResumen} className="mb-3 text-[13px] text-texto-pequeno">
        {resultados.length === 1
          ? "1 equipo encontrado"
          : `${resultados.length} equipos encontrados`}
      </div>

      {equipos.length === 0 ? (
        <Panel centrado>
          <p className="m-0 text-texto-secundario">
            Por ahora no hay equipos disponibles. Vuelve pronto.
          </p>
        </Panel>
      ) : resultados.length === 0 ? (
        <Panel centrado>
          <p className="m-0 mb-3 text-texto-secundario">No hay equipos con esos filtros.</p>
          <Boton variante="secundario" onClick={quitarTodosLosFiltros}>
            Quitar filtros
          </Boton>
        </Panel>
      ) : (
        <GrillaEquipos equipos={resultados} tienda={tienda} />
      )}
    </>
  );
}
