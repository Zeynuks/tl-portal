import { Link, useParams } from 'react-router-dom'
import { api, asList } from '../../api/endpoints'
import { useAuth } from '../../auth/authContext'
import { Chat } from '../../components/Chat'
import { DocumentsPanel } from '../../components/Documents'
import {
  Badge,
  Card,
  ContactCard,
  Empty,
  ErrorBox,
  Loading,
  Notice,
  PageHeader,
  StageTimeline,
} from '../../components/ui'
import { formatDate, outcomeLabel, outcomeTone } from '../../lib/format'
import { saveBlob } from '../../lib/download'
import { useQuery } from '../../lib/hooks'

export function MyApplicationsPage() {
  const list = useQuery('me:applications', () => api.me.applications())
  const items = asList(list.data)

  return (
    <div className="stack-lg">
      <PageHeader title="Мои отклики" subtitle="Здесь видно, на каком вы этапе и с кем можно связаться" />
      {list.loading && <Loading />}
      {list.error && <ErrorBox message={list.error} onRetry={list.reload} />}
      {!list.loading && !list.error && items.length === 0 && (
        <Empty title="Откликов пока нет" text="Когда рекрутер добавит вас на вакансию, она появится здесь." />
      )}
      <div className="grid-2">
        {items.map((a) => (
          <Link key={a.id} to={`/cabinet/applications/${a.id}`} className="card card-link vacancy-card">
            <div className="row-between">
              <Badge tone={outcomeTone(a.outcome)}>{outcomeLabel(a.outcome)}</Badge>
              <span className="muted small">{formatDate(a.updatedAt)}</span>
            </div>
            <h3>{a.vacancyTitle}</h3>
            {a.departmentName && <div className="muted small">{a.departmentName}</div>}
            <div>
              <span className="muted small">Текущий этап</span>
              <div className="strong">{a.currentStageName ?? 'Скоро появится'}</div>
            </div>
          </Link>
        ))}
      </div>
    </div>
  )
}

export function MyApplicationDetailPage() {
  const { applicationId = '' } = useParams()
  const { user } = useAuth()
  const app = useQuery(`me:application:${applicationId}`, () => api.me.application(applicationId))

  if (app.loading) return <Loading />
  if (app.error) return <ErrorBox message={app.error} onRetry={app.reload} />
  const a = app.data
  if (!a || !user) return null
  const hired = (a.outcome ?? '').toLowerCase() === 'hired'
  const rejected = (a.outcome ?? '').toLowerCase() === 'rejected'

  return (
    <div className="stack-lg">
      <PageHeader
        title={a.vacancyTitle}
        back={{ to: '/cabinet', label: 'Мои отклики' }}
        subtitle={
          <span className="row wrap">
            {a.departmentName && <span>{a.departmentName}</span>}
            <Badge tone={outcomeTone(a.outcome)}>{outcomeLabel(a.outcome)}</Badge>
          </span>
        }
      />
      {hired && <Notice tone="success">Поздравляем! Вас приняли. Рекрутер свяжется с вами по следующим шагам.</Notice>}
      {rejected && (
        <Notice tone="info">
          По этой вакансии принято решение об отказе.
          {a.rejectionReason ? ` ${a.rejectionReason}` : ''} Спасибо, что уделили время.
        </Notice>
      )}

      {a.stages && a.stages.length > 0 && (
        <Card title="Ваш путь">
          <StageTimeline stages={a.stages} currentId={a.currentStageId} finished={hired} halted={rejected} />
        </Card>
      )}

      <div className="layout-two">
        <Card title="Чат с рекрутером и ментором">
          <Chat basePath={`/api/applications/${a.id}/chat`} applicationId={a.id} selfId={user.id} />
        </Card>
        <aside className="stack">
          <ContactCard title="Ваш рекрутер" person={a.recruiter} />
          <ContactCard title="Ваш ментор" person={a.mentor} />
          <Card>
            <p className="muted small">Нужно отправить резюме или другие файлы?</p>
            <Link to="/cabinet/documents">Перейти к документам</Link>
          </Card>
        </aside>
      </div>
    </div>
  )
}

export function MyDocumentsPage() {
  return (
    <div className="container-narrow stack-lg">
      <PageHeader title="Мои документы" subtitle="Файлы доступны только вам и команде найма" />
      <Card>
        <DocumentsPanel cacheKey="me" load={() => api.me.documents()} upload={(file) => api.me.uploadDocument(file)} downloadDocument={async (document) => saveBlob(await api.me.documentBlob(document.id), document.fileName)} />
      </Card>
    </div>
  )
}