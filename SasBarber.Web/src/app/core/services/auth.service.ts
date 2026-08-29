import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { LoginResponse, SessionUser } from '../models/auth.model';
import { CreateUserRequest } from '../models/user.model';

const TOKEN_KEY = 'sasbarber_token';
const USER_KEY = 'sasbarber_user';
const REMEMBER_KEY = 'sasbarber_login_salvo';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  private readonly currentUserSignal = signal<SessionUser | null>(this.readStoredUser());
  readonly currentUser = this.currentUserSignal.asReadonly();
  readonly isAuthenticated = computed(() => this.currentUserSignal() !== null);

  getLoginSalvo(): string {
    return localStorage.getItem(REMEMBER_KEY) || '';
  }

  login(email: string, password: string): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>(`${this.apiUrl}/auth/login`, { email, password })
      .pipe(tap((res) => this.setSession(res)));
  }

  // idToken vem do Google Identity Services no frontend — o backend revalida a
  // assinatura antes de confiar em qualquer dado. Cria a conta (Client) no primeiro
  // acesso, se ainda não existir.
  loginComGoogle(idToken: string): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>(`${this.apiUrl}/auth/google`, { idToken })
      .pipe(tap((res) => this.setSession(res)));
  }

  solicitarCadastro(dados: CreateUserRequest): Observable<{ mensagem: string }> {
    return this.http.post<{ mensagem: string }>(`${this.apiUrl}/user`, dados);
  }

  solicitarRecuperacao(email: string): Observable<{ mensagem: string }> {
    return this.http.post<{ mensagem: string }>(`${this.apiUrl}/auth/forgot-password`, { email });
  }

  redefinirSenha(dados: {
    codigo: string;
    novaSenha: string;
    confirmaSenha: string;
  }): Observable<{ mensagem: string }> {
    return this.http.post<{ mensagem: string }>(`${this.apiUrl}/auth/reset-password`, {
      code: dados.codigo,
      newPassword: dados.novaSenha,
    });
  }

  setSession(res: LoginResponse, lembrar = false, loginDigitado = ''): void {
    localStorage.setItem(TOKEN_KEY, res.token);
    localStorage.setItem(USER_KEY, JSON.stringify(res.user));
    this.currentUserSignal.set(res.user);

    if (lembrar) {
      localStorage.setItem(REMEMBER_KEY, loginDigitado || res.user.email);
    } else {
      localStorage.removeItem(REMEMBER_KEY);
    }
  }

  // Atualiza campos do usuário logado (ex: CPF preenchido depois do login social)
  // sem precisar de um novo login — mantém localStorage e o signal em sincronia.
  atualizarUsuarioAtual(patch: Partial<SessionUser>): void {
    const atual = this.currentUserSignal();
    if (!atual) return;

    const atualizado = { ...atual, ...patch };
    localStorage.setItem(USER_KEY, JSON.stringify(atualizado));
    this.currentUserSignal.set(atualizado);
  }

  logout(): void {
    localStorage.removeItem(TOKEN_KEY);
    localStorage.removeItem(USER_KEY);
    this.currentUserSignal.set(null);
  }

  getToken(): string | null {
    return localStorage.getItem(TOKEN_KEY);
  }

  private readStoredUser(): SessionUser | null {
    const raw = localStorage.getItem(USER_KEY);
    if (!raw) return null;
    try {
      return JSON.parse(raw) as SessionUser;
    } catch {
      return null;
    }
  }
}
