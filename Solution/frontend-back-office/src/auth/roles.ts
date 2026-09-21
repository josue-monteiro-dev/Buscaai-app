export type UserRole = 'admin' | 'ops' | 'support'

export const roleLabels: Record<UserRole, string> = {
  admin: 'Administrador',
  ops: 'Operacoes',
  support: 'Suporte',
}

export const roleHomeRoute: Record<UserRole, string> = {
  admin: '/users',
  ops: '/operations',
  support: '/support',
}
