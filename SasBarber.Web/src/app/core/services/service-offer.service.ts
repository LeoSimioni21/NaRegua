import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { ServiceOffer, ServiceOfferRequest } from '../models/service-offer.model';

@Injectable({ providedIn: 'root' })
export class ServiceOfferService {
  private http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  list(): Observable<ServiceOffer[]> {
    return this.http.get<ServiceOffer[]>(`${this.apiUrl}/services`);
  }

  getById(id: number): Observable<ServiceOffer> {
    return this.http.get<ServiceOffer>(`${this.apiUrl}/services/${id}`);
  }

  create(dados: ServiceOfferRequest): Observable<ServiceOffer> {
    return this.http.post<ServiceOffer>(`${this.apiUrl}/services`, dados);
  }

  update(id: number, dados: ServiceOfferRequest): Observable<ServiceOffer> {
    return this.http.put<ServiceOffer>(`${this.apiUrl}/services/${id}`, dados);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/services/${id}`);
  }
}
