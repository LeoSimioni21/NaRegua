import { Component, ElementRef, EventEmitter, Input, Output, effect, inject, signal, viewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../core/services/auth.service';
import { UserService } from '../../core/services/user.service';
import { IconComponent } from '../icon/icon';
import { UserRole } from '../../core/models/user.model';
import { environment } from '../../../environments/environment';

type Modo = 'entrar' | 'cadastrar' | 'recuperar' | 'completarCpf';
type EtapaRecuperacao = 'email' | 'codigo' | 'sucesso';

declare const google: any;

@Component({
  selector: 'app-auth-modal',
  standalone: true,
  imports: [FormsModule, IconComponent],
  templateUrl: './auth-modal.html',
  styleUrl: './auth-modal.scss',
})
export class AuthModalComponent {
  private authService = inject(AuthService);
  private userService = inject(UserService);

  // Barbeiro/Admin nunca se autocadastra por aqui (nasce via Admin ou "Cadastrar
  // barbearia") — quem abre o modal como barbeiro só vê "Entrar"/"Esqueci minha senha".
  @Input() permiteCadastro = true;
  @Input() set modoInicial(valor: Modo) {
    this.modo.set(valor);
  }

  // Quando definido, a conta que logar precisa ter um desses papéis — senão é
  // deslogada na hora e mostra erro, em vez de simplesmente redirecionar pra tela
  // de outro papel (ex: clicou "Sou Cliente" mas digitou login de Barbeiro).
  @Input() papeisPermitidos: UserRole[] | null = null;

  // Quando preenchido, mostra um link pra fugir do login (ex: "Sou Cliente" pode só
  // olhar as barbearias sem conta) — separado do X, que só fecha o modal.
  @Input() textoContinuarSemLogin: string | null = null;

  @Output() fechar = new EventEmitter<void>();
  @Output() autenticado = new EventEmitter<void>();
  @Output() continuarSemLogin = new EventEmitter<void>();

  readonly googleBtnEl = viewChild<ElementRef<HTMLDivElement>>('googleBtn');
  readonly googleDisponivel = signal(false);

  readonly modo = signal<Modo>('entrar');
  readonly carregando = signal(false);
  readonly erro = signal('');

  loginEmail = '';
  loginSenha = '';

  cadastroNome = '';
  cadastroEmail = '';
  cadastroCpf = '';
  cadastroSenha = '';
  cadastroConfirmaSenha = '';

  completarCpfValor = '';

  readonly etapaRecuperacao = signal<EtapaRecuperacao>('email');
  recuperacaoEmail = '';
  recuperacaoCodigo = '';
  recuperacaoNovaSenha = '';
  recuperacaoConfirmaSenha = '';

  constructor() {
    // O <div #googleBtn> é destruído/recriado toda vez que o modo muda (ex: vai pra
    // "recuperar senha" e volta) — reagir ao próprio viewChild (signal) garante que o
    // botão do Google é redesenhado sempre que o container reaparece no DOM.
    effect(() => {
      if (this.googleBtnEl()) {
        this.inicializarGoogle();
      }
    });
  }

  private inicializarGoogle(): void {
    const clientId = environment.googleClientId;
    const el = this.googleBtnEl()?.nativeElement;

    if (!clientId || !el || typeof google === 'undefined') {
      return;
    }

    google.accounts.id.initialize({
      client_id: clientId,
      callback: (resposta: { credential: string }) => this.aoReceberCredencialGoogle(resposta.credential),
    });

    google.accounts.id.renderButton(el, {
      theme: 'outline',
      size: 'large',
      width: 300,
      text: 'continue_with',
    });

    this.googleDisponivel.set(true);
  }

  private aoReceberCredencialGoogle(idToken: string): void {
    this.carregando.set(true);
    this.erro.set('');
    this.authService.loginComGoogle(idToken).subscribe({
      next: (res) => this.validarPapelEEmitir(res.user),
      error: () => {
        this.carregando.set(false);
        this.erro.set('Erro ao entrar com Google. Tente novamente.');
      },
    });
  }

  mudarModo(modo: Modo): void {
    this.modo.set(modo);
    this.erro.set('');
    if (modo === 'recuperar') {
      this.etapaRecuperacao.set('email');
    }
  }

  entrar(): void {
    if (!this.loginEmail || !this.loginSenha) {
      this.erro.set('Preencha e-mail e senha.');
      return;
    }

    this.carregando.set(true);
    this.erro.set('');
    this.authService.login(this.loginEmail, this.loginSenha).subscribe({
      next: (res) => this.validarPapelEEmitir(res.user),
      error: (err) => {
        this.carregando.set(false);
        this.erro.set(err.status === 401 ? 'E-mail ou senha inválidos.' : 'Erro ao entrar. Tente novamente.');
      },
    });
  }

  // Confere se a conta que acabou de logar tem um papel permitido aqui (senão desloga
  // e mostra erro, nunca deixa passar pra tela errada). Se for Cliente sem CPF (típico
  // de quem entrou pela primeira vez via Google, que não manda CPF), pede antes de
  // liberar — CPF é usado pra planos/pagamento mais adiante.
  private validarPapelEEmitir(usuario: { role: UserRole; cpf?: string }): void {
    if (this.papeisPermitidos && !this.papeisPermitidos.includes(usuario.role)) {
      this.authService.logout();
      this.carregando.set(false);
      this.erro.set(
        this.papeisPermitidos.includes('Client')
          ? 'Essa conta não é de cliente. Se você é profissional, escolha "Sou Barbeiro".'
          : 'Essa conta não é de barbeiro/administrador. Se você é cliente, escolha "Sou Cliente".',
      );
      return;
    }

    this.carregando.set(false);

    if (usuario.role === 'Client' && !usuario.cpf) {
      this.erro.set('');
      this.modo.set('completarCpf');
      return;
    }

    this.autenticado.emit();
  }

  salvarCpfEContinuar(): void {
    const cpfDigitos = this.completarCpfValor.replace(/\D/g, '');
    if (cpfDigitos.length !== 11) {
      this.erro.set('CPF inválido — informe os 11 dígitos.');
      return;
    }

    const usuario = this.authService.currentUser();
    if (!usuario) {
      this.erro.set('Sua sessão expirou — tente entrar de novo.');
      this.mudarModo('entrar');
      return;
    }

    this.carregando.set(true);
    this.erro.set('');
    this.userService.update(usuario.id, { name: usuario.name, email: usuario.email, cpf: cpfDigitos }).subscribe({
      next: () => {
        this.authService.atualizarUsuarioAtual({ cpf: cpfDigitos });
        this.carregando.set(false);
        this.autenticado.emit();
      },
      error: (err) => {
        this.carregando.set(false);
        this.erro.set(err.error?.mensagem || 'Erro ao salvar CPF.');
      },
    });
  }

  criarConta(): void {
    const cpfDigitos = this.cadastroCpf.replace(/\D/g, '');

    if (!this.cadastroNome || !this.cadastroEmail || !this.cadastroSenha) {
      this.erro.set('Preencha todos os campos.');
      return;
    }

    if (this.cadastroSenha !== this.cadastroConfirmaSenha) {
      this.erro.set('As senhas não coincidem.');
      return;
    }

    if (cpfDigitos.length !== 11) {
      this.erro.set('CPF inválido — informe os 11 dígitos.');
      return;
    }

    this.carregando.set(true);
    this.erro.set('');

    this.authService
      .solicitarCadastro({
        name: this.cadastroNome,
        email: this.cadastroEmail,
        password: this.cadastroSenha,
        role: 'Client',
        cpf: cpfDigitos,
      })
      .subscribe({
        next: () => {
          // Cadastro não devolve token — loga em seguida com as credenciais recém-criadas.
          this.authService.login(this.cadastroEmail, this.cadastroSenha).subscribe({
            next: (res) => this.validarPapelEEmitir(res.user),
            error: () => {
              this.carregando.set(false);
              this.erro.set('Conta criada, mas não foi possível entrar automaticamente. Tente fazer login.');
              this.mudarModo('entrar');
            },
          });
        },
        error: (err) => {
          this.carregando.set(false);
          const mensagem: string = err.error?.mensagem || 'Erro ao criar conta.';

          if (mensagem.toLowerCase().includes('já cadastrado')) {
            this.erro.set(`${mensagem} Clique em "Já tenho conta" pra entrar com ela.`);
          } else {
            this.erro.set(mensagem);
          }
        },
      });
  }

  enviarEmailRecuperacao(): void {
    if (!this.recuperacaoEmail) {
      this.erro.set('Informe seu e-mail.');
      return;
    }

    this.carregando.set(true);
    this.erro.set('');
    this.authService.solicitarRecuperacao(this.recuperacaoEmail).subscribe({
      next: () => {
        this.carregando.set(false);
        this.etapaRecuperacao.set('codigo');
      },
      error: () => {
        // Não confirma se o e-mail existe ou não — segue o fluxo do mesmo jeito.
        this.carregando.set(false);
        this.etapaRecuperacao.set('codigo');
      },
    });
  }

  redefinirSenha(): void {
    if (!this.recuperacaoCodigo) {
      this.erro.set('Informe o código recebido.');
      return;
    }

    if (!this.recuperacaoNovaSenha) {
      this.erro.set('Informe a nova senha.');
      return;
    }

    if (this.recuperacaoNovaSenha !== this.recuperacaoConfirmaSenha) {
      this.erro.set('As senhas não coincidem.');
      return;
    }

    this.carregando.set(true);
    this.erro.set('');
    this.authService
      .redefinirSenha({
        codigo: this.recuperacaoCodigo,
        novaSenha: this.recuperacaoNovaSenha,
        confirmaSenha: this.recuperacaoConfirmaSenha,
      })
      .subscribe({
        next: () => {
          this.carregando.set(false);
          this.etapaRecuperacao.set('sucesso');
        },
        error: (err) => {
          this.carregando.set(false);
          this.erro.set(err.error?.mensagem || 'Código inválido ou expirado.');
        },
      });
  }
}
