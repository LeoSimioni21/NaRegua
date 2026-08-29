import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { MinhaAssinatura } from '../models/assinatura.model';

@Injectable({ providedIn: 'root' })
export class AssinaturaService {
  private http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  // Backend responde 204 (corpo vazio → null) quando o cliente não tem assinatura ativa.
  getMinha(): Observable<MinhaAssinatura | null> {
    return this.http.get<MinhaAssinatura | null>(`${this.apiUrl}/assinaturas/minha`);
  }
}
