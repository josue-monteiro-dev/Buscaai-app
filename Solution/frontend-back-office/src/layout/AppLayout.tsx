import { NavLink, Outlet, useNavigate } from 'react-router-dom'

import { useAuth } from '../auth/auth-context'
import { roleLabels } from '../auth/roles'

export function AppLayout() {
  const navigate = useNavigate()
  const { session, logout } = useAuth()

  if (!session) return null

  const canAccessUsers = session.role === 'admin'
  const canAccessSupport = session.role === 'support' || session.role === 'admin'

  return (
    <div className="shell">
      <aside className="sidebar">
        <div className="brand"><span className="brand-mark">B</span><span>BUSCAAI</span></div>
        <span className="workspace-label">CONTROL ROOM</span>

        <nav className="nav" aria-label="Navegacao principal">
          <NavItem to="/dashboard" label="Dashboard" icon="⌂" />
          <NavItem to="/operations" label="Operacoes" icon="◈" />
          {canAccessSupport && <NavItem to="/support" label="Suporte" icon="◇" />}
          {canAccessUsers && <NavItem to="/users" label="Usuarios" icon="◉" />}
        </nav>

        <div className="sidebar-footer">
          <div className="help-icon">{session.name.charAt(0).toUpperCase()}</div>
          <div>
            <strong>{session.name}</strong>
            <span>{roleLabels[session.role]}</span>
          </div>
        </div>
      </aside>

      <main className="main">
        <header className="topbar">
          <div className="breadcrumb">Back Office <span>/</span> BuscaAi</div>
          <div className="top-actions">
            <button
              className="icon-button"
              type="button"
              onClick={() => {
                logout()
                navigate('/login')
              }}
            >
              ↺
            </button>
            <div className="profile">
              <div className="avatar">{session.name.slice(0, 2).toUpperCase()}</div>
              <div>
                <strong>{session.name}</strong>
                <span>{roleLabels[session.role]}</span>
              </div>
            </div>
          </div>
        </header>

        <Outlet />
      </main>
    </div>
  )
}

function NavItem({ to, label, icon }: { to: string; label: string; icon: string }) {
  return (
    <NavLink
      to={to}
      className={({ isActive }) => `nav-item${isActive ? ' active' : ''}`}
    >
      <span>{icon}</span>
      {label}
    </NavLink>
  )
}
