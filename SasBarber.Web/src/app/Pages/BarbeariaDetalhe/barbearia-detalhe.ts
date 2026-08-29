import { Component, computed, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { CurrencyPipe } from '@angular/common';
import { FilialService } from '../../core/services/filial.service';
import { SchedulingService } from '../../core/services/scheduling.service';
import { AuthService } from '../../core/services/auth.service';
import { AssinaturaService } from '../../core/services/assinatura.service';
import { FilialDetail } from '../../core/models/filial.model';
import { MinhaAssinatura } from '../../core/models/assinatura.model';
import { IconComponent } from '../../shared/icon/icon';
import { AuthModalComponent } from '../../shared/auth-modal/auth-modal';
import { homeRouteForRole } from '../../core/utils/home-route';

function hojeISO(): string {
  return new Date().toISOString().slice(0, 10);
}

@Component({
  selector: 'app-barbearia-detalhe',
  standalone: true,
  imports: [RouterLink, CurrencyPipe, IconComponent, AuthModalComponent],
  templateUrl: './barbearia-detalhe.html',
  styleUrl: './barbearia-detalhe.scss',
})
export class BarbeariaDetalheComponent {
  private route = inject(ActivatedRoute);
  private filialService = inject(FilialService);
  private schedulingService = inject(SchedulingService);
  private authService = inject(AuthService);
  private assinaturaService = inject(AssinaturaService);

  readonly carregando = signal(true);
  readonly erro = signal(false);
  readonly filial = signal<FilialDetail | null>(null);

  // Essa página é pública (visitante anônimo chega pelo /mapa) e também acessível
  // logado (Client vem daqui pelo menu, ver sidebar.ts "Minhas barbearias") — o "Voltar"
  // precisa refletir de onde faz sentido voltar em cada caso, não sempre pro mapa.
  readonly voltarRoute = computed(() => {
    const usuario = this.authService.currentUser();
    return usuario ? homeRouteForRole(usuario.role, usuario.filialIntegrationType) : '/mapa';
  });

  readonly servicoSelecionadoId = signal<number | null>(null);
  readonly barbeiroSelecionadoId = signal<number | null>(null);
  readonly dataSelecionada = signal(hojeISO());
  readonly horarioSelecionado = signal<string | null>(null);

  readonly horariosDisponiveis = signal<string[]>([]);
  readonly carregandoHorarios = signal(false);
  readonly erroHorarios = signal('');

  readonly mostrarAuthModal = signal(false);
  readonly confirmando = signal(false);
  readonly erroConfirmacao = signal('');
  readonly agendamentoConfirmado = signal(false);

  // Assinatura ativa do cliente logado (se tiver) — deixa cobrir o agendamento pelo
  // plano em vez de cobrar o preço cheio do serviço.
  readonly minhaAssinatura = signal<MinhaAssinatura | null>(null);
  readonly usarPlano = signal(false);

  readonly servicoSelecionado = computed(() => {
    const id = this.servicoSelecionadoId();
    return this.filial()?.services.find((s) => s.id === id) ?? null;
  });

  readonly podeEscolherHorario = computed(
    () => this.servicoSelecionadoId() !== null && this.barbeiroSelecionadoId() !== null && !!this.dataSelecionada(),
  );

  readonly podeConfirmar = computed(() => this.podeEscolherHorario() && this.horarioSelecionado() !== null);

  // null = plano ilimitado nesse ciclo; caso contrário só oferece a opção se ainda
  // sobrar cota.
  readonly planoTemCobertura = computed(() => {
    const assinatura = this.minhaAssinatura();
    return !!assinatura && (assinatura.servicosRestantes === null || assinatura.servicosRestantes > 0);
  });

  readonly precoAExibir = computed(() => {
    if (this.usarPlano() && this.planoTemCobertura()) return 0;
    return this.servicoSelecionado()?.price ?? 0;
  });

  constructor() {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.carregarFilial(id);

    if (this.authService.isAuthenticated() && this.authService.currentUser()?.role === 'Client') {
      this.carregarMinhaAssinatura();
    }
  }

  carregarFilial(id: number): void {
    this.carregando.set(true);
    this.erro.set(false);
    this.filialService.getById(id).subscribe({
      next: (f) => {
        this.filial.set(f);
        this.carregando.set(false);
        // Rastreio de visibilidade — não trava a tela se falhar (fire-and-forget).
        this.filialService.registrarEvento(id, 'Visualizacao').subscribe();
      },
      error: () => {
        this.erro.set(true);
        this.carregando.set(false);
      },
    });
  }

  registrarCliqueAgendarExterno(): void {
    const filial = this.filial();
    if (!filial) return;
    this.filialService.registrarEvento(filial.id, 'CliqueAgendarExterno').subscribe();
  }

  private carregarMinhaAssinatura(): void {
    this.assinaturaService.getMinha().subscribe({
      next: (assinatura) => {
        this.minhaAssinatura.set(assinatura);
        // Se tem plano com cota disponível, já vem marcado por padrão — o cliente
        // desmarca se preferir pagar avulso mesmo assim.
        this.usarPlano.set(!!assinatura && (assinatura.servicosRestantes === null || assinatura.servicosRestantes > 0));
      },
      error: () => this.minhaAssinatura.set(null),
    });
  }

  selecionarServico(id: number): void {
    this.servicoSelecionadoId.set(id);
    this.horarioSelecionado.set(null);
    this.buscarHorariosSeCompleto();
  }

  selecionarBarbeiro(id: number): void {
    this.barbeiroSelecionadoId.set(id);
    this.horarioSelecionado.set(null);
    this.buscarHorariosSeCompleto();
  }

  mudarData(data: string): void {
    this.dataSelecionada.set(data);
    this.horarioSelecionado.set(null);
    this.buscarHorariosSeCompleto();
  }

  private buscarHorariosSeCompleto(): void {
    if (!this.podeEscolherHorario()) return;

    const barbeiroId = this.barbeiroSelecionadoId()!;
    const servicoId = this.servicoSelecionadoId()!;
    const data = this.dataSelecionada();

    this.carregandoHorarios.set(true);
    this.erroHorarios.set('');
    this.horariosDisponiveis.set([]);

    this.schedulingService.getAvailability(barbeiroId, data, servicoId).subscribe({
      next: (slots) => {
        this.horariosDisponiveis.set(slots);
        this.carregandoHorarios.set(false);
      },
      error: (err) => {
        this.erroHorarios.set(err.error?.mensagem || 'Erro ao buscar horários disponíveis.');
        this.carregandoHorarios.set(false);
      },
    });
  }

  selecionarHorario(horario: string): void {
    this.horarioSelecionado.set(horario);
  }

  confirmarAgendamento(): void {
    if (!this.authService.isAuthenticated()) {
      this.mostrarAuthModal.set(true);
      return;
    }

    this.criarAgendamento();
  }

  aoAutenticar(): void {
    this.mostrarAuthModal.set(false);
    this.carregarMinhaAssinatura();
    this.criarAgendamento();
  }

  private criarAgendamento(): void {
    const filial = this.filial();
    if (!filial || !this.podeConfirmar()) return;

    this.confirmando.set(true);
    this.erroConfirmacao.set('');

    const usuario = this.authService.currentUser();
    const cobrirPeloPlano = this.usarPlano() && this.planoTemCobertura();

    this.schedulingService
      .create({
        startTime: `${this.dataSelecionada()}T${this.horarioSelecionado()}:00`,
        clientId: usuario?.id ?? 0,
        barberId: this.barbeiroSelecionadoId()!,
        serviceOfferId: this.servicoSelecionadoId()!,
        filialId: filial.id,
        assinaturaId: cobrirPeloPlano ? (this.minhaAssinatura()?.assinaturaId ?? undefined) : undefined,
      })
      .subscribe({
        next: () => {
          this.confirmando.set(false);
          this.agendamentoConfirmado.set(true);
        },
        error: (err) => {
          this.confirmando.set(false);
          this.erroConfirmacao.set(err.error?.mensagem || 'Erro ao confirmar o agendamento.');
        },
      });
  }
}
