import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CreateUserRequest, UpdateUserRequest, User, UserRole } from '../models/user.model';

@Injectable({ providedIn: 'root' })
export class UserService {
  private http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  listByRole(role: UserRole): Observable<User[]> {
    return this.http.get<User[]>(`${this.apiUrl}/user`, { params: { role } });
  }

  getById(id: number): Observable<User> {
    return this.http.get<User>(`${this.apiUrl}/user/${id}`);
  }

  create(dados: CreateUserRequest): Observable<User> {
    return this.http.post<User>(`${this.apiUrl}/user`, dados);
  }

  update(id: number, dados: UpdateUserRequest): Observable<User> {
    return this.http.put<User>(`${this.apiUrl}/user/${id}`, dados);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/user/${id}`);
  }
}
