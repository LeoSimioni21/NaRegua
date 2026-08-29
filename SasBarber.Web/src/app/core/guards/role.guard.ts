import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { UserRole } from '../models/user.model';
import { homeRouteForRole } from '../utils/home-route';

const KNOWN_ROLES: UserRole[] = ['Admin', 'Barber', 'Client'];

// Restringe a rota aos papéis listados em `data: { roles: [...] }`.
// Se o usuário autenticado não estiver nessa lista, manda pra "casa" dele.
//
// Comparação sem diferenciar maiúsculas/minúsculas: uma conta com a Role
// gravada em outra grafia (ex: "admin" em vez de "Admin") nunca bate com
// nenhuma role esperada — e cair de volta pra `homeRouteForRole`, que também
// não reconhece a grafia, manda de volta pra cá, criando um loop infinito de
// redirecionamento (a aba trava). Por isso normalizamos aqui e, se mesmo
// assim a role for irreconhecível, quebramos o ciclo indo pro mapa (não existe mais
// tela de login própria — logar agora é um popup em cima de qualquer página pública).
export const roleGuard: CanActivateFn = (route) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  const allowedRoles = route.data['roles'] as UserRole[] | undefined;
  const usuario = authService.currentUser();
  const currentRole = usuario?.role;
  const currentRoleLower = currentRole?.toLowerCase();

  if (!allowedRoles || (currentRoleLower && allowedRoles.some((r) => r.toLowerCase() === currentRoleLower))) {
    return true;
  }

  const roleReconhecida = KNOWN_ROLES.some((r) => r.toLowerCase() === currentRoleLower);
  router.navigate([roleReconhecida ? homeRouteForRole(currentRole, usuario?.filialIntegrationType) : '/autenticacao']);
  return false;
};
