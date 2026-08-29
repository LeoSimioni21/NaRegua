import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { PagamentoService } from '../../core/services/pagamento.service';
import { MercadoPagoService } from '../../core/services/mercado-pago.service';
import { AssinaturaFilial, PlanoSaas } from '../../core/models/plano-saas.model';
import { IconComponent } from '../../shared/icon/icon';

@Component({
  selector: 'app-plano-saas',
  standalone: true,
  imports: [FormsModule, RouterLink, IconComponent],
  templateUrl: './plano-saas.html',
  styleUrl: './plano-saas.scss',
})
export class PlanoSaasComponent {
  private pagamentoService = inject(PagamentoService);
  private mercadoPagoService = inject(MercadoPagoService);

  readonly carregando = signal(true);
  readonly erro = signal(false);
  readonly planos = signal<PlanoSaas[]>([]);
  readonly assinatura = signal<AssinaturaFilial | null>(null);

  readonly planoSelecionado = signal<PlanoSaas | null>(null);
  readonly processando = signal(false);
  readonly mensagemErro = signal('');
  readonly mensagemSucesso = signal('');

  readonly cancelando = signal(false);
  readonly confirmandoCancelamento = signal(false);

  // Dados do cartão — nunca saem do navegador em texto puro, só o token gerado pelo MP.js.
  numero = '';
  nomeTitular = '';
  mesValidade = '';
  anoValidade = '';
  cvv = '';
  cpfTitular = '';

  constructor() {
    this.carregar();
  }

  private carregar(): void {
    this.carregando.set(true);
    this.erro.set(false);

    this.pagamentoService.listarPlanos().subscribe({
      next: (planos) => {
        this.planos.set(planos);
        this.carregarAssinatura();
      },
      error: () => {
        this.erro.set(true);
        this.carregando.set(false);
      },
    });
  }

  private carregarAssinatura(): void {
    this.pagamentoService.getMinhaAssinatura().subscribe({
      next: (assinatura) => {
        this.assinatura.set(assinatura);
        this.carregando.set(false);
      },
      error: (err: HttpErrorResponse) => {
        // 404 = barbearia ainda não assinou nenhum plano, não é um erro de carregamento.
        if (err.status === 404) {
          this.assinatura.set(null);
          this.carregando.set(false);
          return;
        }
        this.erro.set(true);
        this.carregando.set(false);
      },
    });
  }

  ehPlanoAtual(plano: PlanoSaas): boolean {
    const atual = this.assinatura();
    return !!atual && atual.plano.id === plano.id && atual.status !== 'Cancelled';
  }

  // Plano atual mas ainda sem pagamento confirmado — precisa completar o cartão, não só
  // "trocar" (é o mesmo plano, só falta pagar).
  precisaCompletarPagamento(plano: PlanoSaas): boolean {
    const atual = this.assinatura();
    return !!atual && atual.plano.id === plano.id && (atual.status === 'PendingPayment' || atual.status === 'PastDue');
  }

  escolherPlano(plano: PlanoSaas): void {
    this.mensagemErro.set('');
    this.mensagemSucesso.set('');
    this.planoSelecionado.set(plano);
  }

  cancelarSelecao(): void {
    this.planoSelecionado.set(null);
    this.numero = '';
    this.nomeTitular = '';
    this.mesValidade = '';
    this.anoValidade = '';
    this.cvv = '';
    this.cpfTitular = '';
  }

  async confirmarAssinatura(): Promise<void> {
    const plano = this.planoSelecionado();
    if (!plano) return;

    this.mensagemErro.set('');
    this.processando.set(true);

    try {
      const token = await this.mercadoPagoService.criarToken({
        numero: this.numero,
        nomeTitular: this.nomeTitular,
        mesValidade: this.mesValidade,
        anoValidade: this.anoValidade,
        cvv: this.cvv,
        cpfTitular: this.cpfTitular,
      });

      this.pagamentoService
        .assinar({
          planoSaasId: plano.id,
          cardToken: token.cardToken,
          bandeira: token.bandeira,
          ultimosDigitos: token.ultimosDigitos,
        })
        .subscribe({
          next: (assinatura) => {
            this.assinatura.set(assinatura);
            this.cancelarSelecao();
            this.processando.set(false);
            this.mensagemSucesso.set(
              'Pagamento em processamento — assim que o Mercado Pago confirmar, seu plano é liberado automaticamente.',
            );
          },
          error: (err: HttpErrorResponse) => {
            this.processando.set(false);
            this.mensagemErro.set(err.error?.mensagem ?? 'Não foi possível processar a assinatura.');
          },
        });
    } catch (err) {
      this.processando.set(false);
      this.mensagemErro.set(err instanceof Error ? err.message : 'Não foi possível processar o cartão.');
    }
  }

  cancelarAssinatura(): void {
    this.cancelando.set(true);
    this.mensagemErro.set('');

    this.pagamentoService.cancelar().subscribe({
      next: () => {
        this.cancelando.set(false);
        this.confirmandoCancelamento.set(false);
        this.mensagemSucesso.set('Assinatura cancelada.');
        this.carregarAssinatura();
      },
      error: (err: HttpErrorResponse) => {
        this.cancelando.set(false);
        this.mensagemErro.set(err.error?.mensagem ?? 'Não foi possível cancelar a assinatura.');
      },
    });
  }
}
