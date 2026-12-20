import { Link } from 'react-router-dom'
import { Input } from '@/components/ui/input'
import { Button, Field, Notice } from '@/components/ui'
import { useActivate } from '@/features/access/viewmodel/useActivate'

export function ActivatePage() {
  const { urlToken, tokenInput, setTokenInput, code, setCode, password, setPassword, confirm, setConfirm, lengthOk, matches, canSubmit, action, submit } = useActivate()

  return (
    <div className="container-narrow auth-wrap">
      <form className="card auth-card stack" onSubmit={submit}>
        <header className="flex items-center gap-3">
          <span className="grid size-10 shrink-0 place-items-center rounded-lg bg-primary font-semibold text-white" aria-hidden>TL</span>
          <div>
            <h1 className="page-title">Активация аккаунта</h1>
            <p className="muted small">Введите код из письма и придумайте пароль.</p>
          </div>
        </header>
        {!urlToken && (
          <Field label="Токен приглашения" hint="Он есть в ссылке из письма">
            <Input className="input" value={tokenInput} onChange={(e) => setTokenInput(e.target.value)} />
          </Field>
        )}
        <Field label="Код из письма">
          <Input className="input" inputMode="numeric" autoComplete="one-time-code" value={code} onChange={(e) => setCode(e.target.value)} />
        </Field>
        <Field
          label="Новый пароль"
          hint="От 12 до 128 символов"
          error={password.length > 0 && !lengthOk ? 'Пароль должен быть длиной от 12 до 128 символов' : null}
        >
          <Input
            className="input"
            type="password"
            autoComplete="new-password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
          />
        </Field>
        <Field label="Повторите пароль" error={confirm.length > 0 && !matches ? 'Пароли не совпадают' : null}>
          <Input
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