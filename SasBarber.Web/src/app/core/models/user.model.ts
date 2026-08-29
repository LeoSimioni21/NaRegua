export type UserRole = 'Admin' | 'Barber' | 'Client';

export interface User {
  id: number;
  name: string;
  email: string;
  role: UserRole;
  createdAt: string;
  cpf?: string;
  celular?: string;
  cep?: string;
}

export interface CreateUserRequest {
  name: string;
  email: string;
  password: string;
  role: UserRole;
  cpf?: string;
  celular?: string;
  cep?: string;
}

export interface UpdateUserRequest {
  name: string;
  email: string;
  cpf?: string;
  celular?: string;
  cep?: string;
}
