import { useEffect, useState } from 'react'
import { api } from '@/api/endpoints'
import { useAction, useQuery } from '@/lib/hooks'
import { findTransition, type Transition } from '../model/transition'

export function useKanban(vacancyId: string, canMove: boolean) {
  const board = useQuery(`kanban:${vacancyId}`, () => api.vacancies.kanban(vacancyId))
  const columns = [...(board.data?.stages ?? [])].sort((a, b) => a.order - b.order)
  const [offer, setOffer] = useState<Transition | null>(null)
  const [editing, setEditing] = useState<Transition | null>(null)
  const [paused, setPaused] = useState(false)
  const action = useAction()
  const enabled = canMove && !action.busy && !board.refreshing && !editing

  useEffect(() => {
    if (!offer || paused) return
    const timer = window.setTimeout(() => setOffer(null), 5000)
    return () => window.clearTimeout(timer)
  }, [offer, paused])

  async function move(applicationId: string, stageId: string) {
    if (!enabled) return
    const transition = findTransition(columns, applicationId, stageId)
    if (!transition) return
    const result = await action.run(() => api.applications.moveStage(applicationId, {
      stageId, expectedSequence: transition.sequence - 1, feedback: null,
    }))
    if (result.ok) {
      setPaused(false)
      setOffer(transition)
    }
    board.reload()
  }

  return {
    board, columns, enabled, move, error: action.error, offer, editing, setPaused,
    dismiss: () => setOffer(null),
    openEditor() {
      setEditing(offer)
      setOffer(null)
    },
    closeEditor: () => setEditing(null),
  }
}

export function useTransitionFeedback(transition: Transition, onSaved: () => void) {
  const [text, setText] = useState('')
  const action = useAction()
  const feedback = text.trim()

  async function save() {
    if (!feedback) return
    const result = await action.run(() =>
      api.applications.addStageFeedback(transition.applicationId, transition.sequence, feedback),
    )
    if (result.ok) onSaved()
  }

  return { text, setText, save, canSave: !!feedback, busy: action.busy, error: action.error }
}
