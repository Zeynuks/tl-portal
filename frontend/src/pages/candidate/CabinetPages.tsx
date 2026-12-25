import { useCabinet } from '@/features/cabinet/viewmodel/useCabinet'
import { Link, useParams } from 'react-router-dom'
import { api } from '../../api/endpoints'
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
import { outcomeLabel, outcomeTone } from '../../lib/format'
import { saveBlob } from '../../lib/download'
import { useQuery } from '../../lib/hooks'

export function MyApplicationsPage() {
  const { user } = useAuth()
  const { list, items, active, select, detail } = useCabinet()

  return (
    <div className="grid items-start gap-6 lg:grid-cols-[minmax(0,5fr)_minmax(0,7fr)]">
      <section className="stack">
        <PageHeader title="Мои отклики" />
        {list.loading && <Loading />}
        {list.error && <ErrorBox message={list.error} onRetry={list.reload} />}
        {list.data && !items.length && (
          <Empty title="Откликов пока нет" text="Когда рекрутер добавит вас на вакансию, она появится здесь." />
        )}
        {items.map(item => {
          const selected = item.id === active.id
          return (
            <article key={item.id} className="card stack" data-selected={selected}>
              <button
                type="button"
                className="application-choice"
                aria-pressed={selected}
                aria-controls="application-chat"
                onClick={() => select(item.id)}
              >
                <Badge tone={outcomeTone(item.outcome)}>{outcomeLabel(item.outcome)}</Badge>
                <span className="text-lg font-semibold">{item.vacancyTitle}</span>
                {item.currentStageName && <span className="muted">{item.currentStageName}</span>}
              </button>
              {selected && <>
                {detail.loading && <Loading />}
                {detail.error && <ErrorBox message={detail.error} onRetry={detail.reload} />}
                {!!detail.data?.stages?.length && <>
                  <h2 className="card-title">Ход отбора</h2>
                  <StageTimeline stages={detail.data.stages} currentId={item.currentStageId}
                    finished={item.outcome?.toLowerCase() === 'hired'} halted={item.outcome?.toLowerCase() === 'rejected'} />
                </>}
                <Link to={`/cabinet/applications/${item.id}`}>Подробности и контакты</Link>
              </>}
            </article>
          )
        })}
      </section>
      {active && user && (
        <div id="application-chat" className="min-w-0">
          <Card title={`Чат · ${active.vacancyTitle}`}>
            {detail.data?.id === active.id && (
              <div className="row wrap muted small">
                {detail.data.recruiter && <span>Рекрутер · {detail.data.recruiter.fullName}</span>}
                {detail.data.mentor && <span>Ментор · {detail.data.mentor.fullName}</span>}
              </div>
            )}
            <Chat key={active.id} basePath={`/api/applications/${active.id}/chat`} applicationId={active.id} selfId={user.id} />
          </Card>
        </div>
      )}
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