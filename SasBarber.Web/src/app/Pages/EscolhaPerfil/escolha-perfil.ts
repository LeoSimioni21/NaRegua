import { Component, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { IconComponent } from '../../shared/icon/icon';
import { AuthModalComponent } from '../../shared/auth-modal/auth-modal';
import { AuthService } from '../../core/services/auth.service';
import { homeRouteForRole } from '../../core/utils/home-route';

type Perfil = 'cliente' | 'barbeiro';

@Component({
  selector: 'app-escolha-perfil',
  standalone: true,
  imports: [RouterLink, IconComponent, AuthModalComponent],
  templateUrl: './escolha-perfil.html',
  styleUrl: './escolha-perfil.scss',
})
export class EscolhaPerfilComponent {
  private router = inject(Router);
  private authService = inject(AuthService);

  readonly perfilEscolhido = signal<Perfil | null>(null);

  // Cliente pode criar conta na hora (modal completo); Barbeiro/Admin nunca se
  // autocadastra por aqui — a conta já existe (criada pelo Admin ou via
  // "Cadastrar barbearia"), então só mostramos "Entrar".
  abrirLogin(perfil: Perfil): void {
    this.perfilEscolhido.set(perfil);
  }

  // Fechar (X) só fecha o modal — sem efeito colateral de navegação. Quem quiser
  // olhar as barbearias sem logar usa o link "Só quero olhar, sem login" de dentro
  // do próprio modal (continuarSemLogin).
  fecharModal(): void {
    this.perfilEscolhido.set(null);
  }

  continuarSemLogin(): void {
    this.perfilEscolhido.set(null);
    this.router.navigate(['/mapa']);
  }

  aoAutenticar(): void {
    const perfil = this.perfilEscolhido();
    this.perfilEscolhido.set(null);

    // Cliente vai pro mapa pra escolher uma barbearia — "Meus agendamentos" (que é
    // pra onde homeRouteForRole mandaria) só faz sentido depois, não logo após
    // logar/criar conta. Barbeiro/Admin vai direto pro painel de sempre.
    if (perfil === 'cliente') {
      this.router.navigate(['/mapa']);
    } else {
      const usuario = this.authService.currentUser();
      this.router.navigate([homeRouteForRole(usuario?.role, usuario?.filialIntegrationType)]);
    }
  }
}
