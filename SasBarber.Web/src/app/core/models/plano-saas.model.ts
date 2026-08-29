import { IntegrationType } from './filial.model';

// Plano de ASSINATURA DA BARBEARIA COM O SASBARBER (Completo/Básico) — não confundir com o
// plano de corte que o Cliente final assina numa barbearia (esse fica em outro model).
export interface PlanoSaas {
  id: number;
  nome: string;
  descricao: string | null;
  price: number;
  billingCycle: string;
  integrationType: IntegrationType;
}

export type StatusAssinaturaSaas = 'PendingPayment' | 'Active' | 'PastDue' | 'Cancelled';

export interface AssinaturaFilial {
  id: number;
  status: StatusAssinaturaSaas;
  plano: PlanoSaas;
  startDate: string;
  nextBillingDate: string | null;
  cancelledAt: string | null;
}

// CardToken/Bandeira/UltimosDigitos vêm da tokenização no navegador via MP.js — nunca o
// número do cartão trafega pro nosso backend.
export interface AssinarPlanoRequest {
  planoSaasId: number;
  cardToken: string;
  bandeira: string;
  ultimosDigitos: string;
}
