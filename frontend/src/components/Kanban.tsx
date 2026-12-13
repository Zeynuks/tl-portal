import { useState } from 'react'
import type { DragEvent } from 'react'
import { Link } from 'react-router-dom'
import { api } from '../api/endpoints'
import type { KanbanCard, Stage } from '../api/types'
import { formatDate } from '../lib/format'
import { useAction, useQuery } from '../lib/hooks'
import { Badge, Button, ErrorBox, Field, Loading, Modal } from './ui'

export function MoveModal({
  applicationId,
  version,
  currentStageId,
  stages,
  initialStageId,
  onClose,
  onMoved,
}: {
  applicationId: string
  version: number
  currentStageId?: string | null
  stages: Stage[]
  initialStageId?: string
  onClose: () => void
  onMoved: () => void
}) {
  const options = [...stages].filter((s) => !s.isArchived && s.id !== currentStageId).sort((a, b) => a.order - b.order)
  const [toStageId, setToStageId] = useState(initialStageId ?? options[0]?.id ?? '')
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
      title="Перевод на другой этап"
      onClose={onClose}
      footer={
        <>
          <Button variant="ghost" onClick={onClose}>
            Отмена
          </Button>
          <Button onClick={submit} loading={action.busy} disabled={!toStageId}>
            Перевести
          </Button>
        </>
      }
    >
      <div className="stack">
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
      </div>
    </Modal>
  )
}

export function Kanban({ vacancyId, canMove }: { vacancyId: string; canMove: boolean }) {
  const board = useQuery(`kanban:${vacancyId}`, () => api.vacancies.kanban(vacancyId))
  const [dragId, setDragId] = useState<string | null>(null)
  const [overStage, setOverStage] = useState<string | null>(null)
  const [pending, setPending] = useState<{ card: KanbanCard; fromId: string; toStageId: string } | null>(null)

  const columns = board.data ? [...board.data.stages].sort((a, b) => a.order - b.order) : []

  function drop(e: DragEvent, stageId: string) {
    e.preventDefault()
    const id = dragId
    setDragId(null)
    setOverStage(null)
    if (!id) return
    const source = columns.find((c) => c.cards.some((k) => k.applicationId === id))
    const card = source?.cards.find((k) => k.applicationId === id)
    if (source && card && source.id !== stageId) setPending({ card, fromId: source.id, toStageId: stageId })
  }

  function closeModal() {
    setPending(null)
    board.reload()
  }

  if (board.loading) return <Loading text="Загружаем воронку…" />
  if (board.error) return <ErrorBox message={board.error} onRetry={board.reload} />
  if (columns.length === 0) return <p className="muted">У вакансии пока нет этапов воронки.</p>

  return (
    <>
      <div className="board">
        {columns.map((col) => (
          <div
            key={col.id}
            className={overStage === col.id ? 'column drop' : 'column'}
            onDragOver={(e) => {
              if (canMove && dragId) {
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
                  draggable={canMove}
                  onDragStart={() => setDragId(card.applicationId)}
                  onDragEnd={() => {
                    setDragId(null)
                    setOverStage(null)
                  }}
                >
                  <Link to={`/app/applications/${card.applicationId}`} className="kcard-link">
                    <span className="strong">{card.candidateName}</span>
                    <span className="muted small">
                      {card.recruiterName ? `Рекрутер: ${card.recruiterName}` : 'Отклик в работе'}
                    </span>
                    {card.updatedAt && <span className="muted small">Обновлён {formatDate(card.updatedAt)}</span>}
                  </Link>
                  {canMove && (
                    <Button
                      variant="soft"
                      size="sm"
                      onClick={() => setPending({ card, fromId: col.id, toStageId: '' })}
                    >
                      Перевести
                    </Button>
                  )}
                </div>
              ))}
            </div>
          </div>
        ))}
      </div>
      {pending && (
        <MoveModal
          applicationId={pending.card.applicationId}
          version={pending.card.version}
          currentStageId={pending.fromId}
          stages={columns}
          initialStageId={pending.toStageId || undefined}
          onClose={closeModal}
          onMoved={closeModal}
        />
      )}
    </>
  )
}