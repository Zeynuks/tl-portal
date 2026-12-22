import { useCallback, useEffect, useMemo, useState } from 'react'
import type { ReactNode } from 'react'
import { errorMessage, refreshSession, request, setAuthLostHandler, tokenStore } from '../api/client'
import { AuthContext } from './authContext'
import type { AuthContextValue, AuthUser } from './authContext'

interface State {
  status: 'loading' | 'anon' | 'auth' | 'error'
  user: AuthUser | null
  error: string | null
}

async function resolveUser(): Promise<AuthUser> {
  const { accountId, ...profile } = await request<Omit<AuthUser, 'id'> & { accountId: string }>('/api/me')
  return { id: accountId, ...profile }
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
        const user = await resolveUser()
        if (alive) setState({ status: 'auth', user, error: null })
      } catch (error) {
        if (alive) {
          setState({ status: 'error', user: null, error: errorMessage(error) })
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
      errors: { 401: 'Проверьте почту и пароль.' },
    })

    tokenStore.set(result.accessToken)

    try {
      const user = await resolveUser()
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