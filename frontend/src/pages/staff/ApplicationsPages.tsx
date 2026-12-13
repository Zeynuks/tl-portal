import { useState } from 'react'
import { Link, useNavigate, useSearchParams } from 'react-router-dom'
import { api, asList } from '../../api/endpoints'
import type { Candidate } from '../../api/types'
import { hasAnyRole, useAuth } from '../../auth/authContext'
import {
  Avatar,
  Badge,
  Button,
  Card,
  Empty,
  ErrorBox,
  Field,
  LinkButton,
  Loading,
  MoreButton,
  Notice,
  PageHeader,
} from '../../components/ui'
import { isOpenOutcome, labelOf, outcomeLabel, outcomeTone, vacancyStatusLabels } from '../../lib/format'
import { useAction, useDebounced, useQuery } from '../../lib/hooks'

export function ApplicationsListPage() {
  const { user } = useAuth()
  const canCreate = hasAnyRole(user, ['Admin', 'Recruiter'])
  const [search, setSearch] = useState('')
  const [status, setStatus] = useState('')
  const [vacancyId, setVacancyId] = useState('')
  const [limit, setLimit] = useState(30)
  const q = useDebounced(search.trim())
  const vacancies = useQuery(canCreate ? 'vacancies-all' : null, () => api.vacancies.list({ offset: 0, limit: 100 }))
  const list = useQuery(JSON.stringify(['applications', vacancyId, limit]), () =>
    api.applications.list({ vacancyId: vacancyId || undefined, offset: 0, limit }),
  )
  const canViewEmployeeDirectory = hasAnyRole(user, ['Admin'])
  const employees = useQuery(canViewEmployeeDirectory ? 'employees:application-list' : null, () => api.employees.list({ offset: 0, limit: 100 }))
  const employeeById = new Map(asList(employees.data).map((employee) => [employee.id, employee.fullName]))
  const rawItems = asList(list.data)
  const items = rawItems
    .filter((application) => {
      const normalized = (application.outcome ?? '').toLowerCase()
      if (status === 'active' && !isOpenOutcome(application.outcome)) return false
      if (status === 'hired' && normalized !== 'hired') return false
      if (status === 'rejected' && normalized !== 'rejected') return false
      return !q || application.candidateName.toLowerCase().includes(q.toLowerCase())
    })
    .map((application) => ({
      ...application,
      recruiterName: application.recruiterId ? employeeById.get(application.recruiterId) ?? 'Назначен' : undefined,
      mentorName: application.mentorId ? employeeById.get(application.mentorId) ?? 'Назначен' : undefined,
    }))

  return (
    <div className="stack-lg">
      <PageHeader
        title="Отклики"
        subtitle={canCreate ? 'Все кандидаты в процессе найма' : 'Отклики, где вы назначены ментором'}
        actions={canCreate ? <LinkButton to="/app/applications/new">Новый отклик</LinkButton> : undefined}
      />
      <div className="filters">
        <input className="input" placeholder="Поиск по кандидату" value={search} onChange={(e) => setSearch(e.target.value)} />
        <select className="select" value={status} onChange={(e) => setStatus(e.target.value)}>
          <option value="">Любой статус</option>
          <option value="active">В процессе</option>
          <option value="hired">Приняты</option>
          <option value="rejected">Отказ</option>
        </select>
        {canCreate && (
          <select className="select" value={vacancyId} onChange={(e) => setVacancyId(e.target.value)}>
            <option value="">Все вакансии</option>
            {asList(vacancies.data).map((v) => (
              <option key={v.id} value={v.id}>
                {v.title}
              </option>
            ))}
          </select>
        )}
      </div>

      {list.loading && <Loading />}
      {list.error && <ErrorBox message={list.error} onRetry={list.reload} />}
      {!list.loading && !list.error && items.length === 0 && <Empty title="Откликов не найдено" />}
      {items.length > 0 && (
        <div className="table-wrap card">
          <table className="table">
            <thead>
              <tr>
                <th>Кандидат</th>
                <th>Вакансия</th>
                <th>Этап</th>
                <th>Рекрутер / ментор</th>
                <th>Последовательность</th>
              </tr>
            </thead>
            <tbody>
              {items.map((a) => (
                <tr key={a.id}>
                  <td>
                    <Link to={`/app/applications/${a.id}`} className="row strong">
                      <Avatar name={a.candidateName} size={34} />
                      {a.candidateName}
                    </Link>
                  </td>
                  <td>{a.vacancyTitle}</td>
                  <td>
                    <div className="row wrap">
                      <span>{a.currentStageName ?? '—'}</span>
                      <Badge tone={outcomeTone(a.outcome)}>{outcomeLabel(a.outcome)}</Badge>
                    </div>
                  </td>
                  <td>
                    <div>{a.recruiterName ?? '—'}</div>
                    <div className="muted small">{a.mentorName ?? 'ментор не назначен'}</div>
                  </td>
                  <td>{a.sequenceNumber}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
      {limit < 100 && <MoreButton shown={rawItems.length} limit={limit} onMore={() => setLimit((l) => Math.min(100, l + 30))} />}
    </div>
  )
}

function CandidatePicker({ value, onChange }: { value: Candidate | null; onChange: (c: Candidate | null) => void }) {
  const [search, setSearch] = useState('')
  const q = useDebounced(search.trim())
  const isExactEmail = /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(q)
  const result = useQuery(isExactEmail ? `candidate-pick:${q}` : null, () =>
    api.candidates.list({ email: q, offset: 0, limit: 8 }),
  )

  if (value) {
    return (
      <div className="picked">
        <Avatar name={value.fullName} size={38} />
        <div className="grow">
          <div className="strong">{value.fullName}</div>
          <div className="muted small">{value.email}</div>
        </div>
        <Button variant="ghost" size="sm" onClick={() => onChange(null)}>
          Изменить
        </Button>
      </div>
    )
  }

  const found = asList(result.data)
  return (
    <div className="stack-sm">
      <input
        className="input"
        placeholder="Введите полный email кандидата"
        value={search}
        onChange={(e) => setSearch(e.target.value)}
      />
      {result.loading && <Loading />}
      {result.error && <Notice tone="error">Не удалось найти кандидата: {result.error}</Notice>}
      {isExactEmail && !result.loading && found.length === 0 && (
        <p className="muted small">
          Кандидат с таким email не найден. Проверьте адрес или <Link to="/app/candidates/new">создайте кандидата</Link>
        </p>
      )}
      {!isExactEmail && q.length > 0 && <p className="muted small">Введите полный email в формате name@example.com.</p>}
      {found.map((c) => (
        <button key={c.id} type="button" className="list-link" onClick={() => onChange(c)}>
          <div>
            <div className="strong">{c.fullName}</div>
            <div className="muted small">{c.email}</div>
          </div>
        </button>
      ))}
    </div>
  )
}

export function ApplicationCreatePage() {
  const navigate = useNavigate()
  const [params] = useSearchParams()
  const presetCandidate = params.get('candidateId')
  const [picked, setPicked] = useState<Candidate | null>(null)
  const [vacancyId, setVacancyId] = useState(params.get('vacancyId') ?? '')
  const preset = useQuery(presetCandidate ? `candidate:${presetCandidate}` : null, () => api.candidates.get(presetCandidate ?? ''))
  const vacancies = useQuery('vacancies-all', () => api.vacancies.list({ offset: 0, limit: 100 }))
  const action = useAction()
  const candidate = picked ?? preset.data ?? null
  const availableVacancies = asList(vacancies.data).filter((vacancy) => vacancy.status.toLowerCase() === 'open')
  const presetLoading = !!presetCandidate && preset.loading && !picked

  const selectedVacancyIsOpen = availableVacancies.some((vacancy) => vacancy.id === vacancyId)

  async function submit() {
    if (!candidate || !selectedVacancyIsOpen || action.busy) return
    const result = await action.run(() =>
      api.applications.create({ candidateEmail: candidate.email, vacancyId }),
    )
    if (result.ok) navigate(`/app/applications/${result.value.id}`)
  }

  return (
    <div className="container-narrow stack-lg">
      <PageHeader title="Новый отклик" back={{ to: '/app/applications', label: 'К откликам' }} subtitle="Добавьте кандидата на вакансию. Приглашение в портал можно отправить на следующем шаге." />
      <Card>
        <div className="stack">
          <Field label="Кандидат">
            {presetLoading ? <Loading /> : <CandidatePicker value={candidate} onChange={setPicked} />}
            {preset.error && <Notice tone="error">Не удалось загрузить выбранного кандидата: {preset.error}</Notice>}
          </Field>
          <Field label="Вакансия">
            <select
              className="select"
              value={vacancyId}
              onChange={(e) => setVacancyId(e.target.value)}
              disabled={vacancies.loading || availableVacancies.length === 0}
            >
              <option value="">{vacancies.loading ? 'Загрузка вакансий…' : 'Выберите вакансию'}</option>
              {availableVacancies.map((v) => (
                <option key={v.id} value={v.id}>
                  {v.title} · {labelOf(vacancyStatusLabels, v.status)}
                </option>
              ))}
            </select>
            {vacancies.error && <Notice tone="error">Не удалось загрузить вакансии: {vacancies.error}</Notice>}
            {!vacancies.loading && !vacancies.error && availableVacancies.length === 0 && (
              <span className="muted small">Нет открытых вакансий. Отклик можно создать только на открытую вакансию.</span>
            )}
          </Field>
          {action.error && <Notice tone="error">{action.error}</Notice>}
          <div className="row">
            <Button onClick={submit} loading={action.busy} disabled={!candidate || !selectedVacancyIsOpen || presetLoading || vacancies.loading}>
              Создать отклик
            </Button>
            <LinkButton to="/app/applications" variant="ghost">
              Отмена
            </LinkButton>
          </div>
        </div>
      </Card>
    </div>
  )
}