import { Component, computed, input, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { ServiceAbcItem } from '../../core/models/dashboard-analytics.model';

@Component({
  selector: 'app-abc-chart',
  standalone: true,
  imports: [CurrencyPipe],
  templateUrl: './abc-chart.html',
  styleUrl: './abc-chart.scss',
})
export class AbcChartComponent {
  readonly items = input.required<ServiceAbcItem[]>();

  readonly viewMode = signal<'chart' | 'table'>('chart');

  readonly maxRevenue = computed(() => Math.max(1, ...this.items().map((i) => i.revenue)));

  toggleView(): void {
    this.viewMode.update((v) => (v === 'chart' ? 'table' : 'chart'));
  }

  barWidth(item: ServiceAbcItem): number {
    return (item.revenue / this.maxRevenue()) * 100;
  }
}
