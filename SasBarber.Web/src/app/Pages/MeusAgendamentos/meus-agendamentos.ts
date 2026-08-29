import { Component, inject, signal } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { SchedulingService } from '../../core/services/scheduling.service';
import { Scheduling } from '../../core/models/scheduling.model';
import { StatusBadgeComponent } from '../../shared/status-badge/status-badge';
import { IconComponent } from '../../shared/icon/icon';

@Component({
  selector: 'app-meus-agendamentos',
  standalone: true,
  imports: [RouterLink, CurrencyPipe, DatePipe, StatusBadgeComponent, IconComponent],
  templateUrl: './meus-agendamentos.html',
  styleUrl: './meus-agendamentos.scss',
})
export class MeusAgendamentosComponent {
  private schedulingService = inject(SchedulingService);

  readonly carregando = signal(true);
  readonly erro = signal(false);
  readonly agendamentos = signal<Scheduling[]>([]);

  constructor() {
    this.carregar();
  }

  carregar(): void {
    this.carregando.set(true);
    this.erro.set(false);
    // O backend já restringe automaticamente ao cliente autenticado.
    this.schedulingService.list({ pageSize: 100 }).subscribe({
      next: (res) => {
        this.agendamentos.set(res.items);
        this.carregando.set(false);
      },
      error: () => {
        this.erro.set(true);
        this.carregando.set(false);
      },
    });
  }

  podeCancelar(item: Scheduling): boolean {
    return item.status === 'Pending' || item.status === 'Confirmed';
  }

  cancelar(item: Scheduling): void {
    if (!confirm('Cancelar este agendamento?')) return;
    this.schedulingService.updateStatus(item.id, 'Cancelled').subscribe({
      next: () => this.carregar(),
    });
  }
}
