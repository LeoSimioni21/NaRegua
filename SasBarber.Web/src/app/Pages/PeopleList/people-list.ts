import { Component, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { UserService } from '../../core/services/user.service';
import { CreateUserRequest, User, UserRole } from '../../core/models/user.model';
import { IconComponent, IconName } from '../../shared/icon/icon';
import { WorkScheduleService } from '../../core/services/work-schedule.service';
import { Folga, HorarioSemanalItem } from '../../core/models/work-schedule.model';

interface RouteConfig {
  role: UserRole;
  titulo: string;
  singular: string;
  icone: IconName;
}

function apenasDigitos(valor: string): string {
  return valor.replace(/\D/g, '');
}

const FORM_VAZIO = { name: '', email: '', password: '', cpf: '', celular: '', cep: '' };

// diaDaSemana usa o mesmo valor de Date.getDay()/DayOfWeek do .NET (0 = Domingo).
const DIAS_SEMANA = [
  { valor: 0, nome: 'Domingo' },
  { valor: 1, nome: 'Segunda' },
  { valor: 2, nome: 'Terça' },
  { valor: 3, nome: 'Quarta' },
  { valor: 4, nome: 'Quinta' },
  { valor: 5, nome: 'Sexta' },
  { valor: 6, nome: 'Sábado' },
] as const;

interface DiaGrade {
  valor: number;
  nome: string;
  atende: boolean;
  horaInicio: string; // "HH:mm", pro <input type="time">
  horaFim: string;
}

@Component({
  selector: 'app-people-list',
  standalone: true,
  imports: [FormsModule, RouterLink, DatePipe, IconComponent],
  templateUrl: './people-list.html',
  styleUrl: './people-list.scss',
})
export class PeopleListComponent {
  private userService = inject(UserService);
  private workScheduleService = inject(WorkScheduleService);
  private route = inject(ActivatedRoute);

  readonly config = this.route.snapshot.data['config'] as RouteConfig;

  // CPF/Celular/CEP só fazem sentido pro Client (são dados exigidos pra contratar um
  // plano de corte — ver comentário em User.cs). Barber é uma conta secundária da
  // barbearia, só pra logar e atender — não coleta dado pessoal sensível do dono.
  readonly ehCliente = this.config.role === 'Client';

  readonly carregando = signal(true);
  readonly erro = signal(false);
  readonly pessoas = signal<User[]>([]);

  readonly modalAberto = signal(false);
  readonly editandoId = signal<number | null>(null);
  readonly salvando = signal(false);
  readonly erroModal = signal('');

  form = { ...FORM_VAZIO };

  // Ajuste de expediente/folga — só existe pra Barber (Client não tem grade de atendimento).
  readonly horarioModalAberto = signal(false);
  readonly horarioBarbeiro = signal<User | null>(null);
  readonly carregandoHorario = signal(false);
  readonly salvandoHorario = signal(false);
  readonly erroHorario = signal('');
  readonly grade = signal<DiaGrade[]>([]);

  readonly folgas = signal<Folga[]>([]);
  readonly novaFolgaData = signal('');
  readonly novaFolgaMotivo = signal('');
  readonly salvandoFolga = signal(false);
  readonly removendoFolgaId = signal<number | null>(null);

  constructor() {
    this.carregar();
  }

  carregar(): void {
    this.carregando.set(true);
    this.erro.set(false);
    this.userService.listByRole(this.config.role).subscribe({
      next: (res) => {
        this.pessoas.set(res);
        this.carregando.set(false);
      },
      error: () => {
        this.erro.set(true);
        this.carregando.set(false);
      },
    });
  }

  abrirNovo(): void {
    this.editandoId.set(null);
    this.form = { ...FORM_VAZIO };
    this.erroModal.set('');
    this.modalAberto.set(true);
  }

  abrirEdicao(pessoa: User): void {
    this.editandoId.set(pessoa.id);
    this.form = {
      name: pessoa.name,
      email: pessoa.email,
      password: '',
      cpf: pessoa.cpf ?? '',
      celular: pessoa.celular ?? '',
      cep: pessoa.cep ?? '',
    };
    this.erroModal.set('');
    this.modalAberto.set(true);
  }

  fecharModal(): void {
    this.modalAberto.set(false);
  }

  salvar(): void {
    if (!this.form.name || !this.form.email) {
      this.erroModal.set('Preencha nome e e-mail.');
      return;
    }

    // CPF/Celular/CEP só são exigidos (e só são enviados) pro Client — pro Barber essa
    // conta é só uma credencial de acesso, sem dado pessoal sensível.
    let cpf: string | undefined;
    let celular: string | undefined;
    let cep: string | undefined;

    if (this.ehCliente) {
      cpf = apenasDigitos(this.form.cpf);
      celular = apenasDigitos(this.form.celular);
      cep = apenasDigitos(this.form.cep);

      if (cpf.length !== 11) {
        this.erroModal.set('CPF inválido — deve ter 11 dígitos.');
        return;
      }
      if (celular.length < 10 || celular.length > 11) {
        this.erroModal.set('Celular inválido — informe DDD + número.');
        return;
      }
      if (cep.length !== 8) {
        this.erroModal.set('CEP inválido — deve ter 8 dígitos.');
        return;
      }
    }

    const id = this.editandoId();
    if (!id && !this.form.password) {
      this.erroModal.set('Defina uma senha inicial.');
      return;
    }

    this.salvando.set(true);
    this.erroModal.set('');

    const request$ = id
      ? this.userService.update(id, { name: this.form.name, email: this.form.email, cpf, celular, cep })
      : this.userService.create({
          name: this.form.name,
          email: this.form.email,
          password: this.form.password,
          role: this.config.role,
          cpf,
          celular,
          cep,
        } as CreateUserRequest);

    request$.subscribe({
      next: () => {
        this.salvando.set(false);
        this.modalAberto.set(false);
        this.carregar();
      },
      error: (err) => {
        this.salvando.set(false);
        this.erroModal.set(err.error?.mensagem || `Erro ao salvar ${this.config.singular.toLowerCase()}.`);
      },
    });
  }

  excluir(pessoa: User): void {
    if (!confirm(`Remover ${this.config.singular.toLowerCase()} "${pessoa.name}"?`)) return;
    this.userService.delete(pessoa.id).subscribe({ next: () => this.carregar() });
  }

  iniciais(nome: string): string {
    const partes = nome.trim().split(/\s+/);
    const primeira = partes[0]?.[0] ?? '';
    const ultima = partes.length > 1 ? partes[partes.length - 1][0] : '';
    return (primeira + ultima).toUpperCase();
  }

  formatarCpf(cpf: string | undefined): string {
    if (!cpf) return '—';
    return cpf.replace(/(\d{3})(\d{3})(\d{3})(\d{2})/, '$1.$2.$3-$4');
  }

  formatarCelular(celular: string | undefined): string {
    if (!celular) return '—';
    return celular.length === 11
      ? celular.replace(/(\d{2})(\d{5})(\d{4})/, '($1) $2-$3')
      : celular.replace(/(\d{2})(\d{4})(\d{4})/, '($1) $2-$3');
  }

  readonly diasSemana = DIAS_SEMANA;

  abrirHorario(pessoa: User): void {
    this.horarioBarbeiro.set(pessoa);
    this.erroHorario.set('');
    this.novaFolgaData.set('');
    this.novaFolgaMotivo.set('');
    this.carregandoHorario.set(true);
    this.horarioModalAberto.set(true);

    this.workScheduleService.get(pessoa.id).subscribe({
      next: (ws) => {
        this.grade.set(this.montarGrade(ws.horarios));
        this.folgas.set(ws.folgas);
        this.carregandoHorario.set(false);
      },
      error: (err) => {
        this.erroHorario.set(err.error?.mensagem || 'Não foi possível carregar o horário.');
        this.carregandoHorario.set(false);
      },
    });
  }

  fecharHorario(): void {
    this.horarioModalAberto.set(false);
    this.horarioBarbeiro.set(null);
  }

  private montarGrade(horarios: HorarioSemanalItem[]): DiaGrade[] {
    return DIAS_SEMANA.map((dia) => {
      const existente = horarios.find((h) => h.diaDaSemana === dia.valor);
      return {
        valor: dia.valor,
        nome: dia.nome,
        atende: !!existente,
        horaInicio: existente ? existente.horaInicio.slice(0, 5) : '09:00',
        horaFim: existente ? existente.horaFim.slice(0, 5) : '18:00',
      };
    });
  }

  alternarDia(dia: DiaGrade): void {
    this.grade.update((atual) =>
      atual.map((d) => (d.valor === dia.valor ? { ...d, atende: !d.atende } : d)),
    );
  }

  atualizarHoraDia(dia: DiaGrade, campo: 'horaInicio' | 'horaFim', valor: string): void {
    this.grade.update((atual) =>
      atual.map((d) => (d.valor === dia.valor ? { ...d, [campo]: valor } : d)),
    );
  }

  salvarGrade(): void {
    const barbeiro = this.horarioBarbeiro();
    if (!barbeiro) return;

    const horarios: HorarioSemanalItem[] = this.grade()
      .filter((d) => d.atende)
      .map((d) => ({ diaDaSemana: d.valor, horaInicio: `${d.horaInicio}:00`, horaFim: `${d.horaFim}:00` }));

    for (const item of horarios) {
      if (item.horaInicio >= item.horaFim) {
        this.erroHorario.set('O horário de início precisa ser antes do horário de fim.');
        return;
      }
    }

    this.salvandoHorario.set(true);
    this.erroHorario.set('');
    this.workScheduleService.update(barbeiro.id, { horarios }).subscribe({
      next: (ws) => {
        this.grade.set(this.montarGrade(ws.horarios));
        this.salvandoHorario.set(false);
      },
      error: (err) => {
        this.salvandoHorario.set(false);
        this.erroHorario.set(err.error?.mensagem || 'Erro ao salvar horário.');
      },
    });
  }

  adicionarFolga(): void {
    const barbeiro = this.horarioBarbeiro();
    if (!barbeiro || !this.novaFolgaData()) return;

    this.salvandoFolga.set(true);
    this.erroHorario.set('');
    this.workScheduleService
      .addFolga(barbeiro.id, { data: this.novaFolgaData(), motivo: this.novaFolgaMotivo() || undefined })
      .subscribe({
        next: (folga) => {
          this.folgas.update((atuais) => [...atuais, folga].sort((a, b) => a.data.localeCompare(b.data)));
          this.novaFolgaData.set('');
          this.novaFolgaMotivo.set('');
          this.salvandoFolga.set(false);
        },
        error: (err) => {
          this.salvandoFolga.set(false);
          this.erroHorario.set(err.error?.mensagem || 'Erro ao lançar folga.');
        },
      });
  }

  removerFolga(folga: Folga): void {
    const barbeiro = this.horarioBarbeiro();
    if (!barbeiro) return;
    if (!confirm(`Remover a folga de ${this.formatarDataFolga(folga.data)}?`)) return;

    this.removendoFolgaId.set(folga.id);
    this.workScheduleService.removeFolga(barbeiro.id, folga.id).subscribe({
      next: () => {
        this.folgas.update((atuais) => atuais.filter((f) => f.id !== folga.id));
        this.removendoFolgaId.set(null);
      },
      error: () => {
        this.removendoFolgaId.set(null);
      },
    });
  }

  formatarDataFolga(data: string): string {
    return new Date(data).toLocaleDateString('pt-BR', { timeZone: 'UTC' });
  }
}
