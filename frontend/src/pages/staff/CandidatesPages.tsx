import { useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { api, asList } from '../../api/endpoints'
import type { Candidate } from '../../api/types'
import { DocumentsPanel } from '../../components/Documents'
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
import { outcomeLabel, outcomeTone } from '../../lib/format'
import { useAction, useDebounced, useQuery } from '../../lib/hooks'

export function CandidateForm({
  onSaved,
  onCancel,
}: {
  onSaved: (candidate: Candidate) => void
  onCancel?: () => void
}) {
  const [firstName, setFirstName] = useState('')
  const [lastName, setLastName] = useState('')
  const [email, setEmail] = useState('')
  const [phone, setPhone] = useState('')
  const [hhProfileUrl, setHhProfileUrl] = useState('')
  const [duplicates, setDuplicates] = useState<Candidate[]>([])
  const action = useAction()

  async function checkDuplicate() {
    const value = email.trim().toLowerCase()
    if (!value) return
    try {
      const result = await api.candidates.list({ email: value, offset: 0, limit: 5 })
      setDuplicates(asList(result).filter((candidate) => candidate.email.toLowerCase() === value))
    } catch {
      setDuplicates([])
    }
  }

  async function submit(event: FormEvent) {
    event.preventDefault()
    const result = await action.run(() => api.candidates.create({
      firstName: firstName.trim(),
      lastName: lastName.trim(),
      email: email.trim(),
      phone: phone.trim() || null,
      hhProfileUrl: hhProfileUrl.trim() || null,
    }))
    if (result.ok) onSaved(result.value)
  }

  return (
    <form className="stack" onSubmit={submit}>
      <div className="form-grid">
        <Field label="Имя">
          <input className="input" required maxLength={120} value={firstName} onChange={(event) => setFirstName(event.target.value)} />
        </Field>
        <Field label="Фамилия">
          <input className="input" required maxLength={120} value={lastName} onChange={(event) => setLastName(event.target.value)} />
        </Field>
        <Field label="Email" hint="По email сервер проверяет наличие кандидата в каталоге">
          <input
            className="input"
            type="email"
            required
            maxLength={254}
            value={email}
            onChange={(event) => setEmail(event.target.value)}
            onBlur={() => void checkDuplicate()}
          />
        </Field>
        <Field label="Телефон">
          <input className="input" type="tel" value={phone} onChange={(event) => setPhone(event.target.value)} />
        </Field>
      </div>
      <Field label="Профиль на hh.ru">
        <input className="input" type="url" placeholder="https://hh.ru/resume/..." value={hhProfileUrl} onChange={(event) => setHhProfileUrl(event.target.value)} />
      </Field>
      {duplicates.length > 0 && (
        <Notice tone="warn">
          Кандидат с таким email уже есть:{' '}
          {duplicates.map((candidate) => (
            <Link key={candidate.id} to={`/app/candidates/${candidate.id}`}>
              {candidate.fullName}
            </Link>
          ))}
          . Можно добавить существующего кандидата на вакансию.
        </Notice>
      )}
      {action.error && <Notice tone="error">{action.error}</Notice>}
      <div className="row">
        <Button type="submit" loading={action.busy}>Создать кандидата</Button>
        {onCancel && <Button variant="ghost" onClick={onCancel}>Отмена</Button>}
      </div>
    </form>
  )
}

export function CandidatesListPage() {
  const [search, setSearch] = useState('')
  const [limit, setLimit] = useState(30)
  const query = useDebounced(search.trim())
  const isExactEmail = /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(query)
  const list = useQuery(JSON.stringify(['candidates', query, isExactEmail]), () =>
    api.candidates.list({ email: isExactEmail ? query : undefined, offset: 0, limit: 100 }),
  )
  const allItems = asList(list.data)
  const filtered = isExactEmail
    ? allItems
    : allItems.filter((candidate) => `${candidate.fullName} ${candidate.email} ${candidate.phone ?? ''}`.toLowerCase().includes(query.toLowerCase()))
  const items = filtered.slice(0, limit)

  return (
    <div className="stack-lg">
      <PageHeader
        title="Кандидаты"
        subtitle="Каталог кандидатов, которых можно связать с откликами"
        actions={<LinkButton to="/app/candidates/new">Новый кандидат</LinkButton>}
      />
      <input
        className="input search"
        placeholder="Поиск по имени, email или телефону (первые 100 записей)"
        value={search}
        onChange={(event) => setSearch(event.target.value)}
        aria-label="Поиск кандидатов"
      />
      {list.loading && <Loading />}
      {list.error && <ErrorBox message={list.error} onRetry={list.reload} />}
      {!list.loading && !list.error && items.length === 0 && <Empty title="Никого не нашли" />}
      {items.length > 0 && (
        <div className="table-wrap card">
          <table className="table">
            <thead>
              <tr><th>Кандидат</th><th>Контакты</th><th>Статус</th></tr>
            </thead>
            <tbody>
              {items.map((candidate) => (
                <tr key={candidate.id}>
                  <td>
                    <Link to={`/app/candidates/${candidate.id}`} className="row strong">
                      <Avatar name={candidate.fullName} size={34} />
                      {candidate.fullName}
                    </Link>
                  </td>
                  <td>
                    <div>{candidate.email}</div>
                    <div className="muted small">{candidate.phone ?? '—'}</div>
                  </td>
                  <td><Badge>{candidate.status}</Badge></td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
      {limit < 100 && filtered.length > limit && <MoreButton shown={items.length} limit={limit} onMore={() => setLimit((current) => Math.min(100, current + 30))} />}
    </div>
  )
}

export function CandidateCreatePage() {
  const navigate = useNavigate()
  return (
    <div className="container-narrow stack-lg">
      <PageHeader title="Новый кандидат" back={{ to: '/app/candidates', label: 'К кандидатам' }} />
      <Card>
        <CandidateForm onSaved={(candidate) => navigate(`/app/candidates/${candidate.id}`)} onCancel={() => navigate('/app/candidates')} />
      </Card>
    </div>
  )
}

export function CandidateDetailPage() {
  const { candidateId = '' } = useParams()
  const candidate = useQuery(`candidate:${candidateId}`, () => api.candidates.get(candidateId))
  const applications = useQuery(`candidate-apps:${candidateId}`, () => api.applications.list({ candidateId, offset: 0, limit: 100 }))
  const [invited, setInvited] = useState(false)
  const invite = useAction()

  async function sendInvite() {
    const result = await invite.run(() => api.candidates.invite(candidateId))
    if (result.ok) setInvited(true)
  }

  if (candidate.loading) return <Loading />
  if (candidate.error) return <ErrorBox message={candidate.error} onRetry={candidate.reload} />
  const person = candidate.data
  if (!person) return null
  const items = asList(applications.data)

  return (
    <div className="stack-lg">
      <PageHeader
        title={person.fullName}
        back={{ to: '/app/candidates', label: 'К кандидатам' }}
        subtitle={person.email}
        actions={
          <>
            <Button variant="soft" onClick={sendInvite} loading={invite.busy}>Пригласить в портал</Button>
            <LinkButton to={`/app/applications/new?candidateId=${person.id}`}>Добавить на вакансию</LinkButton>
          </>
        }
      />
      {invite.error && <Notice tone="error">{invite.error}</Notice>}
      {invited && (
        <Notice tone="success">
          Приглашение отправлено на {person.email}.
          {import.meta.env.DEV && <> Письмо можно посмотреть в <a href="http://localhost:8025" target="_blank" rel="noreferrer">Mailpit</a>.</>}
        </Notice>
      )}
      <div className="grid-2">
        <Card title="О кандидате">
          <dl className="props">
            <dt>Имя</dt><dd>{person.firstName}</dd>
            <dt>Фамилия</dt><dd>{person.lastName}</dd>
            <dt>Телефон</dt><dd>{person.phone ?? '—'}</dd>
            <dt>Профиль hh.ru</dt>
            <dd>{person.hhProfileUrl ? <a href={person.hhProfileUrl} target="_blank" rel="noreferrer">Открыть профиль</a> : '—'}</dd>
            <dt>Статус</dt><dd>{person.status}</dd>
          </dl>
        </Card>
        <Card title="Отклики">
          {applications.loading && <Loading />}
          {applications.error && <ErrorBox message={applications.error} onRetry={applications.reload} />}
          {!applications.loading && items.length === 0 && <p className="muted">Пока не добавлен ни на одну вакансию.</p>}
          <div className="stack-sm">
            {items.map((item) => (
              <Link key={item.id} to={`/app/applications/${item.id}`} className="list-link">
                <div>
                  <div className="strong">{item.vacancyTitle}</div>
                  <div className="muted small">{item.currentStageName}</div>
                </div>
                <Badge tone={outcomeTone(item.outcome)}>{outcomeLabel(item.outcome)}</Badge>
              </Link>
            ))}
          </div>
        </Card>
      </div>
      <Card title="Документы">
        <DocumentsPanel
          cacheKey={`candidate:${candidateId}`}
          load={() => api.candidates.documents(candidateId)}
          upload={(file) => api.candidates.uploadDocument(candidateId, file)}
          downloadDocument={(document) => api.candidates.documentBlob(candidateId, document.id).then((blob) => {
            const url = URL.createObjectURL(blob)
            const link = documentRef(url, document.fileName)
            link.click()
            link.remove()
            window.setTimeout(() => URL.revokeObjectURL(url), 10_000)
          })}
        />
      </Card>
    </div>
  )
}

function documentRef(url: string, fileName: string): HTMLAnchorElement {
  const link = window.document.createElement('a')
  link.href = url
  link.download = fileName
  window.document.body.appendChild(link)
  return link
}