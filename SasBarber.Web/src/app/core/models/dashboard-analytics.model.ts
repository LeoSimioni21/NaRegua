import { SchedulingStatus } from './scheduling.model';

export interface StatusBreakdownItem {
  status: SchedulingStatus;
  count: number;
  percentage: number;
}

export interface PaymentBreakdownItem {
  label: string;
  count: number;
  amount: number;
  percentage: number;
}

export interface ProfessionalPerformanceItem {
  barberId: number;
  barberName: string;
  demanda: number;
  entrega: number;
  cancelados: number;
  eficacia: number;
  capacidadeHoras: number;
  faturamento: number;
}

export interface CriticalPointItem {
  tipo: 'PagamentoAtrasado' | 'SemConfirmacao' | 'CancelamentoAlto';
  titulo: string;
  descricao: string;
  schedulingId?: number;
}

export type ServiceAbcClass = 'A' | 'B' | 'C';

export interface ServiceAbcItem {
  serviceOfferId: number;
  serviceName: string;
  revenue: number;
  percentageOfTotal: number;
  cumulativePercentage: number;
  classe: ServiceAbcClass;
}

export interface DashboardAnalytics {
  from: string;
  to: string;
  totalAgendamentos: number;
  statusBreakdown: StatusBreakdownItem[];
  paymentBreakdown: PaymentBreakdownItem[];
  profissionais: ProfessionalPerformanceItem[];
  pontosCriticos: CriticalPointItem[];
  curvaAbc: ServiceAbcItem[];
}
