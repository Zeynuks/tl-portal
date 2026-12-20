import type { KanbanColumn } from '@/api/types'

export function findTransition(columns: KanbanColumn[], applicationId: string, stageId: string) {
  const source = columns.find(column => column.cards.some(card => card.applicationId === applicationId))
  const card = source?.cards.find(item => item.applicationId === applicationId)
  const target = columns.find(column => column.id === stageId && !column.isArchived)
  if (!source || !card || !target || source.id === target.id) return null

  return {
    applicationId,
    candidateName: card.candidateName,
    from: source.name,
    to: target.name,
    stageId,
    sequence: card.version + 1,
  }
}

export type Transition = NonNullable<ReturnType<typeof findTransition>>
