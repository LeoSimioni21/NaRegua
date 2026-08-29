import { Component, DestroyRef, computed, inject, signal } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { SchedulingService } from '../../core/services/scheduling.service';
import { AuthService } from '../../core/services/auth.service';
import { DashboardAnalytics } from '../../core/models/dashboard-analytics.model';
import { DashboardHoje, PeriodoComparativo } from '../../core/models/dashboard-hoje.model';
import { StatusBadgeComponent } from '../../shared/status-badge/status-badge';
import { IconComponent } from '../../shared/icon/icon';
import { AbcChartComponent } from '../../shared/abc-chart/abc-chart';
import { MonthlyRevenueChartComponent } from '../../shared/monthly-revenue-chart/monthly-revenue-chart';
import { MonthlyRevenuePoint } from '../../core/models/monthly-revenue.model';

// Painel "Hoje" se atualiza sozinho — os números (recebido, próximo atendimento etc.)
// ficam velhos rápido ao longo do dia sem alguém dar F5.
const INTERVALO_ATUALIZACAO_MS = 5 * 60 * 1000;

function paraISO(data: Date): string {
  return data.toISOString().slice(0, 10);
}

function hojeISO(): string {
  return paraISO(new Date());
}

function diasAtrasISO(dias: number): string {
  const data = new Date();
  data.setDate(data.getDate() - dias);
  return paraISO(data);
}

const ICONE_PONTO_CRITICO: Record<string, string> = {
  PagamentoAtrasado: 'wallet',
  SemConfirmacao: 'calendar',
  CancelamentoAlto: 'trending-up',
};

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CurrencyPipe,
    DatePipe,
    FormsModule,
    RouterLink,
    StatusBadgeComponent,
    IconComponent,
    AbcChartComponent,
    MonthlyRevenueChartComponent,
  ],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss',
})
export class DashboardComponent {
  private schedulingService = inject(SchedulingService);
  private authService = inject(AuthService);
  private destroyRef = inject(DestroyRef);

  readonly currentUser = this.authService.currentUser;

  // Barbeiro vê agenda/organização, nunca quanto o dono fatura — o backend já zera/
  // remove esses campos pra esse papel; aqui a gente só esconde a UI que mostraria "0".
  readonly souBarbeiro = computed(() => this.currentUser()?.role === 'Barber');

  readonly carregando = signal(true);
  readonly atualizando = signal(false);
  readonly erro = signal(false);
  readonly hoje = signal<DashboardHoje | null>(null);
  readonly ultimaAtualizacao = signal<Date | null>(null);

  readonly periodo = signal<PeriodoComparativo>('Hoje');
  readonly opcoesPeriodo: { valor: PeriodoComparativo; label: string }[] = [
    { valor: 'Hoje', label: 'Hoje' },
    { valor: 'Semana', label: 'Semana' },
    { valor: 'Mes', label: 'Mês' },
  ];

  readonly filtroDe = signal(diasAtrasISO(29));
  readonly filtroAte = signal(hojeISO());
  readonly carregandoAnalytics = signal(true);
  readonly erroAnalytics = signal(false);
  readonly analytics = signal<DashboardAnalytics | null>(null);

  readonly carregandoFaturamentoMensal = signal(true);
  readonly faturamentoMensal = signal<MonthlyRevenuePoint[]>([]);

  // Substitui o gráfico "Presencial vs Online" da referência (esse dado não existe no
  // sistema — não tem origem de agendamento registrada) por algo real: agendamentos de
  // hoje, contados por hora, a partir da própria agendaHoje que já carregamos.
  readonly agendamentosPorHora = computed(() => {
    const itens = this.hoje()?.agendaHoje ?? [];
    if (itens.length === 0) return [];

    const contagem = new Map<number, number>();
    for (const item of itens) {
      const hora = new Date(item.startTime).getHours();
      contagem.set(hora, (contagem.get(hora) ?? 0) + 1);
    }

    const horasComDado = Array.from(contagem.keys());
    const min = Math.min(8, ...horasComDado);
    const max = Math.max(18, ...horasComDado);

    return Array.from({ length: max - min + 1 }, (_, i) => {
      const hora = min + i;
      return { hora, label: `${hora}h`, quantidade: contagem.get(hora) ?? 0 };
    });
  });

