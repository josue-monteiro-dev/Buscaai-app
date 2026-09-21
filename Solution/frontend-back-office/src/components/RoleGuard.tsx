import { Navigate, Outlet } from 'react-router-dom'

import { useAuth } from '../auth/auth-context'
import { type UserRole } from '../auth/roles'

export function RoleGuard({ allowed }: { allowed: UserRole[] }) {
  const { session } = useAuth()

  if (!session) {
    return <Navigate to="/login" replace />
  }

  if (!allowed.includes(session.role)) {
    return <Navigate to="/" replace />
  }

  return <Outlet />
}
