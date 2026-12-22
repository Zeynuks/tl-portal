import { CandidateAccess } from '@/features/candidates/view/CandidateAccess'
import { CandidateRemoval } from '@/features/candidates/view/CandidateRemoval'
import { InvitationActions } from '@/features/candidates/view/InvitationActions'
import { accountLabel } from '@/features/candidates/model/invitation'
import { collectPages } from '@/api/pages'
import { useCandidates } from '@/features/directories/viewmodel/useDirectories'
import { Input } from '@/components/ui/input'
import { Table, TableHeader, TableBody, TableRow, TableHead, TableCell } from '@/components/ui/table'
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
  Modal,
  Notice,
  PageHeader,
} from '../../components/ui'
import { outcomeLabel, outcomeTone } from '../../lib/format'
import { useAction, useDebounced, useQuery } from '../../lib/hooks'

export function CandidateForm({
  initial,
  onSaved,
  onCancel,
}: {
  initial?: Candidate
  onSaved: (candidate: Candidate) => void
  onCancel?: () => void
}) {
  const [firstName, setFirstName] = useState(initial?.firstName ?? '')
  const [lastName, setLastName] = useState(initial?.lastName ?? '')
  const [email, setEmail] = useState(initial?.email ?? '')
  const [phone, setPhone] = useState(initial?.phone ?? '')
  const [hhProfileUrl, setHhProfileUrl] = useState(initial?.hhProfileUrl ?? '')
  const action = useAction()
  const address = email.trim().toLowerCase()
  const checkedEmail = useDebounced(address)
  const matches = useQuery(!initial && checkedEmail === address && address.includes('@') ? address : null,
    () => api.candidates.list({ email: address, offset: 0, limit: 5 }))
  const duplicates = (matches.data ?? []).filter(c => c.email.toLowerCase() === address)

  const checking = address !== checkedEmail || matches.loading
  const blocked = checking || duplicates.length > 0 || action.busy

  async function submit(event: FormEvent) {
    event.preventDefault()
    if (blocked) return
    const details = {
      firstName: firstName.trim(),
      lastName: lastName.trim(),
      phone: phone.trim() || null,
      hhProfileUrl: hhProfileUrl.trim() || null,
    }
    const result = await action.run(() => initial
      ? api.candidates.update(initial.id, details)
      : api.candidates.create({ ...details, email: address }))
    if (result.ok) onSaved(result.value)
  }

  return (
    <form className="stack" onSubmit={submit}>
      <div className="form-grid">
        <Field label="Имя">
          <Input className="input" required maxLength={120} value={firstName} onChange={(event) => setFirstName(event.target.value)} />
        </Field>
        <Field label="Фамилия">
          <Input className="input" required maxLength={120} value={lastName} onChange={(event) => setLastName(event.target.value)} />
        </Field>
        <Field label="Email" hint={initial ? 'Email аккаунта изменить нельзя' : 'По email сервер проверяет наличие кандидата в каталоге'}>
          <Input
            className="input"
            type="email"
            disabled={!!initial}
            required
            maxLength={254}
            value={email}
            onChange={(event) => { action.setError(null); setEmail(event.target.value) }}
          />
        </Field>
        <Field label="Телефон">
          <Input className="input" type="tel" value={phone} onChange={(event) => setPhone(event.target.value)} />
        </Field>
      </div>
      <Field label="Профиль на hh.ru">
        <Input className="input" type="url" placeholder="https://hh.ru/resume/..." value={hhProfileUrl} onChange={(event) => setHhProfileUrl(event.target.value)} />
      </Field>
      {duplicates.length > 0 && (
        <Notice tone="warn">
          Кандидат с таким email уже есть:{' '}
          {duplicates.map((candidate) => (
            <Link key={candidate.id} to={`/app/candidates/${candidate.id}`}>
              {candidate.fullName}
            </Link>
          ))}
          . {duplicates[0].status === 'Blocked'
            ? 'Аккаунт заблокирован. Создание отклика недоступно.'
            : <Link to={`/app/applications/new?candidateId=${duplicates[0].id}`}>Добавить на вакансию</Link>}
        </Notice>
      )}
      {action.error && <Notice tone="error">{action.error}</Notice>}
      <div className="row">
        <Button type="submit" disabled={blocked} loading={action.busy}>{initial ? 'Сохранить' : 'Создать кандидата'}</Button>
        {onCancel && <Button variant="ghost" onClick={onCancel}>Отмена</Button>}
      </div>
    </form>
  )
}

