import { useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useNavigate, useParams, useSearchParams } from 'react-router-dom'
import { api } from '../../api/endpoints'
import { Button, Field, Notice } from '../../components/ui'
import { useAction } from '../../lib/hooks'

export function ActivatePage() {
  const params = useParams()
  const [search] = useSearchParams()
  const navigate = useNavigate()
  const urlToken = params.token ?? search.get('token') ?? ''
  const [tokenInput, setTokenInput] = useState('')
  const [code, setCode] = useState('')
  const [password, setPassword] = useState('')
  const [confirm, setConfirm] = useState('')
  const action = useAction()

  const token = urlToken || tokenInput.trim()
  const lengthOk = password.length >= 12 && password.length <= 128
  const matches = password === confirm
  const canSubmit = !!token && code.trim().length > 0 && lengthOk && matches

  async function submit(e: FormEvent) {
    e.preventDefault()
    if (!canSubmit) return
    const result = await action.run(() => api.auth.activate({ token, code: code.trim(), password }))
    if (result.ok) navigate('/login', { replace: true, state: { activated: true } })
  }

  return (
    <div className="container-narrow auth-wrap">
      <form className="card auth-card stack" onSubmit={submit}>
        <div>
          <h1 className="page-title">Активация доступа</h1>
          <p className="muted">Введите код из письма и придумайте пароль. Регистрации нет: доступ выдаёт рекрутер.</p>
        </div>
        {!urlToken && (
          <Field label="Токен приглашения" hint="Он есть в ссылке из письма">
            <input className="input" value={tokenInput} onChange={(e) => setTokenInput(e.target.value)} />
          </Field>
        )}
        <Field label="Код из письма">
          <input className="input" inputMode="numeric" autoComplete="one-time-code" value={code} onChange={(e) => setCode(e.target.value)} />
        </Field>
        <Field
          label="Новый пароль"
          hint="От 12 до 128 символов"
          error={password.length > 0 && !lengthOk ? 'Пароль должен быть длиной от 12 до 128 символов' : null}
        >
          <input
            className="input"
            type="password"
            autoComplete="new-password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
          />
        </Field>
        <Field label="Повторите пароль" error={confirm.length > 0 && !matches ? 'Пароли не совпадают' : null}>
          <input
            className="input"
            type="password"
            autoComplete="new-password"
            value={confirm}
            onChange={(e) => setConfirm(e.target.value)}
          />
        </Field>
        {action.error && <Notice tone="error">{action.error}</Notice>}
        <Button type="submit" loading={action.busy} disabled={!canSubmit}>
          Активировать
        </Button>
        <p className="muted small center-text">
          Уже есть доступ? <Link to="/login">Войти</Link>
        </p>
      </form>
    </div>
  )
}