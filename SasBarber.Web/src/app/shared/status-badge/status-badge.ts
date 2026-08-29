import { Component, computed, input } from '@angular/core';
import { SchedulingStatus } from '../../core/models/scheduling.model';

const STATUS_LABEL: Record<SchedulingStatus, string> = {
  Pending: 'Pendente',
  Confirmed: 'Confirmado',
  Completed: 'Concluído',
  Cancelled: 'Cancelado',
};

const STATUS_CLASS: Record<SchedulingStatus, string> = {
  Pending: 'badge-warning',
  Confirmed: 'badge-info',
  Completed: 'badge-success',
  Cancelled: 'badge-danger',
};

@Component({
  selector: 'app-status-badge',
  standalone: true,
  template: `<span class="badge" [class]="cssClass()">{{ label() }}</span>`,
})
export class StatusBadgeComponent {
  readonly status = input.required<SchedulingStatus>();

  readonly label = computed(() => STATUS_LABEL[this.status()] ?? this.status());
  readonly cssClass = computed(() => STATUS_CLASS[this.status()] ?? 'badge-info');
}