  readonly maxAgendamentosPorHora = computed(() => Math.max(1, ...this.agendamentosPorHora().map((b) => b.quantidade)));

  constructor() {
    this.carregarHoje();
    this.carregarAnalytics();
    if (!this.souBarbeiro()) {
      this.carregarFaturamentoMensal();
    }

    const intervalo = setInterval(() => this.carregarHoje(true), INTERVALO_ATUALIZACAO_MS);
    this.destroyRef.onDestroy(() => clearInterval(intervalo));
  }

  // silencioso: true quando é o auto-refresh de fundo (a cada 5min) ou o botão "Atualizar
  // agora" — nesse caso mantém os dados antigos na tela em vez de piscar "Carregando...".
  carregarHoje(silencioso = false): void {
    if (silencioso) {
      this.atualizando.set(true);
    } else {
      this.carregando.set(true);
      this.erro.set(false);
    }

    this.schedulingService.getDashboardHoje(this.periodo()).subscribe({
      next: (res) => {
        this.hoje.set(res);
        this.ultimaAtualizacao.set(new Date());
        this.carregando.set(false);
        this.atualizando.set(false);
      },
      error: () => {
        this.erro.set(true);
        this.carregando.set(false);
        this.atualizando.set(false);
      },
    });
  }

  mudarPeriodo(periodo: PeriodoComparativo): void {
    this.periodo.set(periodo);
    this.carregarHoje(true);
  }

  carregarAnalytics(): void {
    this.carregandoAnalytics.set(true);
    this.erroAnalytics.set(false);
    this.schedulingService.getDashboardAnalytics(this.filtroDe(), this.filtroAte()).subscribe({
      next: (res) => {
        this.analytics.set(res);
        this.carregandoAnalytics.set(false);
      },
      error: () => {
        this.erroAnalytics.set(true);
        this.carregandoAnalytics.set(false);
      },
    });
  }

  carregarFaturamentoMensal(): void {
    this.carregandoFaturamentoMensal.set(true);
    this.schedulingService.getMonthlyRevenue().subscribe({
      next: (res) => {
        this.faturamentoMensal.set(res);
        this.carregandoFaturamentoMensal.set(false);
      },
      // Silencioso de propósito: é um card a mais no painel, não trava o resto do
      // dashboard se o endpoint falhar — só some o card (fica sem dado pra mostrar).
      error: () => this.carregandoFaturamentoMensal.set(false),
    });
  }

  limparFiltro(): void {
    this.filtroDe.set(diasAtrasISO(29));
    this.filtroAte.set(hojeISO());
    this.carregarAnalytics();
  }

  iconePontoCritico(tipo: string): 'wallet' | 'calendar' | 'trending-up' {
    return (ICONE_PONTO_CRITICO[tipo] ?? 'calendar') as 'wallet' | 'calendar' | 'trending-up';
  }

  // "Concluído" vem direto do Status; "Agora"/"Próximo" são derivados comparando com a
  // hora atual no cliente — o backend só manda o horário bruto (StartTime/EndTime).
  statusAgenda(item: { startTime: string; endTime: string; status: string }): 'concluido' | 'cancelado' | 'agora' | 'proximo' {
    if (item.status === 'Completed') return 'concluido';
    if (item.status === 'Cancelled') return 'cancelado';
    const agora = new Date();
    if (new Date(item.startTime) <= agora && agora < new Date(item.endTime)) return 'agora';
    return 'proximo';
  }

  duracaoMinutos(item: { startTime: string; endTime: string }): number {
    return Math.round((new Date(item.endTime).getTime() - new Date(item.startTime).getTime()) / 60000);
  }

  formatarUltimaAtualizacao(): string {
    const data = this.ultimaAtualizacao();
    if (!data) return '';
    return data.toLocaleTimeString('pt-BR', { hour: '2-digit', minute: '2-digit' });
  }

  // Cancelamento subindo é ruim (aumentoEhBom=false) — as outras 3 comparações (faturamento,
  // atendimentos, clientes novos) são "quanto mais, melhor".
  corBadgePercentual(percentual: number | null, aumentoEhBom = true): 'positivo' | 'negativo' | null {
    if (percentual === null || percentual === 0) return null;
    const ehAumento = percentual > 0;
    return (aumentoEhBom ? ehAumento : !ehAumento) ? 'positivo' : 'negativo';
  }
}
