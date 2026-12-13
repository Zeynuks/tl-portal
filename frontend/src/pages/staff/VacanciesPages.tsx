import { useState } from 'react'
import type { FormEvent } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { api, asList } from '../../api/endpoints'
import { hasAnyRole, useAuth } from '../../auth/authContext'
import type { Vacancy, VacancyInput } from '../../api/types'
import {
  Badge,
  Button,
  Card,
  Empty,
  ErrorBox,
  Field,
  LinkButton,
  Loading,
  MoreButton,
  Notice,
  PageHeader,
} from '../../components/ui'
import {
  VACANCY_STATUSES,
  formatSalary,
  labelOf,
  vacancyStatusLabels,
  vacancyTone,
  workFormatLabels,
} from '../../lib/format'
import { useAction, useDebounced, useQuery } from '../../lib/hooks'

export function VacancyForm({
  initial,
  onSaved,
  onCancel,
}: {
  initial?: Vacancy
  onSaved: (v: Vacancy) => void
  onCancel?: () => void
}) {
  const { user } = useAuth()
  const isAdmin = hasAnyRole(user, ['Admin'])
  const departments = useQuery(isAdmin ? 'departments' : null, () => api.departments.list())
  const employees = useQuery(isAdmin ? 'employees:vacancy-managers' : null, () => api.employees.list({ offset: 0, limit: 100 }))
  const knownVacancies = useQuery(!isAdmin && !initial ? 'vacancies:known-department-manager-pairs' : null, () => api.vacancies.list({ offset: 0, limit: 100 }))
  const [title, setTitle] = useState(initial?.title ?? '')
  const [departmentId, setDepartmentId] = useState(initial?.departmentId ?? '')
  const [hiringManagerEmployeeId, setHiringManagerEmployeeId] = useState(initial?.hiringManagerEmployeeId ?? '')
  const [workFormat, setWorkFormat] = useState(initial?.workFormat ?? 'Onsite')
  const [salaryFrom, setSalaryFrom] = useState(initial?.salaryFrom?.toString() ?? '')
  const [salaryTo, setSalaryTo] = useState(initial?.salaryTo?.toString() ?? '')
  const [description, setDescription] = useState(initial?.description ?? '')
  const [requirements, setRequirements] = useState(initial?.requirements ?? '')
  const action = useAction()

  const managers = asList(employees.data).filter((employee) => employee.departmentId === departmentId && !employee.isBlocked)
  const knownPairs = Array.from(new Map(asList(knownVacancies.data).map((vacancy) => [
    `${vacancy.departmentId}|${vacancy.hiringManagerEmployeeId}`,
    vacancy,
  ])).values())
  const canChooseOrg = isAdmin || !!initial || knownPairs.length > 0

  async function submit(e: FormEvent) {
    e.preventDefault()
    if (!departmentId || !hiringManagerEmployeeId) return
    const body: VacancyInput = {
      title: title.trim(),
      departmentId,
      hiringManagerEmployeeId,
      workMode: workFormat,
      salaryMin: salaryFrom === '' ? null : Number(salaryFrom),
      salaryMax: salaryTo === '' ? null : Number(salaryTo),
      description: description.trim(),
      requirements: requirements.trim(),
    }
    const result = await action.run(() => (initial ? api.vacancies.update(initial.id, body) : api.vacancies.create(body)))
    if (result.ok) onSaved(result.value)
  }

  return (
    <form className="stack" onSubmit={submit}>
      {!isAdmin && !initial && knownPairs.length === 0 && (
        <Notice tone="warn">
          API не предоставляет рекрутеру справочники подразделений и сотрудников. Для первой вакансии попросите администратора создать вакансию или назначить руководителя подразделения.
        </Notice>
      )}
      {!isAdmin && initial && (
        <Notice tone="info">
          Подразделение и нанимающий руководитель сохранены из текущей вакансии. API не предоставляет рекрутеру доступ к справочникам для их замены.
        </Notice>
      )}
      <Field label="Название вакансии">
        <input className="input" required value={title} onChange={(e) => setTitle(e.target.value)} />
      </Field>
      {isAdmin ? (
        <div className="form-grid">
          <Field label="Подразделение">
            <select
              className="select"
              required
              value={departmentId}
              onChange={(e) => {
                setDepartmentId(e.target.value)
                setHiringManagerEmployeeId('')
              }}
            >
              <option value="">Выберите подразделение</option>
              {asList(departments.data).map((department) => (
                <option key={department.id} value={department.id}>{department.name}</option>
              ))}
            </select>
          </Field>
          <Field label="Нанимающий руководитель" hint="Руководитель должен относиться к выбранному подразделению.">
            <select
              className="select"
              required
              value={hiringManagerEmployeeId}
              onChange={(e) => setHiringManagerEmployeeId(e.target.value)}
              disabled={!departmentId || employees.loading}
            >
              <option value="">Выберите сотрудника</option>
              {managers.map((employee) => (
                <option key={employee.id} value={employee.id}>{employee.fullName}</option>
              ))}
            </select>
            {departmentId && !employees.loading && managers.length === 0 && (
              <span className="muted small">В этом подразделении нет активных сотрудников. Добавьте сотрудника или назначьте его в подразделение.</span>
            )}
          </Field>
          {departments.error && <ErrorBox message={departments.error} />}
          {employees.error && <ErrorBox message={employees.error} />}
        </div>
      ) : initial ? (
        <Field label="Подразделение / руководитель">
          <input className="input" value={`${initial.departmentId} / ${initial.hiringManagerEmployeeId}`} disabled />
        </Field>
      ) : (
        <Field label="Подразделение и руководитель" hint="Можно выбрать только уже известную пару из вакансии, доступной вашему аккаунту.">
          <select
            className="select"
            required
            value={departmentId && hiringManagerEmployeeId ? `${departmentId}|${hiringManagerEmployeeId}` : ''}
            onChange={(e) => {
              const [nextDepartmentId, nextManagerId] = e.target.value.split('|')
              setDepartmentId(nextDepartmentId ?? '')
              setHiringManagerEmployeeId(nextManagerId ?? '')
            }}
          >
            <option value="">Выберите доступную комбинацию</option>
            {knownPairs.map((vacancy) => (
              <option key={`${vacancy.departmentId}|${vacancy.hiringManagerEmployeeId}`} value={`${vacancy.departmentId}|${vacancy.hiringManagerEmployeeId}`}>
                {vacancy.title} · отдел {vacancy.departmentId.slice(0, 8)} · руководитель {vacancy.hiringManagerEmployeeId.slice(0, 8)}
              </option>
            ))}
          </select>
          {knownVacancies.error && <ErrorBox message={knownVacancies.error} />}
        </Field>
      )}
      <Field label="Формат работы">
        <select className="select" value={workFormat} onChange={(e) => setWorkFormat(e.target.value)}>
          {Object.entries(workFormatLabels).map(([value, label]) => <option key={value} value={value}>{label}</option>)}
        </select>
      </Field>
      <div className="form-grid">
        <Field label="Зарплата от, ₽">
          <input className="input" type="number" min={0} value={salaryFrom} onChange={(e) => setSalaryFrom(e.target.value)} />
        </Field>
        <Field label="Зарплата до, ₽">
          <input className="input" type="number" min={0} value={salaryTo} onChange={(e) => setSalaryTo(e.target.value)} />
        </Field>
      </div>
      <Field label="Описание">
        <textarea className="textarea" rows={5} value={description} onChange={(e) => setDescription(e.target.value)} />
      </Field>
      <Field label="Требования">
        <textarea className="textarea" rows={5} value={requirements} onChange={(e) => setRequirements(e.target.value)} />
      </Field>
      {action.error && <Notice tone="error">{action.error}</Notice>}
      <div className="row">
        <Button type="submit" loading={action.busy} disabled={!departmentId || !hiringManagerEmployeeId || !canChooseOrg || (isAdmin && (departments.loading || employees.loading))}>
          {initial ? 'Сохранить' : 'Создать вакансию'}
        </Button>
        {onCancel && <Button variant="ghost" onClick={onCancel}>Отмена</Button>}
      </div>
    </form>
  )
}

