import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { AuthService } from '../../core/services/auth.service';
import { ThemeService } from '../../core/services/theme.service';
import { environment } from '../../../environments/environment';
import { homeRouteForRole } from '../../core/utils/home-route';
import { IconComponent } from '../../shared/icon/icon';

@Component({
  selector: 'app-configuracoes',
  standalone: true,
  imports: [FormsModule, RouterLink, IconComponent],
  templateUrl: './configuracoes.html',
  styleUrl: './configuracoes.scss',
})
export class ConfiguracoesComponent {
  private authService = inject(AuthService);
  private http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;
  protected readonly themeService = inject(ThemeService);

  readonly currentUser = this.authService.currentUser;

  // Configurações é compartilhada entre todos os papéis — "Voltar" precisa ir pra
  // home de cada um (painel do Admin/Barber, ou Meus Agendamentos do Client).
  get voltarRoute(): string {
    return homeRouteForRole(this.currentUser()?.role, this.currentUser()?.filialIntegrationType);
  }

  onToggleTheme(event: Event): void {
    const ativo = (event.target as HTMLInputElement).checked;
    this.themeService.setDark(ativo);
  }

  // Cards com mais campo viram popup — mantém todo card da grade do mesmo tamanho
  // (título + descrição + um botão), em vez de esticar a página com formulário inline.
  readonly modalDadosAberto = signal(false);
  readonly modalSenhaAberto = signal(false);

  abrirModalSenha(): void {
    this.senhaAtual = '';
    this.novaSenha = '';
    this.confirmaSenha = '';
    this.erroSenha.set('');
    this.sucessoSenha.set('');
    this.modalSenhaAberto.set(true);
  }

  senhaAtual = '';
  novaSenha = '';
  confirmaSenha = '';
  readonly salvandoSenha = signal(false);
  readonly erroSenha = signal('');
  readonly sucessoSenha = signal('');

  alterarSenha(): void {
    this.erroSenha.set('');
    this.sucessoSenha.set('');

    if (!this.senhaAtual || !this.novaSenha) {
      this.erroSenha.set('Preencha a senha atual e a nova senha.');
      return;
    }
    if (this.novaSenha !== this.confirmaSenha) {
      this.erroSenha.set('As senhas não coincidem.');
      return;
    }

    this.salvandoSenha.set(true);
    this.http
      .put(`${this.apiUrl}/user/${this.currentUser()?.id}/senha`, {
        senhaAtual: this.senhaAtual,
        novaSenha: this.novaSenha,
      })
      .subscribe({
        next: () => {
          this.salvandoSenha.set(false);
          this.sucessoSenha.set('Senha alterada com sucesso.');
          this.senhaAtual = '';
          this.novaSenha = '';
          this.confirmaSenha = '';
        },
        error: (err) => {
          this.salvandoSenha.set(false);
          this.erroSenha.set(err.error?.mensagem || 'Erro ao alterar senha.');
        },
      });
  }
}
