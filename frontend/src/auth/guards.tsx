import { Navigate, Outlet, useLocation } from 'react-router-dom'
import type { Role } from '../api/types'
import { Loading } from '../components/ui'
import { hasAnyRole, homePath, useAuth } from './authContext'

export function RequireRole({ allow }: { allow: 'staff' | 'candidate' | Role[] }) {
  const { status, user, error } = useAuth()
  const location = useLocation()

  if (status === 'loading') return <Loading full />

  if (status === 'error') {
    return (
      <main className="container-narrow center-page">
        <h1 className="page-title">Не удалось определить доступ</h1>
        <p className="muted">{error ?? 'Не удалось проверить права текущего аккаунта.'}</p>
        <p className="muted">Обновите страницу. Если ошибка повторится, проверьте назначение роли и разрешений.</p>
      </main>
    )
  }

  if (!user) {
    return <Navigate to="/login" replace state={{ from: location.pathname + location.search }} />
  }

  const isCandidate = user.roles.includes('Candidate')
  let allowed: boolean

  if (allow === 'candidate') {
    allowed = isCandidate
  } else if (allow === 'staff') {
    allowed = !isCandidate && user.roles.length > 0
  } else {
    allowed = hasAnyRole(user, allow)
  }

  if (!allowed) return <Navigate to={homePath(user)} replace />
  return <Outlet />
}