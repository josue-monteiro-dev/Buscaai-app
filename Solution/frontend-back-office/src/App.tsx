import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom'

import { AuthProvider, useAuth } from './auth/auth-context'
import { RoleGuard } from './components/RoleGuard'
import { AppLayout } from './layout/AppLayout'
import { roleHomeRoute } from './auth/roles'
import { DashboardPage } from './pages/DashboardPage'
import { LoginPage } from './pages/LoginPage'
import { OperationsPage } from './pages/OperationsPage'
import { SupportPage } from './pages/SupportPage'
import { UsersPage } from './pages/UsersPage'
import './App.css'

function App() {
  return (
    <AuthProvider>
      <BrowserRouter>
        <Routes>
          <Route path="/login" element={<LoginRoute />} />
          <Route element={<ProtectedLayout />}>
            <Route path="/" element={<RoleHomeRedirect />} />
            <Route path="/dashboard" element={<DashboardPage />} />
            <Route path="/operations" element={<OperationsPage />} />
            <Route element={<RoleGuard allowed={['support', 'admin']} />}>
              <Route path="/support" element={<SupportPage />} />
            </Route>
            <Route element={<RoleGuard allowed={['admin']} />}>
              <Route path="/users" element={<UsersPage />} />
            </Route>
          </Route>
          <Route path="*" element={<Navigate to="/" replace />} />
        </Routes>
      </BrowserRouter>
    </AuthProvider>
  )
}

function ProtectedLayout() {
  const { session } = useAuth()

  if (!session) {
    return <Navigate to="/login" replace />
  }

  return <AppLayout />
}

function LoginRoute() {
  const { session } = useAuth()

  if (session) {
    return <Navigate to={roleHomeRoute[session.role]} replace />
  }

  return <LoginPage />
}

function RoleHomeRedirect() {
  const { session } = useAuth()

  if (!session) {
    return <Navigate to="/login" replace />
  }

  return <Navigate to={roleHomeRoute[session.role]} replace />
}

export default App
