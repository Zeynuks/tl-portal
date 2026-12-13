import type { Role } from '../api/types'

const dateFmt = new Intl.DateTimeFormat('ru-RU', { day: 'numeric', month: 'short', year: 'numeric' })
const dateTimeFmt = new Intl.DateTimeFormat('ru-RU', {
  day: 'numeric',
  month: 'short',
  hour: '2-digit',
  minute: '2-digit',
})

function parse(value?: string | null): Date | null {
  if (!value) return null
  const d = new Date(value)
  return Number.isNaN(d.getTime()) ? null : d
}

export function formatDate(value?: string | null): string {
  const d = parse(value)
  return d ? dateFmt.format(d) : '—'
}

export function formatDateTime(value?: string | null): string {
  const d = parse(value)
  return d ? dateTimeFmt.format(d) : '—'
}

export function formatBytes(n?: number | null): string {
  if (n === undefined || n === null) return ''
  if (n < 1024) return `${n} Б`
  if (n < 1024 * 1024) return `${(n / 1024).toFixed(1)} КиБ`
  return `${(n / 1024 / 1024).toFixed(1)} МиБ`
}

export function initials(name?: string | null): string {
  const parts = (name ?? '').trim().split(/\s+/).filter(Boolean)
  return ((parts[0]?.[0] ?? '') + (parts[1]?.[0] ?? '')).toUpperCase() || '?'
}

export function formatSalary(from?: number | null, to?: number | null): string {
  const hasFrom = from !== undefined && from !== null
  const hasTo = to !== undefined && to !== null
  const f = (value: number) => value.toLocaleString('ru-RU')

  if (hasFrom && hasTo) return `${f(from)} – ${f(to)} ₽`
  if (hasFrom) return `от ${f(from)} ₽`
  if (hasTo) return `до ${f(to)} ₽`
  return 'Зарплата не указана'
}

export type Tone = 'neutral' | 'green' | 'amber' | 'red' | 'blue'

export const roleLabels: Record<Role, string> = {
  Admin: 'Администратор',
  Recruiter: 'Рекрутер',
  Mentor: 'Ментор',
  Candidate: 'Кандидат',
}

export const workFormatLabels: Record<string, string> = {
  Onsite: 'Офис',
  Hybrid: 'Гибрид',
  Remote: 'Удалённо',
}

export const vacancyStatusLabels: Record<string, string> = {
  Draft: 'Черновик',
  Open: 'Открыта',
  Paused: 'На паузе',
  Closed: 'Закрыта',
}

export const VACANCY_STATUSES = Object.keys(vacancyStatusLabels)

export function labelOf(map: Record<string, string>, key?: string | null, fallback = '—'): string {
  if (!key) return fallback
  const found = Object.keys(map).find((k) => k.toLowerCase() === key.toLowerCase())
  return found ? map[found] : key
}

export function vacancyTone(status?: string | null): Tone {
  switch ((status ?? '').toLowerCase()) {
    case 'open':
      return 'green'
    case 'paused':
      return 'amber'
    case 'closed':
      return 'red'
    default:
      return 'neutral'
  }
}

export function isOpenOutcome(outcome?: string | null): boolean {
  return !outcome || /^(active|inprogress|in_progress|open)$/i.test(outcome)
}

export function outcomeLabel(outcome?: string | null): string {
  if (isOpenOutcome(outcome)) return 'В процессе'
  switch (outcome!.toLowerCase()) {
    case 'hired':
      return 'Принят'
    case 'rejected':
      return 'Отказ'
    case 'withdrawn':
      return 'Отозван'
    default:
      return outcome!
  }
}

export function outcomeTone(outcome?: string | null): Tone {
  if (isOpenOutcome(outcome)) return 'blue'
  switch (outcome!.toLowerCase()) {
    case 'hired':
      return 'green'
    case 'rejected':
      return 'red'
    default:
      return 'neutral'
  }
}