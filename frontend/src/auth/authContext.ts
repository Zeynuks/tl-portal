import { createContext, useContext } from 'react'
import type { Role } from '../api/types'

export interface AuthUser {
  /** AccountId из JWT claim `sub`. */
  id: string
  /** JWT в текущем backend не содержит email; после login берём его из формы. */
  email: string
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

/**
 * JWT backend содержит только sub и sid. Здесь намеренно не пытаемся
 * извлекать из него роли: их в токене нет.
 */
export function userFromToken(token: string, fallbackEmail = ''): AuthUser | null {
  try {
    const part = token.split('.')[1]
    if (!part) return null

    const base64 = part.replace(/-/g, '+').replace(/_/g, '/')
    const padded = base64.padEnd(Math.ceil(base64.length / 4) * 4, '=')
    const bytes = Uint8Array.from(atob(padded), (char) => char.charCodeAt(0))
    const claims = JSON.parse(new TextDecoder().decode(bytes)) as Record<string, unknown>
    const id = typeof claims.sub === 'string' ? claims.sub : ''
    if (!id) return null

    const tokenEmail =
      typeof claims.email === 'string'
        ? claims.email
        : typeof claims.unique_name === 'string'
          ? claims.unique_name
          : ''

    return {
      id,
      email: tokenEmail || fallbackEmail,
      roles: [],
    }
  } catch {
    return null
  }
}