export function VacanciesListPage() {
  const { user } = useAuth()
  const canFilterDepartments = hasAnyRole(user, ['Admin'])
  const [search, setSearch] = useState('')
  const [status, setStatus] = useState('')
  const [departmentId, setDepartmentId] = useState('')
  const [limit, setLimit] = useState(30)
  const q = useDebounced(search.trim())
  const departments = useQuery(canFilterDepartments ? 'departments' : null, () => api.departments.list())
  const list = useQuery(JSON.stringify(['vacancies', q, status, canFilterDepartments ? departmentId : '', limit]), () =>
    api.vacancies.list({ search: q || undefined, status: status || undefined, departmentId: canFilterDepartments ? departmentId || undefined : undefined, offset: 0, limit }),
  )
  const departmentNames = new Map(asList(departments.data).map((department) => [department.id, department.name]))
  const items = asList(list.data).map((vacancy) => ({
    ...vacancy,
    departmentName: departmentNames.get(vacancy.departmentId) ?? null,
  }))

  return (
    <div className="stack-lg">
      <PageHeader
        title="Вакансии"
        subtitle="Откройте вакансию, чтобы увидеть воронку кандидатов"
        actions={<LinkButton to="/app/vacancies/new">Новая вакансия</LinkButton>}
      />
      <div className="filters">
        <input className="input" placeholder="Поиск по названию" value={search} onChange={(e) => setSearch(e.target.value)} />
        <select className="select" value={status} onChange={(e) => setStatus(e.target.value)}>
          <option value="">Все статусы</option>
          {VACANCY_STATUSES.map((s) => <option key={s} value={s}>{vacancyStatusLabels[s]}</option>)}
        </select>
        {canFilterDepartments && (
          <select className="select" value={departmentId} onChange={(e) => setDepartmentId(e.target.value)}>
            <option value="">Все подразделения</option>
            {asList(departments.data).map((d) => <option key={d.id} value={d.id}>{d.name}</option>)}
          </select>
        )}
      </div>

      {list.loading && <Loading />}
      {list.error && <ErrorBox message={list.error} onRetry={list.reload} />}
      {!list.loading && !list.error && items.length === 0 && <Empty title="Вакансий не найдено" text="Измените фильтры или создайте новую вакансию." />}
      <div className="grid-3">
        {items.map((v) => (
          <Link key={v.id} to={`/app/vacancies/${v.id}`} className="card card-link vacancy-card">
            <div className="row-between">
              <Badge tone={vacancyTone(v.status)}>{labelOf(vacancyStatusLabels, v.status)}</Badge>
            </div>
            <h3>{v.title}</h3>
            <div className="muted small">{[v.departmentName, labelOf(workFormatLabels, v.workFormat, '')].filter(Boolean).join(' · ')}</div>
            <div className="strong">{formatSalary(v.salaryFrom, v.salaryTo)}</div>
          </Link>
        ))}
      </div>
      {limit < 100 && <MoreButton shown={items.length} limit={limit} onMore={() => setLimit((l) => Math.min(100, l + 30))} />}
    </div>
  )
}

export function VacancyCreatePage() {
  const navigate = useNavigate()
  return (
    <div className="container-narrow stack-lg">
      <PageHeader title="Новая вакансия" back={{ to: '/app/vacancies', label: 'К вакансиям' }} />
      <Card>
        <VacancyForm onSaved={(v) => navigate(`/app/vacancies/${v.id}`)} onCancel={() => navigate('/app/vacancies')} />
      </Card>
    </div>
  )
}
