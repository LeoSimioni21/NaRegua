import { Component, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { FilialService } from '../../core/services/filial.service';
import { AuthService } from '../../core/services/auth.service';
import { PainelVisibilidade } from '../../core/models/filial.model';
import { IconComponent } from '../../shared/icon/icon';
import { TrendChartComponent } from '../../shared/trend-chart/trend-chart';

@Component({
  selector: 'app-visibilidade',
  standalone: true,
  imports: [RouterLink, IconComponent, TrendChartComponent],
  templateUrl: './visibilidade.html',
  styleUrl: './visibilidade.scss',
})
export class VisibilidadeComponent {
  private filialService = inject(FilialService);
  private authService = inject(AuthService);

  readonly carregando = signal(true);
  readonly erro = signal(false);
  readonly painel = signal<PainelVisibilidade | null>(null);

  // Admin do Plano Básico (Externa) não tem /dashboard — a "casa" dele é aqui
  // mesmo. O link "Voltar" só faz sentido pro Admin do Plano Completo, que
  // chega em Visibilidade a partir do dashboard.
  readonly mostrarVoltar = this.authService.currentUser()?.filialIntegrationType !== 'Externa';

  constructor() {
    this.carregar();
  }

  carregar(): void {
    this.carregando.set(true);
    this.erro.set(false);
    this.filialService.getMinhaVisibilidade().subscribe({
      next: (p) => {
        this.painel.set(p);
        this.carregando.set(false);
      },
      error: () => {
        this.erro.set(true);
        this.carregando.set(false);
      },
    });
  }
}
