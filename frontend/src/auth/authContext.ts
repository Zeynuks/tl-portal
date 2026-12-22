import { createContext, useContext } from 'react'
import type { Role } from '../api/types'

export interface AuthUser {
  id: string
  displayName: string
  permissions: string[]
  roles: Role[]
}

export type AuthStatus = 'loading' | 'anon' | 'auth' | 'error'

export interface AuthContextValue {
  status: AuthStatus
  user: AuthUser | null
  error: string | null
  login: (email: string, password: string) => Promise<AuthUser>
  logout: () => Promise<void>
}

export const AuthContext = createContext<AuthContextValue | null>(null)

export function useAuth(): AuthContextValue {
  const value = useContext(AuthContext)
  if (!value) throw new Error('AuthProvider не найден')
  return value
}

export function hasAnyRole(user: AuthUser | null, roles: Role[]): boolean {
  return !!user && user.roles.some((role) => roles.includes(role))
}

export function homePath(user: AuthUser): string {
  if (user.roles.includes('Candidate')) return '/cabinet'
  if (hasAnyRole(user, ['Admin', 'Recruiter'])) return '/app/vacancies'
  if (user.roles.includes('Mentor')) return '/app/applications'
  return '/login'
}