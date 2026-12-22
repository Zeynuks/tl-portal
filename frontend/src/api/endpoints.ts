import { collectPages } from './pages'
import { request, requestBlob } from './client'
import type { Query } from './client'
import type {
  ApplicationDetail,
  ApplicationRow,
  Candidate,
  CandidateInput,
  InvitationState,
  CandidateMentor,
  CabinetApplication,
  ChatMessage,
  Department,
  DocumentInfo,
  Employee,
  EmployeeCreateInput,
  EmployeeUpdateInput,
  KanbanBoard,
  ListResponse,
  Note,
  Profile,
  ProfileInput,
  RejectionReason,
  Role,
  RolePermissionCatalog,
  Stage,
  StageEvent,
  Vacancy,
  VacancyInput,
} from './types'

const enc = encodeURIComponent
const array = <T>(value: T[] | null | undefined): T[] => value ?? []

export function asList<T>(r: ListResponse<T> | undefined | null): T[] {
  if (!r) return []
  return Array.isArray(r) ? r : (r.items ?? [])
}

function fileForm(file: File): FormData {
  const form = new FormData()
  form.append('File', file)
  return form
}

interface CandidateDto {
  removal?: Candidate['removal']
  canInvite: boolean
  id: string
  email: string
  firstName: string
  lastName: string
  phone?: string | null
  hhProfileUrl?: string | null
  avatarFileId?: string | null
  status: string
}
interface DepartmentDto {
  id: string
  name: string
  managerEmployeeId?: string | null
}
interface EmployeeDto {
  id: string
  accountId: string
  departmentId: string
  firstName: string
  lastName: string
  email: string
  phone?: string | null
  avatarFileId?: string | null
  status: string
  roles?: string[] | null
}
interface VacancyDto {
  id: string
  departmentId: string
  hiringManagerEmployeeId: string
  title: string
  description: string
  requirements: string
  salaryMin?: number | null
  salaryMax?: number | null
  workMode: string
  status: string
  recruiterEmployeeIds?: string[] | null
}
interface StageDto {
  id: string
  name: string
  position: number
  archivedAt?: string | null
}
interface ApplicationSummaryDto {
  id: string
  vacancyId: string
  vacancyTitle: string
  currentStageId: string
  currentStageName: string
  sequenceNumber: number
  outcome?: string | null
}
interface StaffApplicationSummaryDto {
  application: ApplicationSummaryDto
  candidateId: string
  candidateFirstName: string
  candidateLastName: string
  sourceId: string
  recruiterEmployeeId: string
  mentorEmployeeId: string
}
interface StageDtoEvent {
  fromStageId?: string | null
  fromStageName?: string | null
  toStageId: string
  toStageName: string
  sequenceNumber: number
  changedAt: string
}
interface StaffStageDtoEvent {
  transition: StageDtoEvent
  changedByAccountId: string
  feedback?: string | null
}
interface StaffApplicationDetailDto {
  summary: StaffApplicationSummaryDto
  rejectionReasonId?: string | null
  history?: StaffStageDtoEvent[] | null
}
interface CandidateApplicationDetailDto {
  summary: ApplicationSummaryDto
  history?: StageDtoEvent[] | null
  recruiter?: { firstName: string; lastName: string; email: string; phone?: string | null } | null
  mentor?: { firstName: string; lastName: string; email: string; phone?: string | null } | null
}
interface CandidateDocumentDto {
  id: string
  name: string
  contentType: string
  sizeBytes: number
  label?: string | null
  uploadedAt: string
}
interface ApplicationNoteDto {
  id: string
  authorAccountId: string
  body: string
  createdAt: string
}
interface ChatSummaryDto {
  applicationId: string
  lastReadAt?: string | null
  unreadCount: number
  participants?: { accountId: string; firstName?: string | null; lastName?: string | null }[] | null
}
interface ChatMessageDto {
  id: string
  authorAccountId: string
  body?: string | null
  sentAt: string
  attachments?: { id: string; name: string; contentType: string; sizeBytes: number }[] | null
}
interface VacancyRecruiterDto {
  employeeId: string
  firstName: string
  lastName: string
}
interface KanbanColumnDto {
  stageId: string
  name: string
  position: number
  activeCount: number
}
interface CreatedApplicationDto {
  id: string
}

