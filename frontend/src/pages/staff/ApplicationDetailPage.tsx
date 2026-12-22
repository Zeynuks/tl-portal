import { collectPages } from '@/api/pages'
import { useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useParams } from 'react-router-dom'
import { api, asList } from '../../api/endpoints'
import type { Contact } from '../../api/types'
import { hasAnyRole, useAuth } from '../../auth/authContext'
import { Chat } from '../../components/Chat'
import { DocumentsPanel } from '../../components/Documents'
import { MoveModal } from '../../components/Kanban'
import {
  Badge,
  Button,
  Card,
  ContactCard,
  Empty,
  ErrorBox,
  Field,
  Loading,
  Modal,
  MoreButton,
  Notice,
  PageHeader,
  SegTabs,
} from '../../components/ui'
import { formatDateTime, isOpenOutcome, outcomeLabel, outcomeTone } from '../../lib/format'
import { useAction, useQuery } from '../../lib/hooks'
import { saveBlob } from '../../lib/download'

function NotesTab({ applicationId, canWrite }: { applicationId: string; canWrite: boolean }) {
  const [limit, setLimit] = useState(50)
  const [body, setBody] = useState('')
  const notes = useQuery(`notes:${applicationId}`, signal =>
    collectPages(({ offset, limit }) => api.applications.notes(applicationId, offset, limit), signal))
  const action = useAction()
  const items = asList(notes.data).slice(0, limit)

  async function submit(e: FormEvent) {
    e.preventDefault()
    if (!body.trim()) return
    const result = await action.run(() => api.applications.addNote(applicationId, body.trim()))
    if (result.ok) {
      setBody('')
      notes.reload()
    }
  }

  return (
    <div className="stack">
      <Notice tone="info">Внутренние заметки видят только сотрудники. Кандидату они недоступны.</Notice>
      {notes.loading && <Loading />}
      {notes.error && <ErrorBox message={notes.error} onRetry={notes.reload} />}
      {!notes.loading && !notes.error && items.length === 0 && <Empty title="Заметок пока нет" />}
      <div className="stack-sm">
        {items.map((n) => (
          <div key={n.id} className="note">
            <div className="row-between">
              <span className="strong">{n.authorName}</span>
              <span className="muted small">{formatDateTime(n.createdAt)}</span>
            </div>
            <p className="prewrap">{n.body}</p>
          </div>
        ))}
      </div>
      {asList(notes.data).length > limit && <MoreButton shown={items.length} limit={limit} onMore={() => setLimit((l) => l + 50)} />}
      {canWrite && (
        <form className="stack-sm" onSubmit={submit}>
          <textarea className="textarea" rows={3} placeholder="Новая заметка" value={body} onChange={(e) => setBody(e.target.value)} />
          {action.error && <Notice tone="error">{action.error}</Notice>}
          <div>
            <Button type="submit" loading={action.busy} disabled={!body.trim()}>Добавить заметку</Button>
          </div>
        </form>
      )}
    </div>
  )
}

