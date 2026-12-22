import { collectPages } from '@/api/pages'
import { useApplications } from '@/features/directories/viewmodel/useDirectories'
import { Input } from '@/components/ui/input'
import { Table, TableHeader, TableBody, TableRow, TableHead, TableCell } from '@/components/ui/table'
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
import { labelOf, outcomeLabel, outcomeTone, vacancyStatusLabels } from '../../lib/format'
import { useAction, useDebounced, useQuery } from '../../lib/hooks'

export function ApplicationsListPage() {
  const { user } = useAuth()
  const canCreate = hasAnyRole(user, ['Admin', 'Recruiter'])
  const { list, vacancies, search, status, vacancyId, items, limit, hasMore, setSearch, setStatus, setVacancyId, more } =
    useApplications(canCreate, hasAnyRole(user, ['Admin']))

  return (
    <div className="stack-lg">
      <PageHeader
        title="Отклики"
        subtitle={canCreate ? 'Все кандидаты в процессе найма' : 'Отклики, где вы назначены ментором'}
        actions={canCreate ? <LinkButton to="/app/applications/new">Новый отклик</LinkButton> : undefined}
      />
      <div className="filters">
        <Input className="input" aria-label="Поиск по кандидату" placeholder="Поиск по кандидату" value={search} onChange={(e) => setSearch(e.target.value)} />
        <select aria-label="Статус отклика" className="select" value={status} onChange={(e) => setStatus(e.target.value)}>
          <option value="">Любой статус</option>
          <option value="active">В процессе</option>
          <option value="hired">Приняты</option>
          <option value="rejected">Отказ</option>
        </select>
        {canCreate && (
          <select aria-label="Вакансия" className="select" value={vacancyId} onChange={(e) => setVacancyId(e.target.value)}>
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
          <Table className="table">
            <TableHeader>
              <TableRow>
                <TableHead>Кандидат</TableHead>
                <TableHead>Вакансия</TableHead>
                <TableHead>Этап</TableHead>
                <TableHead>Рекрутер / ментор</TableHead>
                <TableHead>Последовательность</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {items.map((a) => (
                <TableRow key={a.id}>
                  <TableCell>
                    <Link to={`/app/applications/${a.id}`} className="row strong">
                      <Avatar name={a.candidateName} size={34} />
                      {a.candidateName}
                    </Link>
                  </TableCell>
                  <TableCell>{a.vacancyTitle}</TableCell>
                  <TableCell>
                    <div className="row wrap">
                      <span>{a.currentStageName ?? '—'}</span>
                      <Badge tone={outcomeTone(a.outcome)}>{outcomeLabel(a.outcome)}</Badge>
                    </div>
                  </TableCell>
                  <TableCell>
                    <div>{a.recruiterName ?? '—'}</div>
                    <div className="muted small">{a.mentorName ?? 'ментор не назначен'}</div>
                  </TableCell>
                  <TableCell>{a.sequenceNumber}</TableCell>
                </TableRow>
              ))}
            </TableBody>
          </Table>
        </div>
      )}
      {hasMore && <MoreButton shown={items.length} limit={limit} onMore={more} />}
    </div>
  )
}

