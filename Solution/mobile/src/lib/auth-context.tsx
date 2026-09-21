import { createContext, useCallback, useContext, useEffect, useMemo, useState, type ReactNode } from 'react';

import { ApiError } from '@/lib/api';
import { authApi, type AuthResult, type LoginPayload, type RegisterPayload } from '@/lib/auth-api';
import { secureStorage } from '@/lib/secure-storage';

const SESSION_KEY = 'buscaai.session';

type Session = Pick<AuthResult, 'userId' | 'name' | 'email' | 'token' | 'expiresAt'>;

type AuthContextValue = {
  session: Session | null;
  isLoading: boolean;
  error: string | null;
  login: (payload: LoginPayload) => Promise<void>;
  register: (payload: RegisterPayload) => Promise<void>;
  logout: () => Promise<void>;
};

const AuthContext = createContext<AuthContextValue | undefined>(undefined);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<Session | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    secureStorage
      .getItem(SESSION_KEY)
      .then((stored) => {
        if (stored) {
          setSession(JSON.parse(stored) as Session);
        }
      })
      .finally(() => setIsLoading(false));
  }, []);

  const persist = useCallback(async (result: AuthResult) => {
    const nextSession: Session = {
      userId: result.userId,
      name: result.name,
      email: result.email,
      token: result.token,
      expiresAt: result.expiresAt,
    };
    await secureStorage.setItem(SESSION_KEY, JSON.stringify(nextSession));
    setSession(nextSession);
  }, []);

  const login = useCallback(
    async (payload: LoginPayload) => {
      setError(null);
      try {
        const result = await authApi.login(payload);
        await persist(result);
      } catch (err) {
        setError(err instanceof ApiError ? (err.errors[0] ?? err.message) : 'Não foi possível entrar.');
        throw err;
      }
    },
    [persist],
  );

  const register = useCallback(
    async (payload: RegisterPayload) => {
      setError(null);
      try {
        const result = await authApi.register(payload);
        await persist(result);
      } catch (err) {
        setError(err instanceof ApiError ? (err.errors[0] ?? err.message) : 'Não foi possível cadastrar.');
        throw err;
      }
    },
    [persist],
  );

  const logout = useCallback(async () => {
    await secureStorage.removeItem(SESSION_KEY);
    setSession(null);
  }, []);

  const value = useMemo(
    () => ({ session, isLoading, error, login, register, logout }),
    [session, isLoading, error, login, register, logout],
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth deve ser usado dentro de um AuthProvider.');
  }
  return context;
}
