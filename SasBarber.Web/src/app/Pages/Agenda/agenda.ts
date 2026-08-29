import { Component, computed, inject, signal } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { SchedulingService } from '../../core/services/scheduling.service';
import { UserService } from '../../core/services/user.service';
import { ServiceOfferService } from '../../core/services/service-offer.service';
import { PaymentMethod, Scheduling, SchedulingStatus } from '../../core/models/scheduling.model';
import { User } from '../../core/models/user.model';
import { ServiceOffer } from '../../core/models/service-offer.model';
import { StatusBadgeComponent } from '../../shared/status-badge/status-badge';
import { IconComponent } from '../../shared/icon/icon';

const PAGE_SIZE = 10;

function hojeISO(): string {
  return new Date().toISOString().slice(0, 10);
}

@Component({
  selector: 'app-agenda',
  standalone: true,
  imports: [FormsModule, RouterLink, CurrencyPipe, DatePipe, StatusBadgeComponent, IconComponent],
  templateUrl: './agenda.html',
  styleUrl: './agenda.scss',
})
export class AgendaComponent {
  private schedulingService = inject(SchedulingService);
  private userService = inject(UserService);
  private serviceOfferService = inject(ServiceOfferService);

  readonly carregando = signal(true);
  readonly erro = signal(false);
  readonly agendamentos = signal<Scheduling[]>([]);

  readonly barbeiros = signal<User[]>([]);
  readonly clientes = signal<User[]>([]);
  readonly servicos = signal<ServiceOffer[]>([]);

  readonly filtroDataDe = signal(hojeISO());
  readonly filtroDataAte = signal(hojeISO());
  readonly filtroBarbeiro = signal<number | null>(null);
  readonly filtroStatus = signal<SchedulingStatus | null>(null);

  readonly paginaAtual = signal(1);
  readonly totalRegistros = signal(0);
  readonly totalAgendado = signal(0);
  readonly totalRecebido = signal(0);
  readonly totalPaginas = computed(() => Math.max(1, Math.ceil(this.totalRegistros() / PAGE_SIZE)));

  readonly modalAberto = signal(false);
  readonly salvando = signal(false);
  readonly erroModal = signal('');

  // Os horários exibidos vêm sempre de /schedulings/availability — o mesmo endpoint que a
  // página pública de agendamento usa. Antes esse modal tinha um <input type="time"> livre,
  // então o admin só descobria que o horário era inválido (fora do expediente, folga, já
  // ocupado) depois de tentar salvar; a API só valida no fim, não é ela que erra aqui.
  readonly horariosDisponiveis = signal<string[]>([]);
  readonly carregandoHorarios = signal(false);

  novoAgendamento = {
    clientId: null as number | null,
    barberId: null as number | null,
    serviceOfferId: null as number | null,
    data: hojeISO(),
    hora: '',
    notes: '',
  };

  readonly statusOptions: SchedulingStatus[] = ['Pending', 'Confirmed', 'Completed', 'Cancelled'];
  readonly metodosPagamento: PaymentMethod[] = ['Dinheiro', 'Cartao', 'Pix'];

  readonly agendamentoPagamento = signal<Scheduling | null>(null);
  readonly metodoSelecionado = signal<PaymentMethod>('Dinheiro');
  readonly salvandoPagamento = signal(false);
  readonly erroPagamento = signal('');

  constructor() {
    this.carregarApoio();
    this.carregarAgendamentos();
  }

  carregarApoio(): void {
    this.userService.listByRole('Barber').subscribe({ next: (v) => this.barbeiros.set(v), error: () => {} });
    this.userService.listByRole('Client').subscribe({ next: (v) => this.clientes.set(v), error: () => {} });
    this.serviceOfferService.list().subscribe({ next: (v) => this.servicos.set(v), error: () => {} });
  }

  aplicarFiltros(): void {
    this.paginaAtual.set(1);
    this.carregarAgendamentos();
  }