function CandidatePicker({ value, onChange }: { value: Candidate | null; onChange: (c: Candidate | null) => void }) {
  const [search, setSearch] = useState('')
  const q = useDebounced(search.trim())
  const isExactEmail = q === search.trim() && /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(q)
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
      <Input
        className="input"
        aria-label="Email кандидата" placeholder="Введите полный email кандидата"
        value={search}
        onChange={(e) => setSearch(e.target.value)}
      />
      {result.loading && <Loading />}
      {result.error && <Notice tone="error">Не удалось найти кандидата: {result.error}</Notice>}
      {isExactEmail && !result.loading && !result.error && found.length === 0 && (
        <p className="muted small">
          Кандидат с таким email не найден. Проверьте адрес или <Link to="/app/candidates/new">создайте кандидата</Link>
        </p>
      )}
      {!isExactEmail && q.length > 0 && <p className="muted small">Введите полный email в формате name@example.com.</p>}
      {found.map((c) => c.status === 'Blocked' ? (
        <Notice key={c.id} tone="warn">
          Аккаунт кандидата <Link to={`/app/candidates/${c.id}`}>{c.fullName}</Link> заблокирован. Выберите другого кандидата.
        </Notice>
      ) : (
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
  const [picked, setPicked] = useState<Candidate | null | undefined>(undefined)
  const [vacancyId, setVacancyId] = useState(params.get('vacancyId') ?? '')
  const preset = useQuery(presetCandidate ? `candidate:${presetCandidate}` : null, () => api.candidates.get(presetCandidate ?? ''))
  const vacancies = useQuery('vacancies-all', signal => collectPages(api.vacancies.list, signal))
  const action = useAction()
  const candidate = picked === undefined ? preset.data ?? null : picked
  const availableVacancies = asList(vacancies.data).filter((vacancy) => vacancy.status.toLowerCase() === 'open')
  const presetLoading = !!presetCandidate && preset.loading && picked === undefined

  const selectedVacancyIsOpen = availableVacancies.some((vacancy) => vacancy.id === vacancyId)

  const sources = useQuery('application-sources', api.applications.sources)
  const mentors = useQuery('application-mentors', signal => collectPages(api.applications.mentors, signal))
  const recruiters = useQuery(selectedVacancyIsOpen ? `assigned:${vacancyId}` : null,
    () => api.applications.recruiters(vacancyId))
  const [sourceId, setSourceId] = useState('')
  const [mentorEmployeeId, setMentor] = useState('')
  const [recruiterEmployeeId, setRecruiter] = useState('')
  const blocked = candidate?.status === 'Blocked'
  const existing = useQuery(candidate && !blocked && selectedVacancyIsOpen ? `existing:${candidate.id}:${vacancyId}` : null,
    () => api.applications.list({ candidateId: candidate?.id, vacancyId, limit: 1 }))
  const duplicate = existing.data?.[0]
  const ready = !blocked && !existing.loading && !duplicate && selectedVacancyIsOpen && sources.data?.some(s => s.id === sourceId)
    && mentors.data?.some(m => m.employeeId === mentorEmployeeId)
    && recruiters.data?.some(r => r.employeeId === recruiterEmployeeId)

  async function submit() {
    if (!candidate || !ready || action.busy) return
    const result = await action.run(() =>
      api.applications.create({ candidateEmail: candidate.email, vacancyId, sourceId, recruiterEmployeeId, mentorEmployeeId }),
    )
    if (result.ok) navigate(`/app/applications/${result.value.id}`)
  }

  return (
    <div className="container-narrow stack-lg">
      <PageHeader title="Новый отклик" back={{ to: '/app/applications', label: 'К откликам' }} subtitle="Добавьте кандидата на вакансию. Приглашение в портал можно отправить на следующем шаге." />
      <Card>
        <form className="stack" onChange={() => action.setError(null)} onSubmit={event => { event.preventDefault(); void submit() }}>
          <Field label="Кандидат">
            {presetLoading ? <Loading /> : <CandidatePicker value={candidate} onChange={value => { action.setError(null); setPicked(value) }} />}
            {blocked && <Notice tone="warn">Аккаунт заблокирован. Выберите другого кандидата.</Notice>}
            {preset.error && <Notice tone="error">Не удалось загрузить выбранного кандидата: {preset.error}</Notice>}
          </Field>
          <Field label="Вакансия">
            <select
              className="select"
              value={vacancyId}
              onChange={(e) => {
                setVacancyId(e.target.value)
                setRecruiter('')
              }}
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
          {existing.loading && <Loading />}
          {existing.error && <Notice tone="warn">Не удалось проверить наличие отклика. {existing.error}</Notice>}
          {duplicate && (
            <Notice tone="warn">
              Кандидат уже добавлен на эту вакансию. <Link to={`/app/applications/${duplicate.id}`}>Открыть отклик</Link>
            </Notice>
          )}
          <Field label="Источник отклика">
            <select className="select" value={sourceId} onChange={event => setSourceId(event.target.value)} disabled={!sources.data?.length}>
              <option value="">{sources.loading ? 'Загрузка…' : 'Выберите из списка'}</option>
              {sources.data?.map(item => <option key={item.id} value={item.id}>{item.name}</option>)}
            </select>
            {sources.data?.length === 0 && <span className="muted small">Нет доступных источников</span>}
            {sources.error && <ErrorBox message={sources.error} onRetry={sources.reload} />}
          </Field>
          <Field label="Ответственный рекрутер">
            <select className="select" value={recruiterEmployeeId} onChange={event => setRecruiter(event.target.value)} disabled={!recruiters.data?.length}>
              <option value="">{recruiters.loading ? 'Загрузка…' : 'Выберите из списка'}</option>
              {recruiters.data?.map(item => <option key={item.employeeId} value={item.employeeId}>{item.displayName}</option>)}
            </select>
            {recruiters.data?.length === 0 && <span className="muted small">На вакансию не назначен рекрутер</span>}
            {recruiters.error && <ErrorBox message={recruiters.error} onRetry={recruiters.reload} />}
          </Field>
          <Field label="Ментор">
            <select className="select" value={mentorEmployeeId} onChange={event => setMentor(event.target.value)} disabled={!mentors.data?.length}>
              <option value="">{mentors.loading ? 'Загрузка…' : 'Выберите из списка'}</option>
              {mentors.data?.map(item => <option key={item.employeeId} value={item.employeeId}>{item.fullName}</option>)}
            </select>
            {mentors.data?.length === 0 && <span className="muted small">Нет доступных менторов</span>}
            {mentors.error && <ErrorBox message={mentors.error} onRetry={mentors.reload} />}
          </Field>
          {action.error && <Notice tone="error">{action.error}</Notice>}
          <div className="row">
            <Button type="submit" loading={action.busy} disabled={!candidate || !ready || presetLoading || vacancies.loading}>
              Создать отклик
            </Button>
            <LinkButton to="/app/applications" variant="ghost">
              Отмена
            </LinkButton>
          </div>
        </form>
      </Card>
    </div>
  )
}