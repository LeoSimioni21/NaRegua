export type SchedulingStatus = 'Pending' | 'Confirmed' | 'Completed' | 'Cancelled';
export type PaymentStatus = 'Unpaid' | 'Paid';
export type PaymentMethod = 'Dinheiro' | 'Cartao' | 'Pix' | 'Plano';

export interface Scheduling {
  id: number;
  startTime: string;
  endTime: string;
  clientId: number;
  clientName: string;
  barberId: number;
  barberName: string;
  serviceOfferId: number;
  serviceName: string;
  priceCharged: number;
  status: SchedulingStatus;
  notes?: string;
  paymentStatus: PaymentStatus;
  paymentMethod?: PaymentMethod;
  paidAt?: string;
  filialId?: number;
  filialName?: string;
}

export interface SchedulingRequest {
  startTime: string;
  clientId: number;
  barberId: number;
  serviceOfferId: number;
  notes?: string;
  filialId?: number;
  assinaturaId?: number;
}

// totalAgendado/totalRecebido somam TODO o período filtrado, não só a página
// atual — não recalcular a partir de `items` no frontend.
export interface SchedulingsPage {
  items: Scheduling[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalAgendado: number;
  totalRecebido: number;
}

export interface DashboardSummary {
  appointmentsToday: number;
  revenueToday: number;
  revenueMonth: number;
  pendingRevenueToday: number;
  totalClients: number;
  totalBarbers: number;
  upcoming: Scheduling[];
}