function DecisionModal({ candidateName, applicationId, onClose, onDone }: { candidateName: string; applicationId: string; onClose: () => void; onDone: () => void }) {
  const [outcome, setOutcome] = useState<'Hired' | 'Rejected'>('Hired')
  const [reasonId, setReasonId] = useState('')
  const reasons = useQuery('rejection-reasons', () => api.rejectionReasons.list())
  const action = useAction()
  const list = asList(reasons.data)

  async function submit() {
    const result = await action.run(() =>
      api.applications.decide(applicationId, { outcome, rejectionReasonId: outcome === 'Rejected' ? reasonId || null : null }),
    )
    if (result.ok) onDone()
  }

  return (
    <Modal
      confirmation
      busy={action.busy}
      title={`${outcome === 'Hired' ? 'Подтверждение найма' : 'Отказ кандидату'} · ${candidateName}`}
      description="Решение завершит отбор по этому отклику."
      onClose={onClose}
      footer={
        <>
          <Button variant="ghost" onClick={onClose}>
            Отмена
          </Button>
          <Button
            variant={outcome === 'Rejected' ? 'danger' : 'primary'}
            onClick={submit}
            loading={action.busy}
            disabled={outcome === 'Rejected' && (!reasonId || reasons.loading || !!reasons.error)}
          >
            {outcome === 'Hired' ? 'Принять кандидата' : 'Отказать'}
          </Button>
        </>
      }
    >
      <div className="stack">
        <div className="checks">
          <label className="check">
            <input type="radio" checked={outcome === 'Hired'} onChange={() => setOutcome('Hired')} />
            <span>Принять на работу</span>
          </label>
          <label className="check">
            <input type="radio" checked={outcome === 'Rejected'} onChange={() => setOutcome('Rejected')} />
            <span>Отказать</span>
          </label>
        </div>
        {outcome === 'Rejected' && reasons.loading && <Loading />}
        {outcome === 'Rejected' && reasons.error && <ErrorBox message={reasons.error} onRetry={reasons.reload} />}
        {outcome === 'Rejected' && reasons.data && !list.length && <Notice tone="warn">Нет доступных причин отказа.</Notice>}
        {outcome === 'Rejected' && (
          <Field label="Причина отказа">
            <select className="select" value={reasonId} onChange={(e) => setReasonId(e.target.value)}>
              <option value="">Выберите причину</option>
              {list.map((r) => (
                <option key={r.id} value={r.id}>
                  {r.name}
                </option>
              ))}
            </select>
          </Field>
        )}
        <Notice tone="warn">Решение финальное: после него отклик нельзя перевести на другой этап.</Notice>
        {action.error && <Notice tone="error">{action.error}</Notice>}
      </div>
    </Modal>
  )
}

