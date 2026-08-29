import { Component, computed, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { IconComponent, IconName } from '../../shared/icon/icon';
import { AuthService } from '../../core/services/auth.service';
import { LayoutService } from '../../core/services/layout.service';
import { SchedulingService } from '../../core/services/scheduling.service';

interface NavItem {
  label: string;
  path: string;
  icon: IconName;
}

interface BarbeariaVisitada {
  id: number;
  nome: string;
}

const NAV_ADMIN_INTERNA: NavItem[] = [
  { label: 'Dashboard', path: '/dashboard', icon: 'dashboard' },
  { label: 'Agenda', path: '/agenda', icon: 'calendar' },
  { label: 'Serviços', path: '/servicos', icon: 'scissors' },
  { label: 'Profissionais', path: '/profissionais', icon: 'user-check' },
  { label: 'Clientes', path: '/clientes', icon: 'users' },
  { label: 'Visibilidade', path: '/visibilidade', icon: 'trending-up' },
  { label: 'Configurações', path: '/configuracoes', icon: 'settings' },
];

// Admin do Plano Básico (Externa) não usa nossa agenda/gestão — só o painel de
// visibilidade (estatísticas de quem achou a barbearia por aqui) e Configurações.
const NAV_ADMIN_EXTERNA: NavItem[] = [
  { label: 'Visibilidade', path: '/visibilidade', icon: 'trending-up' },
  { label: 'Configurações', path: '/configuracoes', icon: 'settings' },
];

const NAV_BARBER: NavItem[] = [
  { label: 'Dashboard', path: '/dashboard', icon: 'dashboard' },
  { label: 'Agenda', path: '/agenda', icon: 'calendar' },
  { label: 'Serviços', path: '/servicos', icon: 'scissors' },
  { label: 'Configurações', path: '/configuracoes', icon: 'settings' },
];

const NAV_CLIENT: NavItem[] = [
  { label: 'Meus Agendamentos', path: '/meus-agendamentos', icon: 'calendar' },
  { label: 'Configurações', path: '/configuracoes', icon: 'settings' },
];

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive, IconComponent],
  templateUrl: './sidebar.html',
  styleUrl: './sidebar.scss',
})
export class SidebarComponent {
  private authService = inject(AuthService);
  private schedulingService = inject(SchedulingService);
  protected readonly layoutService = inject(LayoutService);

  readonly navItems = computed<NavItem[]>(() => {
    const usuario = this.authService.currentUser();
    switch (usuario?.role) {
      case 'Barber':
        return NAV_BARBER;
      case 'Client':
        return NAV_CLIENT;
      default:
        return usuario?.filialIntegrationType === 'Externa' ? NAV_ADMIN_EXTERNA : NAV_ADMIN_INTERNA;
    }
  });

  // Direto no menu, não numa página à parte — Client é agnóstico de filial e pode ter
  // agendado em barbearias diferentes; isso é o "onde eu já fui", derivado do próprio
  // histórico (não existe endpoint dedicado, e não precisa de um só pra isso).
  readonly ehCliente = computed(() => this.authService.currentUser()?.role === 'Client');
  readonly barbeariasVisitadas = signal<BarbeariaVisitada[]>([]);

  constructor() {
    if (this.ehCliente()) {
      this.schedulingService.list({ pageSize: 100 }).subscribe({
        next: (res) => {
          const vistas = new Map<number, string>();
          for (const item of res.items) {
            if (item.filialId != null && item.filialName && !vistas.has(item.filialId)) {
              vistas.set(item.filialId, item.filialName);
            }
          }
          this.barbeariasVisitadas.set(
            Array.from(vistas, ([id, nome]) => ({ id, nome })).sort((a, b) => a.nome.localeCompare(b.nome)),
          );
        },
        error: () => {},
      });
    }
  }

  onNavClick(): void {
    // Em telas pequenas o menu é um drawer por cima do conteúdo — some
    // depois que o usuário escolhe uma página, como um menu mobile normal.
    if (!this.layoutService.isDesktopViewport()) {
      this.layoutService.closeSidebar();
    }
  }
}
