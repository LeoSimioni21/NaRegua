import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { DashboardSummary, PaymentMethod, Scheduling, SchedulingRequest, SchedulingStatus, SchedulingsPage } from '../models/scheduling.model';
import { DashboardAnalytics } from '../models/dashboard-analytics.model';
import { MonthlyRevenuePoint } from '../models/monthly-revenue.model';
import { DashboardHoje, PeriodoComparativo } from '../models/dashboard-hoje.model';

export interface SchedulingFilter {
  dateFrom?: string;
  dateTo?: string;
  barberId?: number;
  status?: SchedulingStatus;
  page?: number;
  pageSize?: number;
}

@Injectable({ providedIn: 'root' })
export class SchedulingService {
  private http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  list(filter: SchedulingFilter = {}): Observable<SchedulingsPage> {
    const params: Record<string, string> = {};
    if (filter.dateFrom) params['dateFrom'] = filter.dateFrom;
    if (filter.dateTo) params['dateTo'] = filter.dateTo;
    if (filter.barberId) params['barberId'] = String(filter.barberId);
    if (filter.status) params['status'] = filter.status;
    params['page'] = String(filter.page ?? 1);
    params['pageSize'] = String(filter.pageSize ?? 10);
    return this.http.get<SchedulingsPage>(`${this.apiUrl}/schedulings`, { params });
  }

  getById(id: number): Observable<Scheduling> {
    return this.http.get<Scheduling>(`${this.apiUrl}/schedulings/${id}`);
  }

  create(dados: SchedulingRequest): Observable<Scheduling> {
    return this.http.post<Scheduling>(`${this.apiUrl}/schedulings`, dados);
  }

  update(id: number, dados: SchedulingRequest): Observable<Scheduling> {
    return this.http.put<Scheduling>(`${this.apiUrl}/schedulings/${id}`, dados);
  }

  updateStatus(id: number, status: SchedulingStatus): Observable<Scheduling> {
    return this.http.patch<Scheduling>(`${this.apiUrl}/schedulings/${id}/status`, { status });
  }

  registerPayment(id: number, paymentMethod: PaymentMethod): Observable<Scheduling> {
    return this.http.patch<Scheduling>(`${this.apiUrl}/schedulings/${id}/pagamento`, { paymentMethod });
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/schedulings/${id}`);
  }

  getAvailability(barberId: number, date: string, serviceOfferId: number): Observable<string[]> {
    return this.http.get<string[]>(`${this.apiUrl}/schedulings/availability`, {
      params: { barberId: String(barberId), date, serviceOfferId: String(serviceOfferId) },
    });
  }

  getDashboardSummary(): Observable<DashboardSummary> {
    return this.http.get<DashboardSummary>(`${this.apiUrl}/dashboard/summary`);
  }

  getDashboardAnalytics(from?: string, to?: string): Observable<DashboardAnalytics> {
    const params: Record<string, string> = {};
    if (from) params['from'] = from;
    if (to) params['to'] = to;
    return this.http.get<DashboardAnalytics>(`${this.apiUrl}/dashboard/analytics`, { params });
  }

  // Admin-only na API — Barber nem tem acesso ao endpoint (não é só o valor zerado
  // como em summary/analytics).
  getMonthlyRevenue(): Observable<MonthlyRevenuePoint[]> {
    return this.http.get<MonthlyRevenuePoint[]>(`${this.apiUrl}/dashboard/monthly-revenue`);
  }

  getDashboardHoje(periodo: PeriodoComparativo): Observable<DashboardHoje> {
    return this.http.get<DashboardHoje>(`${this.apiUrl}/dashboard/hoje`, { params: { periodo } });
  }
}
