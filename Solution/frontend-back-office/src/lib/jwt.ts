import type { UserRole } from '../auth/roles'

type JwtPayload = Record<string, unknown>

function decodePayload(token: string): JwtPayload | null {
  const parts = token.split('.')
  if (parts.length < 2) return null

  try {
    const base64 = parts[1].replace(/-/g, '+').replace(/_/g, '/')
    const padded = base64 + '='.repeat((4 - (base64.length % 4)) % 4)
    const json = atob(padded)
    return JSON.parse(json) as JwtPayload
  } catch {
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

export function resolveRoleFromToken(token: string): UserRole | null {
  const payload = decodePayload(token)
  if (!payload) return null

  const candidates: unknown[] = [
    payload.role,
    payload.roles,
    payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'],
  ]

  for (const candidate of candidates) {
    if (typeof candidate === 'string') {
      const role = normalizeRole(candidate)
      if (role) return role
    }

    if (Array.isArray(candidate)) {
      for (const item of candidate) {
        if (typeof item === 'string') {
          const role = normalizeRole(item)
          if (role) return role
        }
      }
    }
  }

  return null
}
