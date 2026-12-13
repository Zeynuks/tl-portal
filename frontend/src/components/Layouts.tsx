import { Link, Outlet, useLocation, useNavigate } from 'react-router-dom'
import { api } from '../api/endpoints'
import type { Role } from '../api/types'
import { hasAnyRole, homePath, useAuth } from '../auth/authContext'
import { roleLabels } from '../lib/format'
import { useQuery } from '../lib/hooks'
import { Avatar, Button, LinkButton, Logo } from './ui'

interface NavItem {
  to: string
  label: string
  roles?: Role[]
  exact?: boolean
  match?: string
  accent?: boolean
}

function PillNav({ items }: { items: NavItem[] }) {
  const { pathname, hash } = useLocation()
  return (
    <nav className="pill-nav" aria-label="Основная навигация">
      {items.map((item) => {
        const target = item.to.split('#')[0]
        const active = item.to.includes('#')
          ? pathname === target && hash === `#${item.to.split('#')[1]}`
          : item.exact
            ? pathname === target && !hash
            : pathname === target || pathname.startsWith(item.match ?? `${target}/`)
        return (
          <Link
            key={item.to}
            to={item.to}
            className={`pill${active ? ' active' : ''}${item.accent ? ' accent' : ''}`}
            aria-current={active ? 'page' : undefined}
          >
            {item.label}
          </Link>
        )
      })}
    </nav>
  )
}

function Footer() {
  return (
    <footer className="footer">
      <div className="container footer-inner">
        <span>TL Portal · портал для кандидатов и команды найма</span>
      </div>
    </footer>
  )
}

function AppShell({ items, profilePath }: { items: NavItem[]; profilePath: string }) {
  const { user, logout } = useAuth()
  const navigate = useNavigate()
  const isCandidate = hasAnyRole(user, ['Candidate'])
  const profile = useQuery(user && isCandidate ? `profile:${user.id}` : null, () => api.me.profile())
  const visible = items.filter((i) => !i.roles || hasAnyRole(user, i.roles))
  const name = profile.data?.fullName ?? user?.email ?? ''
  const roleText = user ? user.roles.map((r) => roleLabels[r]).join(', ') : ''

  async function exit() {
    await logout()
    navigate('/login', { replace: true })
  }

  return (
    <div className="shell">
      <header className="topbar">
        <div className="container topbar-inner">
          <Logo to={user ? homePath(user) : '/'} />
          <PillNav items={visible} />
          <div className="topbar-right">
            {isCandidate ? (
              <Link to={profilePath} className="user-chip">
                <Avatar name={name} fileId={profile.data?.avatarFileId} isOwnProfile size={34} />
                <span className="user-chip-text">
                  <span className="strong">{name}</span>
                  <span className="muted small">{roleText}</span>
                </span>
              </Link>
            ) : (
              <span className="user-chip" aria-label={name}>
                <Avatar name={name} size={34} />
                <span className="user-chip-text">
                  <span className="strong">{name}</span>
                  <span className="muted small">{roleText}</span>
                </span>
              </span>
            )}
            <Button variant="ghost" size="sm" onClick={exit}>
              Выйти
            </Button>
          </div>
        </div>
      </header>
      <main className="container page">
        <Outlet />
      </main>
      <Footer />
    </div>
  )
}

const staffItems: NavItem[] = [
  { to: '/app/vacancies', label: 'Вакансии', roles: ['Admin', 'Recruiter'] },
  { to: '/app/candidates', label: 'Кандидаты', roles: ['Admin', 'Recruiter'] },
  { to: '/app/applications', label: 'Отклики' },
  { to: '/app/admin/employees', label: 'Администрирование', roles: ['Admin'], match: '/app/admin' },
]

const candidateItems: NavItem[] = [
  { to: '/cabinet', label: 'Мои отклики', exact: true, match: '/cabinet/applications' },
  { to: '/cabinet/documents', label: 'Документы' },
  { to: '/cabinet/profile', label: 'Профиль' },
]

export function StaffLayout() {
  return <AppShell items={staffItems} profilePath="/app/profile" />
}

export function CandidateLayout() {
  return <AppShell items={candidateItems} profilePath="/cabinet/profile" />
}

const publicItems: NavItem[] = [
  { to: '/', label: 'Главная', exact: true },
  { to: '/#how', label: 'Как это работает' },
  { to: '/login', label: 'Войти', accent: true },
]

export function PublicLayout() {
  const { user } = useAuth()
  return (
    <div className="shell">
      <header className="topbar">
        <div className="container topbar-inner">
          <Logo />
          <PillNav items={publicItems} />
          <div className="topbar-right">
            {user && <LinkButton to={homePath(user)}>Открыть портал</LinkButton>}
          </div>
        </div>
      </header>
      <Outlet />
      <Footer />
    </div>
  )
}