function fullName(firstName?: string | null, lastName?: string | null): string {
  return [firstName, lastName].filter(Boolean).join(' ').trim()
}
function mapCandidate(dto: CandidateDto): Candidate {
  return {
    removal: dto.removal,
    canInvite: dto.canInvite,
    id: dto.id,
    firstName: dto.firstName,
    lastName: dto.lastName,
    fullName: fullName(dto.firstName, dto.lastName),
    email: dto.email,
    phone: dto.phone,
    hhProfileUrl: dto.hhProfileUrl,
    avatarFileId: dto.avatarFileId,
    status: dto.status,
  }
}
function mapContact(dto: { firstName: string; lastName: string; email: string; phone?: string | null }, id = '') {
  return { id, firstName: dto.firstName, lastName: dto.lastName, fullName: fullName(dto.firstName, dto.lastName), email: dto.email, phone: dto.phone }
}
function mapEmployee(dto: EmployeeDto): Employee {
  return {
    id: dto.id,
    fullName: fullName(dto.firstName, dto.lastName),
    firstName: dto.firstName,
    lastName: dto.lastName,
    email: dto.email,
    phone: dto.phone,
    roles: array(dto.roles).filter((role): role is Role => ['Admin', 'Recruiter', 'Mentor', 'Candidate'].includes(role)),
    departmentId: dto.departmentId,
    avatarFileId: dto.avatarFileId,
    status: dto.status,
    isBlocked: dto.status.toLowerCase() !== 'active',
  }
}
function mapVacancy(dto: VacancyDto): Vacancy {
  return {
    id: dto.id,
    title: dto.title,
    status: dto.status,
    departmentId: dto.departmentId,
    hiringManagerEmployeeId: dto.hiringManagerEmployeeId,
    workFormat: dto.workMode,
    salaryFrom: dto.salaryMin,
    salaryTo: dto.salaryMax,
    description: dto.description,
    requirements: dto.requirements,
    recruiterEmployeeIds: array(dto.recruiterEmployeeIds),
  }
}
function mapStage(dto: StageDto): Stage {
  return { id: dto.id, name: dto.name, order: dto.position, isArchived: !!dto.archivedAt }
}
function mapDocument(dto: CandidateDocumentDto): DocumentInfo {
  return { id: dto.id, fileName: dto.name, name: dto.name, contentType: dto.contentType, sizeBytes: dto.sizeBytes, label: dto.label, uploadedAt: dto.uploadedAt }
}
function mapAppSummary(dto: StaffApplicationSummaryDto): ApplicationRow {
  const application = dto.application
  return {
    id: application.id,
    candidateId: dto.candidateId,
    candidateName: fullName(dto.candidateFirstName, dto.candidateLastName),
    vacancyId: application.vacancyId,
    vacancyTitle: application.vacancyTitle,
    currentStageId: application.currentStageId,
    currentStageName: application.currentStageName,
    sequenceNumber: application.sequenceNumber,
    outcome: application.outcome,
    recruiterId: dto.recruiterEmployeeId,
    mentorId: dto.mentorEmployeeId,
  }
}
function mapCandidateSummary(dto: ApplicationSummaryDto): CabinetApplication {
  return {
    id: dto.id,
    vacancyId: dto.vacancyId,
    vacancyTitle: dto.vacancyTitle,
    currentStageId: dto.currentStageId,
    currentStageName: dto.currentStageName,
    outcome: dto.outcome,
  }
}
function mapStageEvent(dto: StageDtoEvent, extra?: StaffStageDtoEvent): StageEvent {
  return {
    id: String(dto.sequenceNumber),
    fromStageName: dto.fromStageName,
    toStageName: dto.toStageName,
    toStageId: dto.toStageId,
    sequenceNumber: dto.sequenceNumber,
    comment: extra?.feedback,
    authorName: extra ? 'Сотрудник' : undefined,
    createdAt: dto.changedAt,
  }
}
function mapChatMessage(dto: ChatMessageDto): ChatMessage {
  return {
    id: dto.id,
    senderId: dto.authorAccountId,
    senderName: 'Участник',
    body: dto.body,
    createdAt: dto.sentAt,
    attachments: array(dto.attachments).map((a) => ({ fileId: a.id, fileName: a.name, sizeBytes: a.sizeBytes, contentType: a.contentType })),
  }
}