export function CandidatesListPage() {
  const { search, setSearch, items, list, limit, hasMore, more } = useCandidates()

  return (
    <div className="stack-lg">
      <PageHeader
        title="Кандидаты"
        subtitle="Каталог кандидатов, которых можно связать с откликами"
        actions={<LinkButton to="/app/candidates/new">Новый кандидат</LinkButton>}
      />
      <Input
        className="input search"
        placeholder="Поиск по имени, email или телефону"
        value={search}
        onChange={(event) => setSearch(event.target.value)}
        aria-label="Поиск кандидатов"
      />
      {list.loading && <Loading />}
      {list.error && <ErrorBox message={list.error} onRetry={list.reload} />}
      {!list.loading && !list.error && items.length === 0 && <Empty title="Никого не нашли" />}
      {items.length > 0 && (
        <div className="table-wrap card">
          <Table className="table">
            <TableHeader>
              <TableRow><TableHead>Кандидат</TableHead><TableHead>Контакты</TableHead><TableHead>Статус</TableHead></TableRow>
            </TableHeader>
            <TableBody>
              {items.map((candidate) => (
                <TableRow key={candidate.id}>
                  <TableCell>
                    <Link to={`/app/candidates/${candidate.id}`} className="row strong">
                      <Avatar name={candidate.fullName} size={34} />
                      {candidate.fullName}
                    </Link>
                  </TableCell>
                  <TableCell>
                    <div>{candidate.email}</div>
                    <div className="muted small">{candidate.phone ?? '—'}</div>
                  </TableCell>
                  <TableCell><Badge>{accountLabel(candidate.status)}</Badge></TableCell>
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
  const applications = useQuery(`candidate-apps:${candidateId}`, signal => collectPages(page => api.applications.list({ candidateId, ...page }), signal))
  const [editing, setEditing] = useState(false)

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
            <CandidateAccess key={`${person.id}:${person.status}`} candidate={person} refresh={candidate.reload} />
            <CandidateRemoval key={person.id} candidate={person} refresh={candidate.reload} />
            <Button variant="soft" onClick={() => setEditing(true)}>Редактировать</Button>
            {person.status !== 'Blocked' && !candidate.refreshing && (
              <LinkButton to={`/app/applications/new?candidateId=${person.id}`}>Добавить на вакансию</LinkButton>
            )}
          </>
        }
      />
      {person.status === 'Blocked' && (
        <Notice tone="warn">Аккаунт заблокирован. Вход в портал и создание новых откликов недоступны.</Notice>
      )}
      <InvitationActions candidate={person} refresh={candidate.reload} />
      {editing && (
        <Modal title={`Редактировать профиль · ${person.fullName}`} onClose={() => setEditing(false)}>
          <CandidateForm
            initial={person}
            onSaved={() => { setEditing(false); candidate.reload() }}
            onCancel={() => setEditing(false)}
          />
        </Modal>
      )}
      <div className="grid-2">
        <Card title="О кандидате">
          <dl className="props">
            <dt>Имя</dt><dd>{person.firstName}</dd>
            <dt>Фамилия</dt><dd>{person.lastName}</dd>
            <dt>Телефон</dt><dd>{person.phone ?? '—'}</dd>
            <dt>Профиль hh.ru</dt>
            <dd>{person.hhProfileUrl ? <a href={person.hhProfileUrl} target="_blank" rel="noreferrer">Открыть профиль</a> : '—'}</dd>
            <dt>Статус</dt><dd>{accountLabel(person.status)}</dd>
          </dl>
        </Card>
        <Card title="Отклики">
          {applications.loading && <Loading />}
          {applications.error && <ErrorBox message={applications.error} onRetry={applications.reload} />}
          {!applications.loading && !applications.error && items.length === 0 && <p className="muted">Пока не добавлен ни на одну вакансию.</p>}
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