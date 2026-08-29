import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

// Dashboard/Agenda/Serviços/Profissionais/Clientes só fazem sentido pra quem usa o
// SasBarber por completo (Plano Completo / Interna). Admin do Plano Básico (Externa)
// não tem agenda nossa pra gerenciar — cai sempre no painel de visibilidade.
export const filialInternaGuard: CanActivateFn = () => {
  const authService = inject(AuthService);
  const router = inject(Router);

  const usuario = authService.currentUser();

  if (usuario?.role === 'Admin' && usuario.filialIntegrationType === 'Externa') {
    router.navigate(['/visibilidade']);
    return false;
  }

  return true;
};
