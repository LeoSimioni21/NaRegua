export type IntegrationType = 'Interna' | 'Externa';

export interface FilialMapa {
  id: number;
  name: string;
  address: string;
  latitude: number;
  longitude: number;
  integrationType: IntegrationType;
}

export interface FilialServiceSummary {
  id: number;
  name: string;
  description?: string;
  price: number;
  durationInMinutes: number;
}

export interface BarberSummary {
  id: number;
  name: string;
}

export interface FilialProdutoSummary {
  id: number;
  name: string;
  description?: string;
  price: number;
  imageUrl?: string;
}

export interface FilialDetail {
  id: number;
  name: string;
  address: string;
  phone?: string;
  latitude: number;
  longitude: number;
  integrationType: IntegrationType;
  externalBookingUrl?: string;
  services: FilialServiceSummary[];
  barbers: BarberSummary[];
  produtos: FilialProdutoSummary[];
}

export interface RegistrarFilialRequest {
  filialName: string;
  address: string;
  phone?: string;
  latitude: number;
  longitude: number;
  adminName: string;
  adminEmail: string;
  // Conta do Admin nasce com senha OU com Google, nunca os dois.
  adminPassword?: string;
  googleIdToken?: string;
  // Plano do SasBarber escolhido já no cadastro (id de um PlanoSaas) — o IntegrationType
  // da Filial é derivado desse plano no backend, nunca enviado direto por aqui.
  planoSaasId: number;
  // Pagamento é cobrado já no cadastro — CardToken vem do MP.js (tokenização no
  // navegador), nunca o número do cartão.
  cardToken: string;
  bandeira: string;
  ultimosDigitos: string;
  externalBookingUrl?: string;
}

// Edição da própria barbearia (Configurações → Minha Barbearia). Não inclui
// integrationType/externalBookingUrl — isso só muda pelo fluxo de assinatura de plano
// (/plano-saas), nunca direto por aqui, senão daria pra trocar de plano sem pagar.
export interface AtualizarFilialRequest {
  name: string;
  address: string;
  phone?: string;
  latitude: number;
  longitude: number;
  isActive: boolean;
  integrationType: IntegrationType;
  externalBookingUrl?: string;
}

export interface RegistrarFilialResponse {
  filialId: number;
  filialName: string;
  adminId: number;
  adminEmail: string;
}

// Um Admin pode ser dono de várias Filiais (rede de barbearias) — usado no seletor.
export interface MinhaFilial {
  id: number;
  name: string;
  integrationType: IntegrationType;
}

// Admin já logado cadastra mais uma barbearia — mesmo fluxo de plano/pagamento do
// cadastro público, sem os campos de conta (já está autenticado).
export interface AdicionarFilialRequest {
  filialName: string;
  address: string;
  phone?: string;
  latitude: number;
  longitude: number;
  planoSaasId: number;
  cardToken: string;
  bandeira: string;
  ultimosDigitos: string;
  externalBookingUrl?: string;
}

export interface AdicionarFilialResponse {
  filialId: number;
  filialName: string;
}

export type TipoEventoFilial = 'Visualizacao' | 'CliqueAgendarExterno';

export interface SeriePonto {
  dia: string;
  quantidade: number;
}

// agendamentosPerdidosEstimados null = sem dados suficientes pra estimar ainda.
export interface PainelVisibilidade {
  integrationType: IntegrationType;
  visualizacoes30d: number;
  cliquesAgendarExterno30d: number;
  agendamentosGerados30d: number;
  serieVisualizacoes: SeriePonto[];
  mediaVisualizacoesRegiao: number;
  filiaisComPlanoCompleto: number;
  agendamentosPerdidosEstimados: number | null;
}
