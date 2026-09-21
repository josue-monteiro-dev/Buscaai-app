import { GoogleLogin, GoogleOAuthProvider } from '@react-oauth/google'
import { useEffect, useRef, useState } from 'react'
import { useNavigate } from 'react-router-dom'

import { useAuth } from '../auth/auth-context'
import { roleLabels, type UserRole } from '../auth/roles'
import { authApi } from '../lib/auth-api'

const roleOptions: UserRole[] = ['admin', 'ops', 'support']

export function LoginPage() {
  const navigate = useNavigate()
  const { login, loginWithGoogle, loginAs, error, isSubmitting } = useAuth()
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [fallbackRole, setFallbackRole] = useState<UserRole>('ops')
  const [googleClientId, setGoogleClientId] = useState('')
  const [googleUnavailable, setGoogleUnavailable] = useState(false)
  const [googleButtonWidth, setGoogleButtonWidth] = useState(320)
  const googleButtonSlotRef = useRef<HTMLDivElement | null>(null)

  useEffect(() => {
    let active = true

    const loadClientId = async () => {
      const envClientId = import.meta.env.VITE_GOOGLE_CLIENT_ID
      const apiClientId = await authApi.getGoogleClientId().then((config) => config.clientId).catch(() => '')
      const clientId = envClientId || apiClientId

      if (!clientId) {
        if (!active) return
        setGoogleUnavailable(true)
        return
      }

      if (!active) return
      setGoogleClientId(clientId)
      setGoogleUnavailable(false)
    }

    loadClientId()

    return () => {
      active = false
    }
  }, [fallbackRole, loginWithGoogle, navigate])

  useEffect(() => {
    if (!googleClientId) return
    if (!googleButtonSlotRef.current) return

    const updateWidth = () => {
      const nextWidth = Math.max(220, Math.round(googleButtonSlotRef.current?.clientWidth ?? 320))
      setGoogleButtonWidth(nextWidth)
    }

    updateWidth()

    const observer = new ResizeObserver(() => {
      updateWidth()
    })
    observer.observe(googleButtonSlotRef.current)

    return () => {
      observer.disconnect()
    }
  }, [googleClientId])

  const submit = async () => {
    try {
      const target = await login({ email, password, fallbackRole })
      navigate(target)
    } catch {
      // Error state handled by context.
    }
  }

  return (
    <div className="login-page container-fluid">
      <div className="login-card card border-0 shadow-sm">
        <div className="card-body p-4 p-md-4">
        <p className="eyebrow">BUSCAAÍ BACK OFFICE</p>
        <h1 className="mb-2">Acesso ao painel</h1>
        <p className="login-copy">Use sua conta da API. Enquanto o token ainda nao envia role, selecione o perfil de fallback.</p>

        <div className="field-group mb-3">
          <label htmlFor="email" className="form-label small fw-semibold">E-mail</label>
          <input
            id="email"
            type="email"
            className="form-control"
            value={email}
            onChange={(event) => setEmail(event.target.value)}
            placeholder="voce@buscaai.com"
          />
        </div>

        <div className="field-group mb-3">
          <label htmlFor="password" className="form-label small fw-semibold">Senha</label>
          <input
            id="password"
            type="password"
            className="form-control"
            value={password}
            onChange={(event) => setPassword(event.target.value)}
            placeholder="Sua senha"
          />
        </div>

        <div className="field-group mb-2">
          <label htmlFor="fallbackRole" className="form-label small fw-semibold">Perfil de fallback</label>
          <select id="fallbackRole" className="form-select" value={fallbackRole} onChange={(event) => setFallbackRole(event.target.value as UserRole)}>
            {roleOptions.map((role) => (
              <option key={role} value={role}>{roleLabels[role]}</option>
            ))}
          </select>
        </div>

        {error && <p className="error-text">{error}</p>}

        <div className="login-actions d-grid gap-2 mt-4">
          <button type="button" className="btn btn-primary w-100 py-2 fw-semibold" onClick={submit} disabled={isSubmitting}>
            {isSubmitting ? 'Entrando...' : 'Entrar'}
          </button>
        </div>

        <div className="google-login-block">
          <p className="divider">ou use Google</p>
          {googleClientId ? (
            <GoogleOAuthProvider clientId={googleClientId}>
              <div className="google-button-slot" ref={googleButtonSlotRef}>
                <GoogleLogin
                  width={String(googleButtonWidth)}
                  onSuccess={async (credentialResponse) => {
                    if (!credentialResponse.credential) return
                    try {
                      const target = await loginWithGoogle({ idToken: credentialResponse.credential, fallbackRole })
                      navigate(target)
                    } catch {
                      // Error state handled by context.
                    }
                  }}
                  onError={() => {
                    setGoogleUnavailable(true)
                  }}
                />
              </div>
            </GoogleOAuthProvider>
          ) : null}
          {!googleClientId && !googleUnavailable && <p className="helper-text">Carregando Google...</p>}
          {googleUnavailable && <p className="helper-text">Google nao configurado na API nem no .env.</p>}
        </div>

        <p className="divider">Acesso local de demonstracao</p>
        <div className="login-actions d-grid gap-2 mt-3">
          {roleOptions.map((role) => (
            <button
              type="button"
              key={role}
              className="btn btn-outline-secondary text-start w-100"
              onClick={() => {
                const target = loginAs(role)
                navigate(target)
              }}
            >
              Entrar como {roleLabels[role]}
            </button>
          ))}
        </div>
        </div>
      </div>
    </div>
  )
}
