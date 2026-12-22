import { BriefcaseBusiness, Users, ClipboardList, Settings, FileText, UserRound, type LucideIcon } from 'lucide-react'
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
  icon?: LucideIcon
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
            ? (pathname === target && !hash) || (!!item.match && pathname.startsWith(item.match))
            : pathname === target || pathname.startsWith(item.match ?? `${target}/`)
        return (
          <Link
            key={item.to}
            to={item.to}
            className={`pill${active ? ' active' : ''}${item.accent ? ' accent' : ''}`}
            aria-current={active ? 'page' : undefined}
          >
            {item.icon && <item.icon size={18} aria-hidden />}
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
  const location = useLocation()
  const { user, logout } = useAuth()
  const navigate = useNavigate()
  const isCandidate = hasAnyRole(user, ['Candidate'])
  const profile = useQuery(user && isCandidate ? `profile:${user.id}` : null, () => api.me.profile())
  const visible = items.filter((i) => !i.roles || hasAnyRole(user, i.roles))
  const name = profile.data?.fullName ?? user?.displayName ?? ''
  const roleText = user ? user.roles.map((r) => roleLabels[r]).join(', ') : ''

  async function exit() {
    await logout()
    navigate('/login', { replace: true })
  }

  return (
    <div className={profilePath.startsWith('/app/') ? 'shell portal staff-shell' : 'shell portal'}>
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
        <Outlet key={location.pathname} />
      </main>

    </div>
  )
}

const staffItems: NavItem[] = [
  { to: '/app/vacancies', label: 'Вакансии', icon: BriefcaseBusiness, roles: ['Admin', 'Recruiter'] },
  { to: '/app/candidates', label: 'Кандидаты', icon: Users, roles: ['Admin', 'Recruiter'] },
  { to: '/app/applications', label: 'Отклики', icon: ClipboardList },
  { to: '/app/admin/employees', label: 'Администрирование', icon: Settings, roles: ['Admin'], match: '/app/admin' },
]

const candidateItems: NavItem[] = [
  { to: '/cabinet', label: 'Мои отклики', icon: ClipboardList, exact: true, match: '/cabinet/applications' },
  { to: '/cabinet/documents', label: 'Документы', icon: FileText },
  { to: '/cabinet/profile', label: 'Профиль', icon: UserRound },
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
  const { pathname } = useLocation()
  if (pathname !== '/') return <main><Outlet key={pathname} /></main>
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