import { Component, computed, input, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { MonthlyRevenuePoint } from '../../core/models/monthly-revenue.model';

interface PontoPlotado extends MonthlyRevenuePoint {
  x: number;
  y: number;
}

interface Faixa {
  indice: number;
  inicio: number;
  largura: number;
}

// Geometria fixa do SVG (viewBox) — escala responsiva vem do CSS (width: 100%), não daqui.
const LARGURA = 640;
const ALTURA = 220;
const MARGEM = { top: 16, right: 16, bottom: 28, left: 56 };
const LARGURA_UTIL = LARGURA - MARGEM.left - MARGEM.right;
const ALTURA_UTIL = ALTURA - MARGEM.top - MARGEM.bottom;

@Component({
  selector: 'app-monthly-revenue-chart',
  standalone: true,
  imports: [CurrencyPipe],
  templateUrl: './monthly-revenue-chart.html',
  styleUrl: './monthly-revenue-chart.scss',
})
export class MonthlyRevenueChartComponent {
  readonly points = input.required<MonthlyRevenuePoint[]>();

  readonly viewMode = signal<'chart' | 'table'>('chart');
  readonly hoverIndex = signal<number | null>(null);

  readonly largura = LARGURA;
  readonly altura = ALTURA;
  readonly margem = MARGEM;
  readonly alturaUtil = ALTURA_UTIL;

  // Teto "redondo" do eixo Y (1/2/5/10 × potência de 10) — evita ticks tipo "R$ 6.847".
  readonly maxNice = computed(() => this.calcularMaxNice(this.points()));

  readonly pontos = computed<PontoPlotado[]>(() => {
    const pts = this.points();
    const max = this.maxNice();
    if (pts.length === 0) return [];
    const passo = pts.length > 1 ? LARGURA_UTIL / (pts.length - 1) : 0;
    return pts.map((p, i) => ({
      ...p,
      x: MARGEM.left + passo * i,
      y: MARGEM.top + ALTURA_UTIL * (1 - (max === 0 ? 0 : p.total / max)),
    }));
  });

  readonly linhaPath = computed(() =>
    this.pontos()
      .map((p, i) => `${i === 0 ? 'M' : 'L'}${p.x},${p.y}`)
      .join(' '),
  );

  readonly areaPath = computed(() => {
    const pts = this.pontos();
    if (pts.length === 0) return '';
    const base = MARGEM.top + ALTURA_UTIL;
    const inicio = `M${pts[0].x},${base}`;
    const linha = pts.map((p) => `L${p.x},${p.y}`).join(' ');
    const fim = `L${pts[pts.length - 1].x},${base} Z`;
    return `${inicio} ${linha} ${fim}`;
  });

  // Faixa de hover/foco por mês — vai até o meio da distância pro vizinho, não só a
  // largura do marcador (o alvo de clique/toque precisa ser bem maior que o ponto).
  readonly faixas = computed<Faixa[]>(() => {
    const pts = this.pontos();
    const areaEsquerda = MARGEM.left;
    const areaDireita = MARGEM.left + LARGURA_UTIL;
    return pts.map((p, i) => {
      const anterior = pts[i - 1];
      const proximo = pts[i + 1];
      const inicio = anterior ? (anterior.x + p.x) / 2 : areaEsquerda;
      const fim = proximo ? (p.x + proximo.x) / 2 : areaDireita;
      return { indice: i, inicio, largura: fim - inicio };
    });
  });

  readonly ticksY = computed(() => {
    const max = this.maxNice();
    const passos = 4;
    return Array.from({ length: passos + 1 }, (_, i) => ({
      valor: (max / passos) * i,
      y: MARGEM.top + ALTURA_UTIL * (1 - i / passos),
      label: this.formatarCompacto((max / passos) * i),
    }));
  });

  readonly pontoAtivo = computed(() => {
    const i = this.hoverIndex();
    return i === null ? null : (this.pontos()[i] ?? null);
  });

  readonly ultimoPonto = computed(() => {
    const pts = this.pontos();
    return pts.length > 0 ? pts[pts.length - 1] : null;
  });

  // true só quando não há nenhum mês com faturamento — período "todo zero" (barbearia
  // nova, ou filial sem pagamento registrado ainda) mostra o empty-state em vez do
  // gráfico vazio/achatado no chão.
  readonly semFaturamento = computed(() => !this.points().some((p) => p.total > 0));

  toggleView(): void {
    this.viewMode.update((v) => (v === 'chart' ? 'table' : 'chart'));
  }

  aoMoverPonteiro(indice: number): void {
    this.hoverIndex.set(indice);
  }

  aoSairPonteiro(): void {
    this.hoverIndex.set(null);
  }

  // Rótulo esparso no eixo X — a cada 2 meses, sempre com o mais recente marcado
  // (label selectivo em vez de lotar o eixo com 12 rótulos, ver skill dataviz).
  mostrarRotuloX(indice: number, total: number): boolean {
    return indice % 2 === 0 || indice === total - 1;
  }

  formatarCompacto(valor: number): string {
    if (valor >= 1000) {
      const milhares = valor / 1000;
      const casas = milhares % 1 === 0 ? 0 : 1;
      return `R$ ${milhares.toFixed(casas)}k`;
    }
    return `R$ ${Math.round(valor)}`;
  }

  private calcularMaxNice(pontos: MonthlyRevenuePoint[]): number {
    const max = Math.max(0, ...pontos.map((p) => p.total));
    if (max === 0) return 100;

    const magnitude = Math.pow(10, Math.floor(Math.log10(max)));
    const normalizado = max / magnitude;

    let niceNormalizado: number;
    if (normalizado <= 1) niceNormalizado = 1;
    else if (normalizado <= 2) niceNormalizado = 2;
    else if (normalizado <= 5) niceNormalizado = 5;
    else niceNormalizado = 10;

    return niceNormalizado * magnitude;
  }
}
