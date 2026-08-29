export type PeriodoComparativo = 'Hoje' | 'Semana' | 'Mes';

export interface AgendaHojeItem {
  id: number;
  startTime: string;
  endTime: string;
  clientName: string;
  barberName: string;
  serviceName: string;
  status: 'Pending' | 'Confirmed' | 'Completed' | 'Cancelled';
  priceCharged: number;
}

// percentualVsAnterior vem null quando o período anterior foi zero — não dá pra calcular
// "crescimento" de uma base zero, o front trata como "sem comparação" em vez de "∞%".
export interface Comparativo {
  valor: number;
  percentualVsAnterior: number | null;
}

export interface ServicoMaisVendido {
  nome: string;
  quantidade: number;
}

export interface DashboardHoje {
  agendamentosHoje: number;
  atendidosHoje: number;
  recebidoHoje: number;
  aReceberHoje: number;
  totalClientes: number;
  agendaHoje: AgendaHojeItem[];
  proximoAtendimento: AgendaHojeItem | null;
  periodo: PeriodoComparativo;
  faturamento: Comparativo;
  atendimentos: Comparativo;
  clientesNovos: Comparativo;
  cancelamentos: Comparativo;
  servicoMaisVendido: ServicoMaisVendido | null;
}
