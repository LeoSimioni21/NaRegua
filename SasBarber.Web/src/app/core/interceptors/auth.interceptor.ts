import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';
import { environment } from '../../../environments/environment';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const router = inject(Router);
  const token = authService.getToken();

  // Só anexa o token/trata 401 em chamadas para a própria API — nunca em chamadas a
  // serviços externos (ex: busca de endereço via Nominatim no cadastro de barbearia),
  // pra não vazar o JWT nem deslogar o usuário por causa de um 401 de terceiros.
  const paraApi = req.url.startsWith(environment.apiUrl);

  const authReq = token && paraApi ? req.clone({ setHeaders: { Authorization: `Bearer ${token}` } }) : req;

  return next(authReq).pipe(
    catchError((error: HttpErrorResponse) => {
      if (paraApi && error.status === 401) {
        authService.logout();
        router.navigate(['/login']);
      }
      return throwError(() => error);
    }),
  );
};