  carregarAgendamentos(): void {
    this.carregando.set(true);
    this.erro.set(false);
    this.schedulingService
      .list({
        dateFrom: this.filtroDataDe() || undefined,
        dateTo: this.filtroDataAte() || undefined,
        barberId: this.filtroBarbeiro() ?? undefined,
        status: this.filtroStatus() ?? undefined,
        page: this.paginaAtual(),
        pageSize: PAGE_SIZE,
      })
      .subscribe({
        next: (res) => {
          this.agendamentos.set(res.items);
          this.totalRegistros.set(res.totalCount);
          this.totalAgendado.set(res.totalAgendado);
          this.totalRecebido.set(res.totalRecebido);
          this.carregando.set(false);
        },
        error: () => {
          this.erro.set(true);
          this.carregando.set(false);
        },
      });
  }

  irParaPagina(pagina: number): void {
    if (pagina < 1 || pagina > this.totalPaginas() || pagina === this.paginaAtual()) return;
    this.paginaAtual.set(pagina);
    this.carregarAgendamentos();
  }

  abrirModal(): void {
    this.erroModal.set('');
    this.horariosDisponiveis.set([]);
    this.novoAgendamento = {
      clientId: null,
      barberId: null,
      serviceOfferId: null,
      data: this.filtroDataDe() || hojeISO(),
      hora: '',
      notes: '',
    };
    this.modalAberto.set(true);
  }

  fecharModal(): void {
    this.modalAberto.set(false);
  }

  // Disparado quando profissional, serviço ou data mudam no modal — qualquer um desses
  // muda o conjunto de horários válidos, então o horário já escolhido perde a validade.
  aoMudarDisponibilidade(): void {
    this.novoAgendamento.hora = '';
    this.buscarHorariosDisponiveis();
  }

  private buscarHorariosDisponiveis(): void {
    const { barberId, serviceOfferId, data } = this.novoAgendamento;
    if (!barberId || !serviceOfferId || !data) {
      this.horariosDisponiveis.set([]);
      return;
    }

    this.carregandoHorarios.set(true);
    this.schedulingService.getAvailability(barberId, data, serviceOfferId).subscribe({
      next: (slots) => {
        this.horariosDisponiveis.set(slots);
        this.carregandoHorarios.set(false);
      },
      error: () => {
        this.horariosDisponiveis.set([]);
        this.carregandoHorarios.set(false);
      },
    });
  }

  salvarAgendamento(): void {
    const n = this.novoAgendamento;
    if (!n.clientId || !n.barberId || !n.serviceOfferId || !n.data || !n.hora) {
      this.erroModal.set('Preencha todos os campos.');
      return;
    }

    this.salvando.set(true);
    this.erroModal.set('');
    this.schedulingService
      .create({
        clientId: n.clientId,
        barberId: n.barberId,
        serviceOfferId: n.serviceOfferId,
        startTime: `${n.data}T${n.hora}:00`,
        notes: n.notes || undefined,
      })
      .subscribe({
        next: () => {
          this.salvando.set(false);
          this.modalAberto.set(false);
          this.carregarAgendamentos();
        },
        error: (err) => {
          this.salvando.set(false);
          this.erroModal.set(err.error?.mensagem || 'Erro ao criar agendamento.');
        },
      });
  }

  mudarStatus(item: Scheduling, status: SchedulingStatus): void {
    this.schedulingService.updateStatus(item.id, status).subscribe({
      next: () => this.carregarAgendamentos(),
    });
  }

  excluir(item: Scheduling): void {
    if (!confirm(`Excluir o agendamento de ${item.clientName}?`)) return;
    this.schedulingService.delete(item.id).subscribe({
      next: () => this.carregarAgendamentos(),
    });
  }

  abrirPagamento(item: Scheduling): void {
    this.agendamentoPagamento.set(item);
    this.metodoSelecionado.set('Dinheiro');
    this.erroPagamento.set('');
  }

  fecharPagamento(): void {
    this.agendamentoPagamento.set(null);
  }

  confirmarPagamento(): void {
    const item = this.agendamentoPagamento();
    if (!item) return;

    this.salvandoPagamento.set(true);
    this.erroPagamento.set('');
    this.schedulingService.registerPayment(item.id, this.metodoSelecionado()).subscribe({
      next: () => {
        this.salvandoPagamento.set(false);
        this.agendamentoPagamento.set(null);
        this.carregarAgendamentos();
      },
      error: (err) => {
        this.salvandoPagamento.set(false);
        this.erroPagamento.set(err.error?.mensagem || 'Erro ao registrar pagamento.');
      },
    });
  }
}
