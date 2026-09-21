import { createContext, useContext, useMemo, useState, type ReactNode } from 'react'

import { authApi } from '../lib/auth-api'
import { ApiError } from '../lib/api'
import { resolveRoleFromToken } from '../lib/jwt'
import { roleHomeRoute, type UserRole } from './roles'

type Session = {
  userId: string
  name: string
  email: string
  token: string
  expiresAt: string
  role: UserRole
}

type AuthContextValue = {
  session: Session | null
  error: string | null
  isSubmitting: boolean
  login: (payload: { email: string; password: string; fallbackRole: UserRole }) => Promise<string>
  loginWithGoogle: (payload: { idToken: string; fallbackRole: UserRole }) => Promise<string>
  loginAs: (role: UserRole) => string
  logout: () => void
}

const SESSION_KEY = 'buscaai.backoffice.session'

const AuthContext = createContext<AuthContextValue | undefined>(undefined)

function loadSession(): Session | null {
  const raw = localStorage.getItem(SESSION_KEY)
  if (!raw) return null
  try {
    return JSON.parse(raw) as Session
  } catch {
    localStorage.removeItem(SESSION_KEY)
    return null
  }
}

function normalizeRole(raw: string): UserRole | null {
  const value = raw.toLowerCase()
  if (value === 'admin' || value === 'administrator') return 'admin'
  if (value === 'ops' || value === 'operations') return 'ops'
  if (value === 'support') return 'support'
  return null
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<Session | null>(() => loadSession())
  const [error, setError] = useState<string | null>(null)
  const [isSubmitting, setIsSubmitting] = useState(false)

  const login = async (payload: { email: string; password: string; fallbackRole: UserRole }) => {
    setError(null)
    setIsSubmitting(true)

    try {
      const result = await authApi.login({ email: payload.email, password: payload.password })
      const role = (result.role ? normalizeRole(result.role) : null) ?? resolveRoleFromToken(result.token) ?? payload.fallbackRole
      const next: Session = {
        userId: result.userId,
        name: result.name,
        email: result.email,
        token: result.token,
        expiresAt: result.expiresAt,
        role,
      }

      localStorage.setItem(SESSION_KEY, JSON.stringify(next))
      setSession(next)
      return roleHomeRoute[role]
    } catch (err) {
      setError(err instanceof ApiError ? (err.errors[0] ?? err.message) : 'Nao foi possivel entrar.')
      throw err
    } finally {
      setIsSubmitting(false)
    }
  }

  const loginWithGoogle = async (payload: { idToken: string; fallbackRole: UserRole }) => {
    setError(null)
    setIsSubmitting(true)

    try {
      const result = await authApi.loginWithGoogle({ idToken: payload.idToken })
      const role = (result.role ? normalizeRole(result.role) : null) ?? resolveRoleFromToken(result.token) ?? payload.fallbackRole
      const next: Session = {
        userId: result.userId,
        name: result.name,
        email: result.email,
        token: result.token,
        expiresAt: result.expiresAt,
        role,
      }

      localStorage.setItem(SESSION_KEY, JSON.stringify(next))
      setSession(next)
      return roleHomeRoute[role]
    } catch (err) {
      setError(err instanceof ApiError ? (err.errors[0] ?? err.message) : 'Nao foi possivel entrar com Google.')
      throw err
    } finally {
      setIsSubmitting(false)
    }
  }

  const loginAs = (role: UserRole) => {
    const next: Session = {
      userId: 'demo-user',
      role,
      email: `${role}@demo.buscaai.local`,
      token: 'demo-token',
      expiresAt: new Date(Date.now() + 60 * 60 * 1000).toISOString(),
      name: role === 'admin' ? 'Joao Silva' : role === 'ops' ? 'Camila Rocha' : 'Pedro Lima',
    }

    localStorage.setItem(SESSION_KEY, JSON.stringify(next))
    setSession(next)
    return roleHomeRoute[role]
  }

  const logout = () => {
    localStorage.removeItem(SESSION_KEY)
    setSession(null)
    setError(null)
  }

  const value = useMemo(
    () => ({ session, error, isSubmitting, login, loginWithGoogle, loginAs, logout }),
    [session, error, isSubmitting],
  )

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}

export function useAuth() {
  const context = useContext(AuthContext)
  if (!context) {
    throw new Error('useAuth deve ser usado dentro de AuthProvider')
  }

  return context
}
