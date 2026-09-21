import { get, post } from './api'

export type AuthResult = {
  userId: string
  name: string
  email: string
  token: string
  expiresAt: string
  role?: string
}

export type LoginPayload = {
  email: string
  password: string
}

export type ExternalLoginPayload = {
  idToken: string
}

export type GoogleAuthConfig = {
  clientId: string
}

export const authApi = {
  login: (payload: LoginPayload) => post<AuthResult>('/api/auth/login', payload),
  loginWithGoogle: (payload: ExternalLoginPayload) => post<AuthResult>('/api/auth/external/google', payload),
  getGoogleClientId: () => get<GoogleAuthConfig>('/api/auth/external/google/config'),
}
