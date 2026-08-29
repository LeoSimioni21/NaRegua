import { Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';

// SDK carregado via <script> em index.html (mesmo padrão do Google Identity Services) —
// só existe em runtime no navegador, por isso o `any` e o `declare`.
declare const MercadoPago: any;

export interface DadosCartao {
  numero: string;
  nomeTitular: string;
  mesValidade: string;
  anoValidade: string;
  cvv: string;
  cpfTitular: string;
}

export interface TokenCartao {
  cardToken: string;
  bandeira: string;
  ultimosDigitos: string;
}

// Tokeniza o cartão DIRETO NO NAVEGADOR via MP.js — o número/CVV nunca chegam no nosso
// backend, só o token de uso único devolvido aqui.
@Injectable({ providedIn: 'root' })
export class MercadoPagoService {
  private mp: any = null;

  private obterInstancia(): any {
    if (this.mp) return this.mp;

    if (typeof MercadoPago === 'undefined') {
      throw new Error('SDK do Mercado Pago ainda não carregou. Recarregue a página e tente de novo.');
    }
    if (!environment.mercadoPagoPublicKey) {
      throw new Error('Public Key do Mercado Pago não configurada no ambiente do frontend.');
    }

    this.mp = new MercadoPago(environment.mercadoPagoPublicKey, { locale: 'pt-BR' });
    return this.mp;
  }

  async criarToken(dados: DadosCartao): Promise<TokenCartao> {
    const mp = this.obterInstancia();

    const resultado = await mp.createCardToken({
      cardNumber: dados.numero.replace(/\s+/g, ''),
      cardholderName: dados.nomeTitular,
      cardExpirationMonth: dados.mesValidade,
      cardExpirationYear: dados.anoValidade,
      securityCode: dados.cvv,
      identificationType: 'CPF',
      identificationNumber: dados.cpfTitular.replace(/\D+/g, ''),
    });

    if (!resultado?.id) {
      throw new Error('Não foi possível processar o cartão. Confira os dados e tente de novo.');
    }

    return {
      cardToken: resultado.id,
      bandeira: resultado.payment_method_id ?? 'desconhecida',
      ultimosDigitos: resultado.last_four_digits ?? dados.numero.replace(/\s+/g, '').slice(-4),
    };
  }
}
