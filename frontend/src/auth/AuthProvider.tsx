import { useCallback, useEffect, useMemo, useState } from 'react'
import type { ReactNode } from 'react'
import { ApiError, refreshSession, request, setAuthLostHandler, tokenStore } from '../api/client'
import { AuthContext, userFromToken } from './authContext'
import type { AuthContextValue, AuthUser } from './authContext'

interface State {
  status: 'loading' | 'anon' | 'auth' | 'error'
  user: AuthUser | null
  error: string | null
}

/**
 * Проверяет endpoint, доступ к которому ограничен конкретным разрешением.
 * 403 — ожидаемый ответ для роли без разрешения.
 * 404 разрешаем считать успешной проверкой только для профиля кандидата:
 * endpoint защищён OwnCandidateProfile, а 404 может означать отсутствие профиля.
 */
async function canAccess(path: string, notFoundMeansAllowed = false): Promise<boolean> {
  try {
    await request<unknown>(path)
    return true
  } catch (error) {
    if (error instanceof ApiError) {
      if (error.status === 403) return false
      if (notFoundMeansAllowed && error.status === 404) return true
    }
    throw error
  }
}

/**
 * В текущем API нет endpoint-а, возвращающего роли текущего аккаунта.
 * Поэтому определяем роль по уже существующим permission endpoint-ам.
 */
async function resolveUser(token: string, fallbackEmail = ''): Promise<AuthUser> {
  const user = userFromToken(token, fallbackEmail)
  if (!user) throw new Error('Сервер вернул некорректный access token.')

  // RolePermissionsController дополнительно проверяет роль Admin внутри сервиса.
  if (await canAccess('/api/roles')) {
    return { ...user, roles: ['Admin'] }
  }

  // Этот endpoint защищён OwnCandidateProfile и относится только к кандидатам.
  if (await canAccess('/api/me/profile', true)) {
    return { ...user, roles: ['Candidate'] }
  }

  // VacancyManage предоставлен Admin и Recruiter. Admin уже проверен выше.
  if (await canAccess('/api/vacancies?offset=0&limit=1')) {
    return { ...user, roles: ['Recruiter'] }
  }

  // ApplicationView предоставлен Admin, Recruiter и Mentor.
  // Предыдущие проверки уже исключили Admin и Recruiter.
  if (await canAccess('/api/applications?offset=0&limit=1')) {
    return { ...user, roles: ['Mentor'] }
  }

  throw new Error(
    'Не удалось определить роль аккаунта по доступным разрешениям. Проверьте назначение роли и разрешений в базе данных.',
  )
}

function errorText(error: unknown): string {
  if (error instanceof ApiError) return error.message
  if (error instanceof Error) return error.message
  return 'Не удалось проверить сессию. Обновите страницу или войдите заново.'
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [state, setState] = useState<State>({ status: 'loading', user: null, error: null })

  useEffect(() => {
    let alive = true

    setAuthLostHandler(() => {
      tokenStore.set(null)
      setState({ status: 'anon', user: null, error: null })
    })

    void refreshSession().then(async (token) => {
      if (!alive) return

      if (!token) {
        setState({ status: 'anon', user: null, error: null })
        return
      }

      try {
        const user = await resolveUser(token)
        if (alive) setState({ status: 'auth', user, error: null })
      } catch (error) {
        if (alive) {
          setState({ status: 'error', user: null, error: errorText(error) })
        }
      }
    })

    return () => {
      alive = false
      setAuthLostHandler(null)
    }
  }, [])

  const login = useCallback(async (email: string, password: string) => {
    const result = await request<{ accessToken: string }>('/api/auth/login', {
      method: 'POST',
      body: { email, password },
    })

    tokenStore.set(result.accessToken)

    try {
      const user = await resolveUser(result.accessToken, email)
      setState({ status: 'auth', user, error: null })
      return user
    } catch (error) {
      tokenStore.set(null)
      setState({ status: 'anon', user: null, error: null })
      throw error
    }
  }, [])

  const logout = useCallback(async () => {
    try {
      await request('/api/auth/logout', { method: 'POST' })
    } finally {
      tokenStore.set(null)
      setState({ status: 'anon', user: null, error: null })
    }
  }, [])

  const value = useMemo<AuthContextValue>(
    () => ({
      status: state.status,
      user: state.user,
      error: state.error,
      login,
      logout,
    }),
    [state, login, logout],
  )

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}