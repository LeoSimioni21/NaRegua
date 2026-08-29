import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AssinarPlanoRequest, AssinaturaFilial, PlanoSaas } from '../models/plano-saas.model';

@Injectable({ providedIn: 'root' })
export class PagamentoService {
  private http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  listarPlanos(): Observable<PlanoSaas[]> {
    return this.http.get<PlanoSaas[]>(`${this.apiUrl}/assinatura-saas/planos`);
  }

  getMinhaAssinatura(): Observable<AssinaturaFilial> {
    return this.http.get<AssinaturaFilial>(`${this.apiUrl}/assinatura-saas/minha`);
  }

  // Cobre tanto assinar pela primeira vez quanto trocar de plano — o backend resolve os dois
  // casos no mesmo endpoint (ver AssinarPlanoSaasCommandHandler).
  assinar(dados: AssinarPlanoRequest): Observable<AssinaturaFilial> {
    return this.http.post<AssinaturaFilial>(`${this.apiUrl}/assinatura-saas`, dados);
  }

  cancelar(): Observable<{ mensagem: string }> {
    return this.http.delete<{ mensagem: string }>(`${this.apiUrl}/assinatura-saas`);
  }
}
