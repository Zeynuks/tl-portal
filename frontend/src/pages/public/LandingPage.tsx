import { homePath, useAuth } from '../../auth/authContext'
import { LinkButton } from '../../components/ui'

const audiences = [
  {
    title: 'Кандидату',
    text: 'Видите свой путь по этапам, общаетесь с рекрутером и ментором в одном чате и загружаете документы без почтовой переписки.',
  },
  {
    title: 'Рекрутеру',
    text: 'Добавляйте кандидатов из любых источников, ведите воронку на доске и оставляйте внутренние комментарии к этапам.',
  },
  {
    title: 'Ментору',
    text: 'Получайте доступ к своим откликам, поддерживайте кандидата в чате и делитесь наблюдениями с командой.',
  },
]

const steps = [
  'Рекрутер находит кандидата и добавляет его на вакансию',
  'Кандидат получает приглашение и активирует доступ',
  'Вместе проходят этапы воронки, общаются в чате',
  'Команда принимает решение, кандидат видит результат',
]

export function LandingPage() {
  const { user } = useAuth()
  return (
    <>
      <section className="hero container">
        <span className="hero-badge">Портал найма для кандидатов и команды</span>
        <h1 className="hero-title">
          Найм без хаоса:
          <br />
          от первого контакта до оффера
        </h1>
        <p className="hero-sub">
          TL Portal собирает воронку, переписку и документы в одном месте. Кандидат всегда знает, что дальше, а команда не теряет ни одного отклика.
        </p>
        <div className="hero-actions">
          <LinkButton to={user ? homePath(user) : '/login'} size="md">
            {user ? 'Открыть портал' : 'Войти в портал'}
          </LinkButton>
          <span className="muted small">Доступ только по приглашению рекрутера</span>
        </div>

        <div className="mock" aria-hidden="true">
          {['Новые', 'Интервью', 'Тестовое', 'Оффер'].map((name, i) => (
            <div key={name} className="mock-col">
              <div className="mock-head">{name}</div>
              {Array.from({ length: 3 - (i % 2) }).map((_, j) => (
                <div key={j} className="mock-card">
                  <span className="mock-line w70" />
                  <span className="mock-line w45" />
                </div>
              ))}
            </div>
          ))}
        </div>
      </section>

      <section className="container section">
        <div className="grid-3">
          {audiences.map((a) => (
            <div key={a.title} className="card feature">
              <h3>{a.title}</h3>
              <p className="muted">{a.text}</p>
            </div>
          ))}
        </div>
      </section>

      <section id="how" className="container section">
        <h2 className="section-title">Как это работает</h2>
        <div className="grid-4">
          {steps.map((s, i) => (
            <div key={s} className="card step-card">
              <span className="step-num">{i + 1}</span>
              <p>{s}</p>
            </div>
          ))}
        </div>
      </section>
    </>
  )
}