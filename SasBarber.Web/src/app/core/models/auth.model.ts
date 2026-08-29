import { UserRole } from './user.model';

export interface LoginResponse {
  token: string;
  expiresAt: string;
  user: {
    id: number;
    name: string;
    email: string;
    role: UserRole;
    cpf?: string;
    filialId?: number;
    filialIntegrationType?: 'Interna' | 'Externa';
  };
}

export interface SessionUser {
  id: number;
  name: string;
  email: string;
  role: UserRole;
  cpf?: string;
  filialId?: number;
  filialIntegrationType?: 'Interna' | 'Externa';
}
