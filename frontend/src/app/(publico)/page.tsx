import { Etiqueta, Panel } from "@/componentes/ui";

export default function PaginaInicio() {
  return (
    <Panel centrado className="mt-6">
      <div className="mb-3 flex justify-center">
        <Etiqueta>Base del frontend lista</Etiqueta>
      </div>
      <h1 className="m-0 mb-2 text-[22px] font-bold text-texto">Manzana Shop</h1>
      <p className="m-0 text-[14px] text-texto-pequeno">
        Sistema visual, contratos OpenAPI, utilidades y componentes base configurados. El catálogo
        público se implementará en la Parte 2.
      </p>
    </Panel>
  );
}
