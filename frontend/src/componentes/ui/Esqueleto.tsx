import { cn } from "@/lib/cn";

export interface PropiedadesEsqueleto {
  className?: string;
}

export function Esqueleto({ className }: PropiedadesEsqueleto) {
  return <div aria-hidden="true" className={cn("esqueleto-pulso rounded-[8px]", className)} />;
}
