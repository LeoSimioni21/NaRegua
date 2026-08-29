import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, catchError, of } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  AdicionarFilialRequest,
  AdicionarFilialResponse,
  AtualizarFilialRequest,
  FilialDetail,
  FilialMapa,
  MinhaFilial,
  PainelVisibilidade,
  RegistrarFilialRequest,
  RegistrarFilialResponse,
  TipoEventoFilial,
} from '../models/filial.model';
import { LoginResponse } from '../models/auth.model';

@Injectable({ providedIn: 'root' })
export class FilialService {
  private http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  listMapa(): Observable<FilialMapa[]> {
    return this.http.get<FilialMapa[]>(`${this.apiUrl}/filiais/mapa`);
  }

  getById(id: number): Observable<FilialDetail> {
    return this.http.get<FilialDetail>(`${this.apiUrl}/filiais/${id}`);
  }

  registrar(dados: RegistrarFilialRequest): Observable<RegistrarFilialResponse> {
    return this.http.post<RegistrarFilialResponse>(`${this.apiUrl}/filiais/registrar`, dados);
  }

  // Fire-and-forget: nunca deve quebrar a navegação do visitante se falhar.
  registrarEvento(filialId: number, tipoEvento: TipoEventoFilial): Observable<void> {
    return this.http
      .post<void>(`${this.apiUrl}/filiais/${filialId}/eventos`, { tipoEvento })
      .pipe(catchError(() => of(void 0)));
  }

  getMinhaVisibilidade(): Observable<PainelVisibilidade> {
    return this.http.get<PainelVisibilidade>(`${this.apiUrl}/filiais/minha/visibilidade`);
  }

  atualizar(id: number, dados: AtualizarFilialRequest): Observable<FilialMapa> {
    return this.http.put<FilialMapa>(`${this.apiUrl}/filiais/${id}`, dados);
  }

  // Todas as barbearias de que o Admin logado é dono — alimenta o seletor de filial.
  listarMinhas(): Observable<MinhaFilial[]> {
    return this.http.get<MinhaFilial[]>(`${this.apiUrl}/filiais/minhas`);
  }

  adicionar(dados: AdicionarFilialRequest): Observable<AdicionarFilialResponse> {
    return this.http.post<AdicionarFilialResponse>(`${this.apiUrl}/filiais/adicional`, dados);
  }

  // Troca a filial ATIVA — reemite o token (mesmo formato do login).
  ativar(filialId: number): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.apiUrl}/filiais/${filialId}/ativar`, {});
  }
}