export function ApplicationDetailPage() {
  const { applicationId = '' } = useParams()
  const { user } = useAuth()
  const canManage = hasAnyRole(user, ['Admin', 'Recruiter'])
  const canViewEmployeeDirectory = hasAnyRole(user, ['Admin'])
  const app = useQuery(`application:${applicationId}`, () => api.applications.get(applicationId))
  const vacancyId = app.data?.vacancyId ?? null
  const stages = useQuery(canManage && vacancyId ? `stages:${vacancyId}` : null, () => api.vacancies.stages(vacancyId ?? ''))
  const candidateInfo = useQuery(canManage && app.data?.candidateId ? `candidate:${app.data.candidateId}` : null, () => api.candidates.get(app.data!.candidateId))
  const recruiterInfo = useQuery(canViewEmployeeDirectory && app.data?.recruiterId ? `employee:${app.data.recruiterId}` : null, () => api.employees.get(app.data!.recruiterId!))
  const mentorInfo = useQuery(canViewEmployeeDirectory && app.data?.mentorId ? `employee:${app.data.mentorId}` : null, () => api.employees.get(app.data!.mentorId!))
  const rejectionReasons = useQuery(canManage && app.data?.rejectionReasonId ? 'rejection-reasons' : null, () => api.rejectionReasons.list())
  const [tab, setTab] = useState<'chat' | 'history' | 'notes' | 'docs'>('chat')
  const [moving, setMoving] = useState(false)
  const [deciding, setDeciding] = useState(false)
  const [invited, setInvited] = useState(false)
  const invite = useAction()

  async function sendInvite(candidateId: string) {
    setInvited(false)
    const result = await invite.run(() => api.candidates.invite(candidateId))
    if (result.ok) setInvited(true)
  }

  if (app.loading) return <Loading />
  if (app.error) return <ErrorBox message={app.error} onRetry={app.reload} />
  const a = app.data
  if (!a || !user) return null
  const open = isOpenOutcome(a.outcome)
  const toContact = (person: { id: string; firstName: string; lastName: string; fullName: string; email: string; phone?: string | null } | undefined): Contact | null =>
    person ? { id: person.id, firstName: person.firstName, lastName: person.lastName, fullName: person.fullName, email: person.email, phone: person.phone } : null
  const rejectionReason = asList(rejectionReasons.data).find((reason) => reason.id === a.rejectionReasonId)?.name

  return (
    <div className="stack-lg">
      <PageHeader
        title={a.candidateName}
        back={{ to: '/app/applications', label: 'К откликам' }}
        subtitle={
          <span className="row wrap">
            <Link to={`/app/vacancies/${a.vacancyId}`}>{a.vacancyTitle}</Link>
            <Badge>{a.currentStageName ?? 'Этап не задан'}</Badge>
            <Badge tone={outcomeTone(a.outcome)}>{outcomeLabel(a.outcome)}</Badge>
          </span>
        }
        actions={
          canManage && open ? (
            <>
              <Button variant="secondary" onClick={() => setMoving(true)} disabled={!stages.data}>
                Перевести на этап
              </Button>
              <Button onClick={() => setDeciding(true)}>Принять решение</Button>
            </>
          ) : undefined
        }
      />
      {rejectionReason && <Notice tone="info">Причина отказа: {rejectionReason}</Notice>}

      <div className="layout-two">
        <div className="stack-lg">
          <SegTabs
            value={tab}
            onChange={setTab}
            items={[
              { value: 'chat', label: 'Чат' },
              { value: 'history', label: 'История этапов' },
              { value: 'notes', label: 'Заметки' },
              { value: 'docs', label: 'Документы' },
            ]}
          />
          {tab === 'chat' && (
            <Card>
              <Chat basePath={`/api/applications/${a.id}/chat`} applicationId={a.id} selfId={user.id} />
            </Card>
          )}
          {tab === 'history' && (
            <Card>
              {(a.history ?? []).length === 0 && <Empty title="Переходов пока не было" />}
              <ol className="history">
                {[...(a.history ?? [])]
                  .sort((x, y) => y.createdAt.localeCompare(x.createdAt))
                  .map((h) => (
                    <li key={h.id}>
                      <div className="row-between">
                        <span className="strong">
                          {h.fromStageName ? `${h.fromStageName} → ` : ''}
                          {h.toStageName}
                        </span>
                        <span className="muted small">{formatDateTime(h.createdAt)}</span>
                      </div>
                      {h.authorName && <div className="muted small">{h.authorName}</div>}
                      {h.comment && (
                        <div className="note">
                          <span className="muted small">Внутренний комментарий</span>
                          <p className="prewrap">{h.comment}</p>
                        </div>
                      )}
                    </li>
                  ))}
              </ol>
            </Card>
          )}
          {tab === 'notes' && (
            <Card>
              <NotesTab applicationId={a.id} canWrite={canManage} />
            </Card>
          )}
          {tab === 'docs' && (
            <Card>
              <DocumentsPanel
                cacheKey={`candidate:${a.candidateId}`}
                load={() => api.candidates.documents(a.candidateId)}
                upload={canManage ? (file) => api.candidates.uploadDocument(a.candidateId, file) : undefined}
                downloadDocument={async (document) => saveBlob(await api.candidates.documentBlob(a.candidateId, document.id), document.fileName)}
              />
            </Card>
          )}
        </div>

        <aside className="stack">
          <ContactCard title="Кандидат" person={candidateInfo.data ? { id: candidateInfo.data.id, fullName: candidateInfo.data.fullName, email: candidateInfo.data.email, phone: candidateInfo.data.phone, hhProfileUrl: candidateInfo.data.hhProfileUrl } : { id: a.candidateId, fullName: a.candidateName }} />
          {canManage && (
            <Card>
              <div className="stack-sm">
                <Button variant="soft" onClick={() => sendInvite(a.candidateId)} loading={invite.busy}>
                  Пригласить в портал
                </Button>
                {invite.error && <Notice tone="error">{invite.error}</Notice>}
                {invited && <Notice tone="success">Приглашение отправлено</Notice>}
                <Link to={`/app/candidates/${a.candidateId}`} className="small">
                  Карточка кандидата
                </Link>
              </div>
            </Card>
          )}
          <ContactCard title="Рекрутер" person={toContact(recruiterInfo.data) ?? (a.recruiterId ? { id: a.recruiterId, fullName: 'Назначен рекрутер' } : null)} />
          <ContactCard title="Ментор" person={toContact(mentorInfo.data) ?? (a.mentorId ? { id: a.mentorId, fullName: 'Назначен ментор' } : null)} />
        </aside>
      </div>

      {moving && stages.data && (
        <MoveModal
          applicationId={a.id}
          version={a.version}
          currentStageId={a.currentStageId}
          stages={asList(stages.data)}
          onClose={() => setMoving(false)}
          onMoved={() => {
            setMoving(false)
            app.reload()
          }}
        />
      )}
      {deciding && (
        <DecisionModal
          candidateName={a.candidateName}
          applicationId={a.id}
          onClose={() => setDeciding(false)}
          onDone={() => {
            setDeciding(false)
            app.reload()
          }}
        />
      )}
    </div>
  )
}