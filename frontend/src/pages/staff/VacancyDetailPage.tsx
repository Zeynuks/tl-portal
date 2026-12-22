import { Input } from '@/components/ui/input'
import { useState } from 'react'
import { useParams } from 'react-router-dom'
import { hasAnyRole, useAuth } from '../../auth/authContext'
import { api, asList } from '../../api/endpoints'
import type { Stage } from '../../api/types'
import { Kanban } from '../../components/Kanban'
import { ConfirmDialog } from '../../components/ConfirmDialog'
import {
  Badge,
  Button,
  Card,
  ErrorBox,
  LinkButton,
  Loading,
  Modal,
  Notice,
  PageHeader,
  SegTabs,
} from '../../components/ui'
import { VACANCY_STATUSES, formatSalary, labelOf, vacancyStatusLabels, vacancyTone, workFormatLabels } from '../../lib/format'
import { useAction, useQuery } from '../../lib/hooks'
import { VacancyForm } from './VacanciesPages'

function StagesTab({ vacancyId }: { vacancyId: string }) {
  const stages = useQuery(`stages:${vacancyId}`, () => api.vacancies.stages(vacancyId))
  const [name, setName] = useState('')
  const [archiveTarget, setArchiveTarget] = useState<Stage | null>(null)
  const action = useAction()
  const items = [...asList(stages.data)].filter((s) => !s.isArchived).sort((a, b) => a.order - b.order)

  async function add() {
    if (!name.trim()) return
    const result = await action.run(() => api.vacancies.addStage(vacancyId, name.trim()))
    if (result.ok) {
      setName('')
      stages.reload()
    }
  }

  async function move(index: number, delta: number) {
    const ids = items.map((s) => s.id)
    const target = index + delta
    if (target < 0 || target >= ids.length) return
    ;[ids[index], ids[target]] = [ids[target], ids[index]]
    const result = await action.run(() => api.vacancies.reorderStages(vacancyId, ids))
    if (result.ok) stages.reload()
  }

  async function confirmArchive() {
    if (!archiveTarget) return

    const result = await action.run(() => api.vacancies.archiveStage(vacancyId, archiveTarget.id))
    if (result.ok) {
      setArchiveTarget(null)
      stages.reload()
    }
  }

  return (
    <Card title="Этапы воронки">
      <div className="stack">
        {stages.loading && <Loading />}
        {stages.error && <ErrorBox message={stages.error} onRetry={stages.reload} />}
        <ol className="stage-list">
          {items.map((s, i) => (
            <li key={s.id} className="stage-row">
              <span className="step-num">{i + 1}</span>
              <span className="strong grow">{s.name}</span>
              <Button variant="ghost" size="sm" disabled={i === 0 || action.busy} onClick={() => move(i, -1)} aria-label="Выше">
                ↑
              </Button>
              <Button
                variant="ghost"
                size="sm"
                disabled={i === items.length - 1 || action.busy}
                onClick={() => move(i, 1)}
                aria-label="Ниже"
              >
                ↓
              </Button>
              <Button
                variant="ghost"
                size="sm"
                disabled={action.busy}
                onClick={() => {
                  action.setError(null)
                  setArchiveTarget(s)
                }}
              >
                В архив
              </Button>
            </li>
          ))}
        </ol>
        <div className="row">
          <Input
            className="input grow"
            placeholder="Название нового этапа"
            value={name}
            onChange={(e) => setName(e.target.value)}
            onKeyDown={(e) => {
              if (e.key === 'Enter') void add()
            }}
          />
          <Button onClick={add} loading={action.busy}>
            Добавить
          </Button>
        </div>
        {action.error && <Notice tone="error">{action.error}</Notice>}
      </div>
      {archiveTarget && (
        <ConfirmDialog
          title="Архивировать этап?"
          description={`Этап «${archiveTarget.name}» будет убран из активной воронки. История откликов сохранится.`}
          confirmLabel="Архивировать"
          danger
          busy={action.busy}
          error={action.error}
          onClose={() => setArchiveTarget(null)}
          onConfirm={() => void confirmArchive()}
        />
      )}
    </Card>
  )
}

