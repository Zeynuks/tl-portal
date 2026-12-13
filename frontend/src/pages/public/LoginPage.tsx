import { useState } from 'react'
import type { FormEvent } from 'react'
import { Navigate, useLocation } from 'react-router-dom'
import { homePath, useAuth } from '../../auth/authContext'
import { Button, Field, Notice } from '../../components/ui'
import { useAction } from '../../lib/hooks'

export function LoginPage() {
  const { user, login } = useAuth()
  const location = useLocation()
  const state = location.state as { from?: string; activated?: boolean } | null
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const action = useAction()

  if (user) return <Navigate to={state?.from ?? homePath(user)} replace />

  async function submit(e: FormEvent) {
    e.preventDefault()
    await action.run(() => login(email.trim(), password))
  }

  return (
    <div className="container-narrow auth-wrap">
      <form className="card auth-card stack" onSubmit={submit}>
        <div>
          <h1 className="page-title">Вход в портал</h1>
          <p className="muted">Используйте почту, на которую пришло приглашение.</p>
        </div>
        {state?.activated && <Notice tone="success">Доступ активирован. Теперь можно войти.</Notice>}
        <Field label="Email">
          <input className="input" type="email" autoComplete="username" required value={email} onChange={(e) => setEmail(e.target.value)} />
        </Field>
        <Field label="Пароль">
          <input
            className="input"
            type="password"
            autoComplete="current-password"
            required
            value={password}
            onChange={(e) => setPassword(e.target.value)}
          />
        </Field>
        {action.error && <Notice tone="error">{action.error}</Notice>}
        <Button type="submit" loading={action.busy}>
          Войти
        </Button>
      </form>
    </div>
  )
}