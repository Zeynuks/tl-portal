import { MessageSquare, X } from 'lucide-react'
import type { Transition } from '@/features/kanban/model/transition'
import { useKanban, useTransitionFeedback } from '@/features/kanban/viewmodel/useKanban'
import { useState } from 'react'
import type { DragEvent } from 'react'
import { Link } from 'react-router-dom'
import { api } from '../api/endpoints'
import type { Stage } from '../api/types'
import { formatDate } from '../lib/format'
import { useAction } from '../lib/hooks'
import { Badge, Button, ErrorBox, Field, Loading, Modal } from './ui'

export function MoveModal({
  applicationId,
  version,
  currentStageId,
  stages,
  onClose,
  onMoved,
}: {
  applicationId: string
  version: number
  currentStageId?: string | null
  stages: Stage[]
  onClose: () => void
  onMoved: () => void
}) {
  const options = [...stages].filter((s) => !s.isArchived && s.id !== currentStageId).sort((a, b) => a.order - b.order)
  const [toStageId, setToStageId] = useState(options[0]?.id || '')
  const [feedback, setFeedback] = useState('')
  const action = useAction()

  async function submit() {
    if (!toStageId) return
    const result = await action.run(() =>
      api.applications.moveStage(applicationId, {
        stageId: toStageId,
        feedback: feedback.trim() || null,
        expectedSequence: version,
      }),
    )
    if (result.ok) onMoved()
  }

  return (
    <Modal
      busy={action.busy}
      title="Перевод на другой этап"
      onClose={onClose}
      footer={
        <>
          <Button variant="ghost" onClick={onClose}>
            Отмена
          </Button>
          <Button form="move-stage" type="submit" loading={action.busy} disabled={!toStageId}>
            Перевести
          </Button>
        </>
      }
    >
      <form id="move-stage" className="stack" onSubmit={event => { event.preventDefault(); void submit() }}>
        <Field label="Новый этап">
          <select className="select" value={toStageId} onChange={(e) => setToStageId(e.target.value)}>
            {options.map((s) => (
              <option key={s.id} value={s.id}>
                {s.name}
              </option>
            ))}
          </select>
        </Field>
        <Field label="Внутренний комментарий" hint="Видят только сотрудники. Кандидат этот комментарий не увидит.">
          <textarea className="textarea" rows={4} value={feedback} onChange={(e) => setFeedback(e.target.value)} />
        </Field>
        {action.error && <ErrorBox message={action.error} />}
      </form>
    </Modal>
  )
}

function FeedbackDialog({ transition, close }: { transition: Transition; close: () => void }) {
  const form = useTransitionFeedback(transition, close)
  return (
    <Modal title="Комментарий к переходу" onClose={close} busy={form.busy}>
      <form className="stack" onSubmit={event => { event.preventDefault(); void form.save() }}>
        <p className="muted">{transition.candidateName} · {transition.from} → {transition.to}</p>
        <Field label="Внутренний комментарий" hint="Комментарий о пройденном этапе виден только сотрудникам с доступом к отклику.">
          <textarea className="textarea" rows={3} autoFocus required value={form.text}
            onChange={event => form.setText(event.target.value)} />
        </Field>
        {form.error && <ErrorBox message={form.error} />}
        <div className="row wrap justify-end">
          <Button variant="secondary" onClick={close}>Пропустить</Button>
          <Button type="submit" disabled={!form.canSave} loading={form.busy}>Сохранить комментарий</Button>
        </div>
      </form>
    </Modal>
  )
}

export function Kanban({ vacancyId, canMove }: { vacancyId: string; canMove: boolean }) {
  const { board, columns, enabled, move, error, offer, editing, setPaused, dismiss, openEditor, closeEditor } =
    useKanban(vacancyId, canMove)
  const [dragId, setDragId] = useState<string | null>(null)
  const [overStage, setOverStage] = useState<string | null>(null)

  function drop(event: DragEvent, stageId: string) {
    event.preventDefault()
    if (dragId) void move(dragId, stageId)
    setDragId(null)
    setOverStage(null)
  }


  return (
    <>
      {error && <ErrorBox message={error} />}
      {board.loading && <Loading text="Загружаем воронку…" />}
      {board.error && <ErrorBox message={board.error} onRetry={board.reload} />}
      {board.data && !columns.length && <p className="muted">У вакансии пока нет этапов воронки.</p>}
      <div className="board">
        {columns.map((col) => (
          <div
            key={col.id}
            className={overStage === col.id ? 'column drop' : 'column'}
            onDragOver={(e) => {
              if (enabled && dragId) {
                e.preventDefault()
                setOverStage(col.id)
              }
            }}
            onDragLeave={() => setOverStage((s) => (s === col.id ? null : s))}
            onDrop={(e) => drop(e, col.id)}
          >
            <div className="column-head">
              <span className="strong">{col.name}</span>
              <Badge>{col.cards.length}</Badge>
            </div>
            <div className="column-body">
              {col.cards.length === 0 && <div className="column-empty">Нет кандидатов</div>}
              {col.cards.map((card) => (
                <div
                  key={card.applicationId}
                  className={dragId === card.applicationId ? 'kcard dragging' : 'kcard'}
                  draggable={enabled}
                  onDragStart={event => {
                    event.dataTransfer.effectAllowed = 'move'
                    event.dataTransfer.setData('text/plain', card.applicationId)
                    setDragId(card.applicationId)
                  }}
                  onDragEnd={() => {
                    setDragId(null)
                    setOverStage(null)
                  }}
                >
                  <Link to={`/app/applications/${card.applicationId}`} className="kcard-link" draggable={false}>
                    <span className="strong">{card.candidateName}</span>
                    <span className="muted small">
                      {card.recruiterName ? `Рекрутер: ${card.recruiterName}` : 'Отклик в работе'}
                    </span>
                    {card.updatedAt && <span className="muted small">Обновлён {formatDate(card.updatedAt)}</span>}
                  </Link>
                  {canMove && (
                    <select
                      className="select"
                      aria-label={`Перевести на другой этап · ${card.candidateName}`}
                      disabled={!enabled || columns.length < 2}
                      value=""
                      onChange={event => void move(card.applicationId, event.target.value)}
                    >
                      <option value="" disabled>Перевести на этап…</option>
                      {columns.filter(stage => stage.id !== col.id && !stage.isArchived).map(stage => (
                        <option key={stage.id} value={stage.id}>{stage.name}</option>
                      ))}
                    </select>
                  )}
                </div>
              ))}
            </div>
          </div>
        ))}
      </div>
      {offer && (
        <aside
          key={`${offer.applicationId}-${offer.sequence}`}
          className="move-toast"
          onMouseEnter={() => setPaused(true)}
          onMouseLeave={() => setPaused(false)}
          onFocus={() => setPaused(true)}
          onBlur={event => { if (!event.currentTarget.contains(event.relatedTarget)) setPaused(false) }}
        >
          <div className="flex items-start gap-3">
            <MessageSquare className="shrink-0 text-primary" size={20} aria-hidden />
            <p role="status">Кандидат {offer.candidateName} переведён на этап «{offer.to}». Не желаете добавить комментарий?</p>
            <button type="button" className="icon-btn" onClick={dismiss} aria-label="Закрыть предложение">
              <X size={18} />
            </button>
          </div>
          <Button size="sm" onClick={openEditor}>Добавить комментарий</Button>
        </aside>
      )}
      {editing && <FeedbackDialog transition={editing} close={closeEditor} />}
    </>
  )
}