function TeamTab({ vacancyId }: { vacancyId: string }) {
  const vacancy = useQuery(`vacancy-team:${vacancyId}`, () => api.vacancies.get(vacancyId))
  const recruiters = useQuery(`vacancy-recruiter-options:${vacancyId}`, () => api.vacancies.recruiters(vacancyId))
  const [selected, setSelected] = useState<string[] | null>(null)
  const [saved, setSaved] = useState(false)
  const action = useAction()
  const current = selected ?? vacancy.data?.recruiterEmployeeIds ?? []

  function toggle(id: string) {
    setSaved(false)
    setSelected(current.includes(id) ? current.filter((x) => x !== id) : [...current, id])
  }

  async function save() {
    const result = await action.run(() => api.vacancies.setRecruiters(vacancyId, current))
    if (result.ok) {
      setSaved(true)
      vacancy.reload()
      recruiters.reload()
    }
  }

  return (
    <Card title="Ответственные рекрутеры">
      <div className="stack">
        {(vacancy.loading || recruiters.loading) && <Loading />}
        {vacancy.error && <ErrorBox message={vacancy.error} onRetry={vacancy.reload} />}
        {recruiters.error && <ErrorBox message={recruiters.error} onRetry={recruiters.reload} />}
        {asList(recruiters.data).map((recruiter) => (
          <label key={recruiter.id} className="check">
            <input type="checkbox" checked={current.includes(recruiter.id)} onChange={() => toggle(recruiter.id)} />
            <span>{recruiter.fullName}</span>
          </label>
        ))}
        {action.error && <Notice tone="error">{action.error}</Notice>}
        {saved && <Notice tone="success">Сохранено</Notice>}
        <div>
          <Button onClick={save} loading={action.busy} disabled={!vacancy.data || recruiters.loading}>Сохранить</Button>
        </div>
      </div>
    </Card>
  )
}

export function VacancyDetailPage() {
  const { vacancyId = '' } = useParams()
  const { user } = useAuth()
  const canReadDepartments = hasAnyRole(user, ['Admin'])
  const vacancy = useQuery(`vacancy:${vacancyId}`, () => api.vacancies.get(vacancyId))
  const departments = useQuery(canReadDepartments ? 'departments' : null, () => api.departments.list())
  const [tab, setTab] = useState<'board' | 'about' | 'stages' | 'team'>('board')
  const [saving, setSaving] = useState(false)
  const [editing, setEditing] = useState(false)
  const status = useAction()

  async function changeStatus(value: string) {
    const result = await status.run(() => api.vacancies.setStatus(vacancyId, value))
    if (result.ok) vacancy.reload()
  }

  if (vacancy.loading) return <Loading />
  if (vacancy.error) return <ErrorBox message={vacancy.error} onRetry={vacancy.reload} />
  const v = vacancy.data
  if (!v) return null
  const departmentName = asList(departments.data).find((department) => department.id === v.departmentId)?.name

  return (
    <div className="stack-lg">
      <PageHeader
        title={v.title}
        back={{ to: '/app/vacancies', label: 'К вакансиям' }}
        subtitle={
          <span className="row wrap">
            <Badge tone={vacancyTone(v.status)}>{labelOf(vacancyStatusLabels, v.status)}</Badge>
            <span>{[departmentName, labelOf(workFormatLabels, v.workFormat, '')].filter(Boolean).join(' · ')}</span>
          </span>
        }
        actions={
          <>
            <select
              className="select select-inline"
              value={VACANCY_STATUSES.find((s) => s.toLowerCase() === v.status.toLowerCase()) ?? v.status}
              disabled={status.busy}
              onChange={(e) => void changeStatus(e.target.value)}
              aria-label="Статус вакансии"
            >
              {VACANCY_STATUSES.map((s) => (
                <option key={s} value={s}>
                  {vacancyStatusLabels[s]}
                </option>
              ))}
            </select>
            <Button variant="secondary" onClick={() => setEditing(true)}>
              Редактировать
            </Button>
            {v.status.toLowerCase() === 'open' && !status.busy && (
              <LinkButton to={`/app/applications/new?vacancyId=${v.id}`}>Добавить кандидата</LinkButton>
            )}
          </>
        }
      />
      {status.error && <Notice tone="error">{status.error}</Notice>}

      <SegTabs
        value={tab}
        onChange={setTab}
        items={[
          { value: 'board', label: 'Воронка' },
          { value: 'about', label: 'Описание' },
          { value: 'stages', label: 'Этапы' },
          { value: 'team', label: 'Рекрутеры' },
        ]}
      />

      {tab === 'board' && <Kanban vacancyId={vacancyId} canMove />}
      {tab === 'about' && (
        <Card>
          <div className="stack">
            <div className="strong">{formatSalary(v.salaryFrom, v.salaryTo)}</div>
            <div>
              <h3>Описание</h3>
              <p className="prewrap">{v.description || 'Не заполнено'}</p>
            </div>
            <div>
              <h3>Требования</h3>
              <p className="prewrap">{v.requirements || 'Не заполнено'}</p>
            </div>
          </div>
        </Card>
      )}
      {tab === 'stages' && <StagesTab vacancyId={vacancyId} />}
      {tab === 'team' && <TeamTab vacancyId={vacancyId} />}

      {editing && (
        <Modal busy={saving} title="Редактирование вакансии" wide onClose={() => setEditing(false)}>
          <VacancyForm
            initial={v}
            onBusyChange={setSaving}
            onCancel={() => setEditing(false)}
            onSaved={() => {
              setEditing(false)
              vacancy.reload()
            }}
          />
        </Modal>
      )}
    </div>
  )
}