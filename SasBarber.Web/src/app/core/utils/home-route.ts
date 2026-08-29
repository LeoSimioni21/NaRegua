import { UserRole } from '../models/user.model';

// Rota "de casa" de cada papel — usada após o login e como fallback do roleGuard.
// Comparação sem diferenciar maiúsculas/minúsculas: contas antigas podem ter
// a Role gravada em outra grafia (ex: "client"), e um mismatch aqui vira loop
// de redirecionamento com o roleGuard (a rota de fallback nega de novo).
export function homeRouteForRole(
  role: UserRole | string | undefined | null,
  filialIntegrationType?: 'Interna' | 'Externa' | null,
): string {
  const roleLower = role?.toLowerCase();

  if (roleLower === 'client') return '/meus-agendamentos';

  // Admin do Plano Básico (Externa) não tem agenda/dashboard nossos pra ver —
  // a "casa" dele é o painel de visibilidade.
  if (roleLower === 'admin' && filialIntegrationType === 'Externa') return '/visibilidade';

  return '/dashboard';
}
