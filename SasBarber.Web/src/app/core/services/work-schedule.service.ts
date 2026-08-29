import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AddFolgaRequest, Folga, UpdateWorkScheduleRequest, WorkSchedule } from '../models/work-schedule.model';

@Injectable({ providedIn: 'root' })
export class WorkScheduleService {
  private http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  get(barberId: number): Observable<WorkSchedule> {
    return this.http.get<WorkSchedule>(`${this.apiUrl}/barbers/${barberId}/workschedule`);
  }

  update(barberId: number, dados: UpdateWorkScheduleRequest): Observable<WorkSchedule> {
    return this.http.put<WorkSchedule>(`${this.apiUrl}/barbers/${barberId}/workschedule`, dados);
  }

  addFolga(barberId: number, dados: AddFolgaRequest): Observable<Folga> {
    return this.http.post<Folga>(`${this.apiUrl}/barbers/${barberId}/workschedule/folgas`, dados);
  }

  removeFolga(barberId: number, folgaId: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/barbers/${barberId}/workschedule/folgas/${folgaId}`);
  }
}
