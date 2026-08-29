import { Component, computed, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { LayoutService } from '../../core/services/layout.service';
import { FilialService } from '../../core/services/filial.service';
import { MinhaFilial } from '../../core/models/filial.model';
import { IconComponent } from '../../shared/icon/icon';

@Component({
  selector: 'app-topbar',
  standalone: true,
  imports: [RouterLink, IconComponent],
  templateUrl: './topbar.html',
  styleUrl: './topbar.scss',
})
export class TopbarComponent {
  private authService = inject(AuthService);
  private filialService = inject(FilialService);
  private router = inject(Router);
  protected readonly layoutService = inject(LayoutService);

  readonly currentUser = this.authService.currentUser;
  readonly menuAberto = signal(false);

  // Um Admin pode ser dono de várias barbearias — carrega a lista pra montar o seletor no
  // menu. Vazio/1 item pra quem só tem uma (o seletor então só mostra "+ Adicionar").
  readonly minhasFiliais = signal<MinhaFilial[]>([]);
  readonly trocandoFilial = signal(false);

  constructor() {
    if (this.currentUser()?.role === 'Admin') {
      this.filialService.listarMinhas().subscribe({
        next: (filiais) => this.minhasFiliais.set(filiais),
        error: () => {},
      });
    }
  }

  trocarFilial(filialId: number): void {
    if (filialId === this.currentUser()?.filialId) {
      this.fecharMenu();
      return;
    }

    this.trocandoFilial.set(true);
    this.filialService.ativar(filialId).subscribe({
      next: (res) => {
        this.authService.setSession(res);
        // Recarrega a página inteira — dashboard/agenda/etc. buscam os dados de novo já
        // com o token novo (mais simples e seguro do que tentar atualizar cada tela na mão).
        window.location.href = '/dashboard';
      },
      error: () => {
        this.trocandoFilial.set(false);
      },
    });
  }

  // Admin do Plano Básico (Externa) não tem uma barbearia gerenciada por dentro do
  // SasBarber — só o painel de visibilidade. O título precisa refletir isso, senão
  // parece que ele tem acesso ao SaaS completo.
  readonly titulo = computed(() => {
    const usuario = this.currentUser();
    if (usuario?.role === 'Admin' && usuario.filialIntegrationType === 'Externa') {
      return 'Painel de Visibilidade';
    }
    return 'Painel da Barbearia';
  });

  toggleSidebar(): void {
    this.layoutService.toggleSidebar();
  }

  toggleMenu(): void {
    this.menuAberto.update((v) => !v);
  }

  fecharMenu(): void {
    this.menuAberto.set(false);
  }

  sair(): void {
    this.authService.logout();
    this.router.navigate(['/autenticacao']);
  }

  iniciais(nome: string | undefined): string {
    if (!nome) return '?';
    const partes = nome.trim().split(/\s+/);
    const primeira = partes[0]?.[0] ?? '';
    const ultima = partes.length > 1 ? partes[partes.length - 1][0] : '';
    return (primeira + ultima).toUpperCase();
  }
}
