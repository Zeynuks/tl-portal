import { useState } from 'react'
import { api, asList } from '@/api/endpoints'
import { useDebounced, useQuery } from '@/lib/hooks'
import { matchesApplication, matchesCandidate } from '../model/filters'
import { collectPages, readPage } from '@/api/pages'

const pageSize = 30

export function useVacancies(admin: boolean) {
  const [search, setSearch] = useState('')
  const [status, setStatus] = useState('')
  const [departmentId, setDepartmentId] = useState('')
  const [offset, setOffset] = useState(0)
  const q = useDebounced(search.trim())
  const departments = useQuery(admin ? 'departments' : null, () => api.departments.list())
  const employees = useQuery(admin ? 'vacancy-staff' : null, signal => collectPages(api.employees.list, signal))
  const filters = { search: q || undefined, status: status || undefined, departmentId: admin && departmentId || undefined }
  const list = useQuery(JSON.stringify(['vacancies', filters, offset]), () =>
    readPage(page => api.vacancies.list({ ...filters, ...page }), offset, pageSize),
  )
  const names = new Map(employees.data?.map(e => [e.id, e.fullName]))
  const units = new Map(departments.data?.map(d => [d.id, d.name]))
  const items = (list.data?.rows ?? []).map(v => ({
    ...v,
    departmentName: units.get(v.departmentId),
    manager: names.get(v.hiringManagerEmployeeId),
    recruiters: v.recruiterEmployeeIds.map(id => names.get(id)).filter(Boolean).join(', '),
  }))
  return {
    items, departments, employees, list, search, status, departmentId, offset, pageSize,
    setSearch(value: string) { setSearch(value); setOffset(0) },
    setStatus(value: string) { setStatus(value); setOffset(0) },
    setDepartmentId(value: string) { setDepartmentId(value); setOffset(0) },
    next: () => setOffset(offset + pageSize),
    previous: () => setOffset(Math.max(0, offset - pageSize)),
  }
}

export function useCandidates() {
  const [search, setSearch] = useState('')
  const [limit, setLimit] = useState(pageSize)
  const query = useDebounced(search.trim().toLowerCase())
  const email = /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(query) ? query : undefined
  const list = useQuery(JSON.stringify(['candidates', email]), signal =>
    collectPages(page => api.candidates.list({ ...page, email }), signal),
  )
  const filtered = (list.data ?? []).filter(c => matchesCandidate(c, query))
  return {
    list, search, items: filtered.slice(0, limit), limit, hasMore: filtered.length > limit,
    setSearch(value: string) { setSearch(value); setLimit(pageSize) },
    more: () => setLimit(limit + pageSize),
  }
}

export function useApplications(canCreate: boolean, admin: boolean) {
  const [search, setSearch] = useState('')
  const [status, setStatus] = useState('')
  const [vacancyId, setVacancyId] = useState('')
  const [limit, setLimit] = useState(pageSize)
  const q = useDebounced(search.trim())
  const vacancies = useQuery(canCreate ? 'vacancies-all' : null, signal => collectPages(api.vacancies.list, signal))
  const list = useQuery(JSON.stringify(['applications', vacancyId]), signal =>
    collectPages(page => api.applications.list({ vacancyId: vacancyId || undefined, ...page }), signal),
  )
  const canViewEmployeeDirectory = admin
  const employees = useQuery(canViewEmployeeDirectory ? 'employees:application-list' : null, signal => collectPages(api.employees.list, signal))
  const employeeById = new Map(asList(employees.data).map((employee) => [employee.id, employee.fullName]))
  const rawItems = asList(list.data)
  const filtered = rawItems
    .filter(application => matchesApplication(application, status, q))
    .map((application) => ({
      ...application,
      recruiterName: application.recruiterId ? employeeById.get(application.recruiterId) ?? 'Назначен' : undefined,
      mentorName: application.mentorId ? employeeById.get(application.mentorId) ?? 'Назначен' : undefined,
    }))

  return {
    list, vacancies, search, status, vacancyId, items: filtered.slice(0, limit), limit, hasMore: filtered.length > limit,
    setSearch(value: string) { setSearch(value); setLimit(pageSize) },
    setStatus(value: string) { setStatus(value); setLimit(pageSize) },
    setVacancyId(value: string) { setVacancyId(value); setLimit(pageSize) },
    more: () => setLimit(limit + pageSize),
  }
}
