import { Navigate } from 'react-router-dom'
import { Input } from '@/components/ui/input'
import { Button, Field, Notice } from '@/components/ui'
import { useLogin } from '@/features/access/viewmodel/useLogin'

export function LoginPage() {
  const { destination, state, email, setEmail, password, setPassword, action, submit } = useLogin()
  if (destination) return <Navigate to={destination} replace />

  return (
    <div className="container-narrow auth-wrap">
      <form className="card auth-card stack" onSubmit={submit}>
        <header className="flex items-center gap-3">
          <span className="grid size-10 shrink-0 place-items-center rounded-lg bg-primary font-semibold text-white" aria-hidden>TL</span>
          <div>
            <h1 className="page-title">Вход в TL Portal</h1>
            <p className="muted small">Внутренняя система найма компании</p>
          </div>
        </header>
        {state?.activated && <Notice tone="success">Доступ активирован. Теперь можно войти.</Notice>}
        <Field label="Электронная почта *">
          <Input className="input" type="email" placeholder="name@company.ru" autoComplete="username" required value={email} onChange={(e) => setEmail(e.target.value)} />
        </Field>
        <Field label="Пароль *">
          <Input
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