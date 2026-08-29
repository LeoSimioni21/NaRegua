// servicosRestantes null = plano ilimitado nesse ciclo.
export interface MinhaAssinatura {
  assinaturaId: number;
  planoNome: string;
  servicesIncludedPerCycle: number | null;
  servicosUsadosNoCiclo: number;
  servicosRestantes: number | null;
}
