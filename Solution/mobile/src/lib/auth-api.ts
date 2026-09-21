import { api } from '@/lib/api';

export type AuthResult = {
  userId: string;
  name: string;
  email: string;
  token: string;
  expiresAt: string;
};

export type RegisterPayload = {
  name: string;
  email: string;
  password: string;
  phone?: string;
};

export type LoginPayload = {
  email: string;
  password: string;
};

export const authApi = {
  register: (payload: RegisterPayload) => api.post<AuthResult>('/api/auth/register', payload),
  login: (payload: LoginPayload) => api.post<AuthResult>('/api/auth/login', payload),
};
