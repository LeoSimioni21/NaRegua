import { Component, computed, input, signal } from '@angular/core';
import { DatePipe } from '@angular/common';

export interface PontoTendencia {
  dia: string; // ISO date
  quantidade: number;
}

const LARGURA = 640;
const ALTURA = 180;
const PAD = { top: 18, right: 8, bottom: 26, left: 8 };

@Component({
  selector: 'app-trend-chart',
  standalone: true,
  imports: [DatePipe],
  templateUrl: './trend-chart.html',
  styleUrl: './trend-chart.scss',
})
export class TrendChartComponent {
  readonly pontos = input.required<PontoTendencia[]>();
  readonly rotulo = input('Visualizações por dia');

  readonly largura = LARGURA;
  readonly altura = ALTURA;
  readonly baselineY = ALTURA - PAD.bottom;

  readonly mostrarTabela = signal(false);
  readonly indiceHover = signal<number | null>(null);

  private readonly innerWidth = LARGURA - PAD.left - PAD.right;
  private readonly innerHeight = ALTURA - PAD.top - PAD.bottom;

  readonly maxValor = computed(() => Math.max(1, ...this.pontos().map((p) => p.quantidade)));

  readonly coordenadas = computed(() => {
    const pts = this.pontos();
    const max = this.maxValor();
    const n = pts.length;

    return pts.map((p, i) => ({
      ...p,
      x: PAD.left + (n <= 1 ? 0 : (i / (n - 1)) * this.innerWidth),
      y: PAD.top + this.innerHeight - (p.quantidade / max) * this.innerHeight,
    }));
  });

  readonly linhaPath = computed(() =>
    this.coordenadas()
      .map((c, i) => `${i === 0 ? 'M' : 'L'} ${c.x.toFixed(1)} ${c.y.toFixed(1)}`)
      .join(' '),
  );

  readonly areaPath = computed(() => {
    const coords = this.coordenadas();
    if (coords.length === 0) return '';
    const primeiro = coords[0];
    const ultimo = coords[coords.length - 1];
    return `${this.linhaPath()} L ${ultimo.x.toFixed(1)} ${this.baselineY} L ${primeiro.x.toFixed(1)} ${this.baselineY} Z`;
  });

  readonly ultimoPonto = computed(() => {
    const coords = this.coordenadas();
    return coords.length > 0 ? coords[coords.length - 1] : null;
  });

  readonly pontoHover = computed(() => {
    const i = this.indiceHover();
    if (i === null) return null;
    return this.coordenadas()[i] ?? null;
  });

  // Ticks de data: primeiro, meio e último dia — o bastante pra orientar sem poluir.
  readonly ticksData = computed(() => {
    const coords = this.coordenadas();
    if (coords.length === 0) return [];
    const meio = coords[Math.floor((coords.length - 1) / 2)];
    return [coords[0], meio, coords[coords.length - 1]];
  });

  aoMoverMouse(event: MouseEvent): void {
    const svgEl = event.currentTarget as SVGSVGElement;
    const rect = svgEl.getBoundingClientRect();
    const xRelativo = ((event.clientX - rect.left) / rect.width) * this.largura;
    const coords = this.coordenadas();
    if (coords.length === 0) return;

    let maisProximo = 0;
    let menorDist = Infinity;
    coords.forEach((c, i) => {
      const dist = Math.abs(c.x - xRelativo);
      if (dist < menorDist) {
        menorDist = dist;
        maisProximo = i;
      }
    });
    this.indiceHover.set(maisProximo);
  }

  aoSairMouse(): void {
    this.indiceHover.set(null);
  }

  alternarTabela(): void {
    this.mostrarTabela.set(!this.mostrarTabela());
  }
}