export const api = {
  auth: {
    login: (email: string, password: string) =>
      request<{ accessToken: string; accessExpiresAt: string }>('/api/auth/login', { method: 'POST', body: { email, password }, errors: { 401: 'Проверьте почту и пароль.' } }),
    logout: () => request('/api/auth/logout', { method: 'POST' }),
    activate: (body: { token: string; code: string; password: string }) =>
      request('/api/invitations/activate', {
        method: 'POST', body,
        errors: { 400: 'Проверьте код, пароль и ссылку из последнего письма. Если приглашение устарело, запросите новое у рекрутера.' },
      }),
  },

  me: {
    profile: async () => mapCandidate(await request<CandidateDto>('/api/me/profile')) as Profile,
    updateProfile: async (body: ProfileInput) =>
      mapCandidate(await request<CandidateDto>('/api/me/profile', { method: 'PUT', body })),
    uploadAvatar: (file: File) => request('/api/me/profile/avatar', { method: 'PUT', form: fileForm(file) }),
    avatarBlob: async () => (await requestBlob('/api/me/profile/avatar')).blob,
    applications: async () =>
      request<ApplicationSummaryDto[]>('/api/me/applications').then((items) => items.map(mapCandidateSummary)),
    application: async (id: string) => {
      const dto = await request<CandidateApplicationDetailDto>(`/api/me/applications/${enc(id)}`)
      const { summary, history = [], recruiter, mentor } = dto
      const stages = Array.from(new Map(array(history).map((h) => [h.toStageId, { id: h.toStageId, name: h.toStageName, order: h.sequenceNumber }])).values())
      return {
        ...mapCandidateSummary(summary),
        stages,
        recruiter: recruiter ? mapContact(recruiter) : null,
        mentor: mentor ? mapContact(mentor) : null,
      }
    },
    documents: async () => request<CandidateDocumentDto[]>('/api/me/documents').then((items) => items.map(mapDocument)),
    uploadDocument: (file: File) => request<CandidateDocumentDto>('/api/me/documents', { method: 'POST', form: fileForm(file) }).then(mapDocument),
    documentBlob: async (fileId: string) => (await requestBlob(`/api/me/documents/${enc(fileId)}`)).blob,
  },

  departments: {
    list: () => collectPages(query => request<DepartmentDto[]>('/api/departments', { query })),
    get: (id: string) => request<DepartmentDto>(`/api/departments/${enc(id)}`),
    create: (name: string) => request<Department>('/api/departments', { method: 'POST', body: { name } }),
    rename: async (id: string, name: string) => {
      const current = await api.departments.get(id)
      return request<Department>(`/api/departments/${enc(id)}`, { method: 'PUT', body: { name, managerEmployeeId: current.managerEmployeeId ?? null } })
    },
    update: (id: string, body: { name: string; managerEmployeeId: string | null }) =>
      request<Department>(`/api/departments/${enc(id)}`, { method: 'PUT', body }),
  },

  employees: {
    list: async (query: Query = {}) =>
      request<EmployeeDto[]>('/api/employees', { query: { ...query, offset: Number(query.offset ?? 0), limit: Math.min(100, Number(query.limit ?? 100)) } }).then((items) => items.map(mapEmployee)),
    get: async (id: string) => mapEmployee(await request<EmployeeDto>(`/api/employees/${enc(id)}`)),
    create: async (body: EmployeeCreateInput) =>
      mapEmployee(await request<EmployeeDto>('/api/employees', { method: 'POST', body })),
    update: async (id: string, body: EmployeeUpdateInput) =>
      mapEmployee(await request<EmployeeDto>(`/api/employees/${enc(id)}`, { method: 'PUT', body })),
    block: (id: string) => request(`/api/employees/${enc(id)}/block`, { method: 'POST' }),
    unblock: (id: string) => request(`/api/employees/${enc(id)}/unblock`, { method: 'POST' }),
  },

  vacancies: {
    departments: () => request<{ id: string; name: string }[]>('/api/vacancies/departments'),
    managers: (id: string) => request<{ employeeId: string; displayName: string }[]>(
      `/api/vacancies/departments/${enc(id)}/hiring-managers`,
    ),
    list: async (query: Query = {}) =>
      request<VacancyDto[]>('/api/vacancies', { query: { ...query, offset: Number(query.offset ?? 0), limit: Math.min(100, Number(query.limit ?? 100)) } }).then((items) => items.map(mapVacancy)),
    get: async (id: string) => mapVacancy(await request<VacancyDto>(`/api/vacancies/${enc(id)}`)),
    create: async (body: VacancyInput) => mapVacancy(await request<VacancyDto>('/api/vacancies', { method: 'POST', body })),
    update: async (id: string, body: VacancyInput) =>
      mapVacancy(await request<VacancyDto>(`/api/vacancies/${enc(id)}`, { method: 'PUT', body })),
    setStatus: (id: string, status: string) =>
      request(`/api/vacancies/${enc(id)}/status`, { method: 'PUT', body: { status } }),
    stages: async (id: string) => request<StageDto[]>(`/api/vacancies/${enc(id)}/stages`).then((items) => items.map(mapStage)),
    addStage: async (id: string, name: string) => {
      const stages = await api.vacancies.stages(id)
      const position = stages.reduce((max, stage) => Math.max(max, stage.order), 0) + 1
      return mapStage(await request<StageDto>(`/api/vacancies/${enc(id)}/stages`, { method: 'POST', body: { name, position } }))
    },
    reorderStages: async (id: string, stageIds: string[]) => {
      // Archived stages keep their positions on the backend. Reorder only among the
      // current active positions so no move collides with an archived stage.
      const current = await api.vacancies.stages(id)
      const activePositions = current
        .filter((stage) => !stage.isArchived)
        .sort((a, b) => a.order - b.order)
        .map((stage) => stage.order)
      if (stageIds.length !== activePositions.length) {
        throw new Error('Список этапов изменился. Обновите страницу и повторите действие.')
      }
      for (let index = 0; index < stageIds.length; index += 1) {
        await request(`/api/vacancies/${enc(id)}/stages/${enc(stageIds[index])}/position`, {
          method: 'PUT',
          body: { position: activePositions[index] },
        })
      }
    },
    archiveStage: (id: string, stageId: string) =>
      request(`/api/vacancies/${enc(id)}/stages/${enc(stageId)}`, { method: 'DELETE' }),
    recruiters: async (id: string) => {
      const [vacancy, available] = await Promise.all([
        request<VacancyDto>(`/api/vacancies/${enc(id)}`),
        collectPages(query => request<VacancyRecruiterDto[]>(`/api/vacancies/${enc(id)}/recruiters/available`, { query })),
      ])
      const options = new Map<string, { id: string; fullName: string }>(available.map((employee) => [
        employee.employeeId,
        { id: employee.employeeId, fullName: fullName(employee.firstName, employee.lastName) },
      ] as const))
      for (const employeeId of array(vacancy.recruiterEmployeeIds)) {
        if (!options.has(employeeId)) {
          options.set(employeeId, { id: employeeId, fullName: `Назначен (${employeeId.slice(0, 8)})` })
        }
      }
      return [...options.values()]
    },
    setRecruiters: async (id: string, recruiterIds: string[]) => {
      const vacancy = await request<VacancyDto>(`/api/vacancies/${enc(id)}`)
      const current = new Set(array(vacancy.recruiterEmployeeIds))
      const next = new Set(recruiterIds)
      for (const employeeId of next) {
        if (!current.has(employeeId)) {
          await request(`/api/vacancies/${enc(id)}/recruiters/${enc(employeeId)}`, { method: 'PUT' })
        }
      }
      for (const employeeId of current) {
        if (!next.has(employeeId)) {
          await request(`/api/vacancies/${enc(id)}/recruiters/${enc(employeeId)}`, { method: 'DELETE' })
        }
      }
    },
    kanban: async (id: string): Promise<KanbanBoard> => {
      const [columns, applications] = await Promise.all([
        request<KanbanColumnDto[]>(`/api/vacancies/${enc(id)}/kanban`),
        collectPages(page => api.applications.list({ vacancyId: id, activeOnly: true, ...page })),
      ])
      return {
        stages: columns.map((column) => ({
          id: column.stageId,
          name: column.name,
          order: column.position,
          activeCount: column.activeCount,
          cards: applications
            .filter((app) => app.currentStageId === column.stageId)
            .map((app) => ({
              applicationId: app.id,
              candidateId: app.candidateId,
              candidateName: app.candidateName,
              version: app.sequenceNumber,
              recruiterName: app.recruiterName,
            })),
        })),
      }
    },
  },

  candidates: {
    list: async (query: Query = {}) => request<CandidateDto[]>('/api/candidates', { query: { ...query, offset: Number(query.offset ?? 0), limit: Math.min(100, Number(query.limit ?? 100)) } }).then((items) => items.map(mapCandidate)),
    get: async (id: string) => mapCandidate(await request<CandidateDto>(`/api/candidates/${enc(id)}`)),
    create: async (body: CandidateInput) => mapCandidate(await request<CandidateDto>('/api/candidates', {
        method: 'POST', body,
        errors: { 409: 'Этот email уже занят. Проверьте адрес или выберите существующего кандидата.' },
      })),
    update: async (id: string, body: ProfileInput) =>
      mapCandidate(await request<CandidateDto>(`/api/candidates/${enc(id)}`, { method: 'PUT', body })),
    block: (id: string) => request(`/api/candidates/${enc(id)}/block`, {
      method: 'POST',
      errors: { 409: 'Заблокировать можно только активный аккаунт кандидата. Обновите карточку.' },
    }),
    unblock: (id: string) => request(`/api/candidates/${enc(id)}/unblock`, {
      method: 'POST',
      errors: { 409: 'Разблокировать можно только заблокированный аккаунт кандидата. Обновите карточку.' },
    }),
    remove: (id: string, archive: boolean) => request(`/api/candidates/${enc(id)}`, {
      method: 'DELETE',
      query: { archive },
      errors: {
        404: 'Кандидат уже удалён или архивирован. Вернитесь в каталог.',
        409: 'Данные кандидата изменились. Закройте окно и проверьте доступные действия в карточке.',
      },
    }),
    latest: (id: string) => request<InvitationState>(`/api/candidates/${enc(id)}/invitations/latest`, {
      errors: { 404: 'Управлять приглашением может его автор или администратор.' },
    }),
    resend: (id: string) => request(`/api/invitations/${enc(id)}/resend`, {
      method: 'POST',
      errors: {
        409: 'Аккаунт уже активирован или заблокирован. Обновите карточку.',
        429: 'Между отправками должна пройти минута. Попробуйте чуть позже.',
        503: 'Новое приглашение сохранено, но письмо не доставлено. Повторите отправку через минуту.',
      },
    }),
    revoke: (id: string) => request(`/api/invitations/${enc(id)}/revoke`, {
      method: 'POST',
      errors: { 409: 'Кандидат уже принял приглашение. Обновите карточку.' },
    }),
    invite: (id: string) => request(`/api/candidates/${enc(id)}/invitations`, {
      method: 'POST',
      errors: {
        409: 'Не удалось отправить приглашение. Проверьте, не приглашён ли кандидат ранее и не активирован ли его аккаунт.',
        503: 'Не удалось отправить письмо. Повторите попытку позже.',
      },
    }),
    documents: async (id: string) => request<CandidateDocumentDto[]>(`/api/candidates/${enc(id)}/documents`, {
      errors: { 404: 'Документы кандидата пока недоступны. Проверьте, добавлен ли кандидат на вашу вакансию.' },
    }).then((items) => items.map(mapDocument)),
    uploadDocument: async (id: string, file: File) => mapDocument(await request<CandidateDocumentDto>(`/api/candidates/${enc(id)}/documents`, { method: 'POST', form: fileForm(file) })),
    documentBlob: async (candidateId: string, fileId: string) =>
      (await requestBlob(`/api/candidates/${enc(candidateId)}/documents/${enc(fileId)}`)).blob,
  },

  applications: {
    list: async (query: Query = {}) =>
      request<StaffApplicationSummaryDto[]>('/api/applications', { query: { vacancyId: query.vacancyId, candidateId: query.candidateId, stageId: query.stageId, activeOnly: query.activeOnly, offset: query.offset ?? 0, limit: Math.min(100, Number(query.limit ?? 100)) } }).then((items) => items.map(mapAppSummary)),
    get: async (id: string): Promise<ApplicationDetail> => {
      const dto = await request<StaffApplicationDetailDto>(`/api/applications/${enc(id)}`)
      const summary = mapAppSummary(dto.summary)
      return {
        ...summary,
        version: summary.sequenceNumber,
        history: array(dto.history).map((h) => mapStageEvent(h.transition, h)),
        rejectionReasonId: dto.rejectionReasonId,
      }
    },
    recruiters: (id: string) => request<{ employeeId: string; displayName: string }[]>(
      `/api/applications/vacancies/${enc(id)}/recruiters`,
    ),
    sources: () => request<{ id: string; name: string }[]>('/api/applications/sources'),
    create: async (body: {
      candidateEmail: string
      vacancyId: string
      sourceId: string
      recruiterEmployeeId: string
      mentorEmployeeId: string
    }) =>
      request<CreatedApplicationDto>('/api/applications', {
        method: 'POST', body,
        errors: { 409: 'Проверьте, доступен ли кандидат для отбора и есть ли у открытой вакансии хотя бы один этап. Возможно, отклик уже создан.' },
      }),
    moveStage: (id: string, body: { stageId: string; feedback: string | null; expectedSequence: number }) =>
      request(`/api/applications/${enc(id)}/stage-transitions`, { method: 'POST', body }),
    addStageFeedback: (id: string, sequence: number, feedback: string) =>
      request<void>(`/api/applications/${enc(id)}/stage-transitions/${sequence}/feedback`, {
        method: 'POST', body: { feedback },
      }),
    decide: (id: string, body: { outcome: string; rejectionReasonId: string | null }) =>
      request(`/api/applications/${enc(id)}/decision`, { method: 'POST', body }),
    notes: async (id: string, offset: number, limit: number) =>
      request<ApplicationNoteDto[]>(`/api/applications/${enc(id)}/notes`, { query: { offset, limit: Math.min(100, limit) } }).then((items) => items.map((n) => ({
        id: n.id,
        authorName: 'Сотрудник',
        body: n.body,
        createdAt: n.createdAt,
      } as Note))),
    addNote: (id: string, body: string) =>
      request<ApplicationNoteDto>(`/api/applications/${enc(id)}/notes`, { method: 'POST', body: { body } }).then((n) => ({ id: n.id, authorName: 'Вы', body: n.body, createdAt: n.createdAt })),
    mentors: async (query: Query = {}) =>
      request<{ employeeId: string; firstName: string; lastName: string }[]>('/api/applications/mentors', { query: { offset: 0, limit: 100, ...query } }).then((items): CandidateMentor[] => items.map((m) => ({ ...m, fullName: fullName(m.firstName, m.lastName) }))),
  },

  rejectionReasons: {
    list: () => request<RejectionReason[]>('/api/applications/rejection-reasons'),
  },

  chat: {
    summary: async (base: string) => {
      const summary = await request<ChatSummaryDto>(base)
      return {
        unreadCount: summary.unreadCount,
        lastReadAt: summary.lastReadAt,
        participants: array(summary.participants).map((person) => ({
          accountId: person.accountId,
          fullName: fullName(person.firstName, person.lastName) || 'Участник',
        })),
      }
    },
    messages: async (base: string, limit: number, beforeMessageId?: string) =>
      request<ChatMessageDto[]>(`${base}/messages`, { query: { limit: Math.min(100, limit), beforeMessageId } }).then((items) => items.map(mapChatMessage)),
    send: (base: string, body: string, files: File[]) => {
      if (files.length === 0) return request<ChatMessageDto>(`${base}/messages`, { method: 'POST', body: { body } }).then(mapChatMessage)
      if (files.length > 5) throw new Error('Можно прикрепить не более пяти файлов')
      const form = new FormData()
      form.append('Body', body)
      files.forEach((f) => form.append('Files', f))
      return request<ChatMessageDto>(`${base}/messages/with-attachments`, { method: 'POST', form }).then(mapChatMessage)
    },
    markRead: (base: string, throughMessageId: string) =>
      request(`${base}/read-state`, { method: 'PUT', body: { throughMessageId } }),
    attachmentBlob: async (base: string, messageId: string, fileId: string) =>
      (await requestBlob(`${base}/messages/${enc(messageId)}/attachments/${enc(fileId)}`)).blob,
  },

  roles: {
    catalog: () => request<RolePermissionCatalog>('/api/roles'),
    grant: (roleCode: string, permissionCode: string) =>
      request(`/api/roles/${enc(roleCode)}/permissions/${enc(permissionCode)}`, { method: 'PUT' }),
    revoke: (roleCode: string, permissionCode: string) =>
      request(`/api/roles/${enc(roleCode)}/permissions/${enc(permissionCode)}`, { method: 'DELETE' }),
  },
}