import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { AuthService } from '../../core/services/auth.service';
import { homeRouteForRole } from '../../core/utils/home-route';
import { IconComponent } from '../../shared/icon/icon';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule, IconComponent],
  templateUrl: './login.html',
  styleUrl: './login.scss'
})
export class LoginComponent {
  // Injeção moderna usando a função inject() do Angular
  private router = inject(Router);
  private authService = inject(AuthService);

  // Login
  loginUsuario: string = '';
  loginSenha: string = '';
  lembrarUsuario: boolean = false;
  erroLogin: string = '';
  carregando: boolean = false;
  mostrarSenhaLogin: boolean = false;
 
  // Cadastro
  mostrarCadastro: boolean = false;
  cadastroNome: string = '';
  cadastroEmail: string = '';
  cadastroCpf: string = '';
  cadastroSenha: string = '';
  cadastroConfirmaSenha: string = '';
  erroCadastro: string = '';
  sucessoCadastro: string = '';
  carregandoCadastro: boolean = false;
  mostrarSenhaCadastro: boolean = false;
  mostrarConfirmaSenha: boolean = false;
 
  // Recuperação de senha — etapas: 'email' | 'codigo' | 'sucesso'
  mostrarRecuperacao: boolean = false;
  etapaRecuperacao: 'email' | 'codigo' | 'sucesso' = 'email';
  recuperacaoEmail: string = '';
  recuperacaoCodigo: string = '';
  recuperacaoNovaSenha: string = '';
  recuperacaoConfirmaSenha: string = '';
  erroRecuperacao: string = '';
  sucessoRecuperacao: string = '';
  carregandoRecuperacao: boolean = false;
  mostrarNovaSenha: boolean = false;
  mostrarConfirmaRecuperacao: boolean = false;
 
  constructor() {
    this.loginUsuario = this.authService.getLoginSalvo();
    if (this.loginUsuario) this.lembrarUsuario = true;
  }

  entrar() {
    this.erroLogin = '';
    if (!this.loginUsuario || !this.loginSenha) {
      this.erroLogin = 'Preencha usuário e senha.';
      return;
    }
    this.carregando = true;
    this.authService.login(this.loginUsuario, this.loginSenha).subscribe({
      next: (res) => {
        this.authService.setSession(res, this.lembrarUsuario, this.loginUsuario);
        this.carregando = false;
        this.router.navigate([homeRouteForRole(res.user.role, res.user.filialIntegrationType)]);
      },
      error: (err: HttpErrorResponse) => {
        this.carregando = false;
        if (err.status === 400 && err.error?.mensagem) {
          this.erroLogin = err.error.mensagem;
        } else if (err.status === 401) {
          this.erroLogin = 'Usuário ou senha inválidos.';
        } else {
          this.erroLogin = 'Erro ao conectar. Tente novamente.';
        }
      }
    });
  }
 
  abrirCadastro() {
    this.mostrarCadastro = true;
    this.erroCadastro = '';
    this.sucessoCadastro = '';
    this.cadastroNome = '';
    this.cadastroEmail = '';
    this.cadastroCpf = '';
    this.cadastroSenha = '';
    this.cadastroConfirmaSenha = '';
  }
 
  fecharCadastro() { this.mostrarCadastro = false; }
 
  solicitarCadastro() {
    this.erroCadastro = '';
    this.sucessoCadastro = '';
 
    if (!this.cadastroNome || !this.cadastroEmail || !this.cadastroCpf || !this.cadastroSenha) {
      this.erroCadastro = 'Preencha todos os campos.'; return;
    }
    if (this.cadastroSenha !== this.cadastroConfirmaSenha) {
      this.erroCadastro = 'As senhas não coincidem.'; return;
    }
    if (this.cadastroCpf.replace(/\D/g, '').length !== 11) {
      this.erroCadastro = 'CPF inválido.'; return;
    }
 
    this.carregandoCadastro = true;
    this.authService.solicitarCadastro({
      name: this.cadastroNome,
      email: this.cadastroEmail,
      password: this.cadastroSenha,
      role: 'Client'
    }).subscribe({
      next: (res) => {
        this.carregandoCadastro = false;
        this.sucessoCadastro = res.mensagem ?? 'Cadastro solicitado com sucesso.';
        this.cadastroNome = '';
        this.cadastroEmail = '';
        this.cadastroCpf = '';
        this.cadastroSenha = '';
        this.cadastroConfirmaSenha = '';
      },
      error: (err: HttpErrorResponse) => {
        this.carregandoCadastro = false;
        this.erroCadastro = err.error?.mensagem || 'Erro ao solicitar cadastro.';
      }
    });
  }
 
  abrirRecuperacao() {
    this.mostrarRecuperacao = true;
    this.etapaRecuperacao = 'email';
    this.recuperacaoEmail = '';
    this.recuperacaoCodigo = '';
    this.recuperacaoNovaSenha = '';
    this.recuperacaoConfirmaSenha = '';
    this.erroRecuperacao = '';
    this.sucessoRecuperacao = '';
  }
 
  fecharRecuperacao() { this.mostrarRecuperacao = false; }
 
  enviarEmail() {
    this.erroRecuperacao = '';
    if (!this.recuperacaoEmail) {
      this.erroRecuperacao = 'Informe seu e-mail.'; return;
    }
    this.carregandoRecuperacao = true;
    this.authService.solicitarRecuperacao(this.recuperacaoEmail).subscribe({
      next: () => {
        this.carregandoRecuperacao = false;
        this.etapaRecuperacao = 'codigo';
      },
      error: () => {
        this.carregandoRecuperacao = false;
        this.etapaRecuperacao = 'codigo';
      }
    });
  }
 
  redefinirSenha() {
    this.erroRecuperacao = '';
    if (!this.recuperacaoCodigo) {
      this.erroRecuperacao = 'Informe o código recebido.'; return;
    }
    if (!this.recuperacaoNovaSenha) {
      this.erroRecuperacao = 'Informe a nova senha.'; return;
    }
    if (this.recuperacaoNovaSenha !== this.recuperacaoConfirmaSenha) {
      this.erroRecuperacao = 'As senhas não coincidem.'; return;
    }
 
    this.carregandoRecuperacao = true;
    this.authService.redefinirSenha({
      codigo: this.recuperacaoCodigo,
      novaSenha: this.recuperacaoNovaSenha,
      confirmaSenha: this.recuperacaoConfirmaSenha
    }).subscribe({
      next: () => {
        this.carregandoRecuperacao = false;
        this.etapaRecuperacao = 'sucesso';
      },
      error: (err: HttpErrorResponse) => {
        this.carregandoRecuperacao = false;
        this.erroRecuperacao = err.error?.mensagem || 'Código inválido ou expirado.';
      }
    });
  }
}