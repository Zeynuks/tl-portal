export type Role = 'Admin' | 'Recruiter' | 'Mentor' | 'Candidate'

export interface Paged<T> {
  items: T[]
  total?: number
}
export type ListResponse<T> = T[] | Paged<T>

/** UI-facing profile/contact model. API DTOs are normalized in endpoints.ts. */
export interface Contact {
  id: string
  fullName: string
  firstName?: string
  lastName?: string
  email?: string | null
  phone?: string | null
  telegram?: string | null
  hhProfileUrl?: string | null
  position?: string | null
  avatarFileId?: string | null
}
export type Profile = Contact
export interface ProfileInput {
  firstName: string
  lastName: string
  phone: string | null
  hhProfileUrl: string | null
}

export interface Department {
  id: string
  name: string
  managerEmployeeId?: string | null
}

export interface Employee {
  id: string
  fullName: string
  firstName: string
  lastName: string
  email: string
  phone?: string | null
  roles: Role[]
  departmentId: string
  departmentName?: string | null
  avatarFileId?: string | null
  status: string
  isBlocked: boolean
}
export interface EmployeeCreateInput {
  email: string
  password: string
  firstName: string
  lastName: string
  phone: string | null
  roles: Role[]
  departmentId: string
}
export interface EmployeeUpdateInput {
  email?: string
  password?: string
  firstName: string
  lastName: string
  phone: string | null
  roles: Role[]
  departmentId: string
}

export interface Stage {
  id: string
  name: string
  order: number
  isArchived?: boolean
}

export interface Vacancy {
  id: string
  title: string
  status: string
  departmentId: string
  departmentName?: string | null
  hiringManagerEmployeeId: string
  workFormat: string
  salaryFrom?: number | null
  salaryTo?: number | null
  description: string
  requirements: string
  recruiterEmployeeIds: string[]
}
export interface VacancyInput {
  title: string
  departmentId: string
  hiringManagerEmployeeId: string
  workMode: string
  salaryMin: number | null
  salaryMax: number | null
  description: string
  requirements: string
}

export interface InvitationState {
  id: string
  status: 'Accepted' | 'Pending' | 'Revoked' | 'Expired' | 'Locked'
  expiresAt: string
  resendAvailableAt: string | null
}

export interface Candidate {
  removal?: 'Delete' | 'Archive' | 'ActiveApplications' | 'SharedAccount' | null
  canInvite: boolean
  id: string
  firstName: string
  lastName: string
  fullName: string
  email: string
  phone?: string | null
  hhProfileUrl?: string | null
  avatarFileId?: string | null
  status: string
}
export interface CandidateInput {
  firstName: string
  lastName: string
  email: string
  phone: string | null
  hhProfileUrl: string | null
}

export interface RejectionReason {
  id: string
  name: string
}

export interface ApplicationRow {
  id: string
  candidateId: string
  candidateName: string
  vacancyId: string
  vacancyTitle: string
  currentStageId: string
  currentStageName: string
  sequenceNumber: number
  outcome?: string | null
  recruiterId?: string | null
  mentorId?: string | null
  recruiterName?: string | null
  mentorName?: string | null
  createdAt?: string | null
  updatedAt?: string | null
}

export interface StageEvent {
  id: string
  fromStageName?: string | null
  toStageName: string
  comment?: string | null
  authorName?: string | null
  createdAt: string
  toStageId: string
  sequenceNumber: number
}

export interface ApplicationDetail extends ApplicationRow {
  version: number
  candidate?: Contact | null
  recruiter?: Contact | null
  mentor?: Contact | null
  history?: StageEvent[]
  rejectionReasonId?: string | null
  rejectionReasonName?: string | null
}

export interface Note {
  id: string
  authorName: string
  body: string
  createdAt: string
}

export interface Attachment {
  fileId: string
  fileName: string
  sizeBytes?: number | null
  contentType?: string
}

export interface ChatMessage {
  id: string
  senderId: string
  senderName: string
  senderRole?: string | null
  body?: string | null
  createdAt: string
  attachments?: Attachment[]
}

export interface DocumentInfo {
  id: string
  fileName: string
  name?: string
  sizeBytes?: number | null
  contentType?: string | null
  uploadedAt?: string | null
  uploadedByName?: string | null
  label?: string | null
}

export interface KanbanCard {
  applicationId: string
  candidateId: string
  candidateName: string
  version: number
  recruiterName?: string | null
  mentorName?: string | null
  updatedAt?: string | null
}
export interface KanbanColumn extends Stage {
  activeCount: number
  cards: KanbanCard[]
}
export interface KanbanBoard {
  stages: KanbanColumn[]
}

export interface CabinetApplication {
  id: string
  vacancyId: string
  vacancyTitle: string
  departmentName?: string | null
  currentStageId?: string | null
  currentStageName?: string | null
  outcome?: string | null
  rejectionReason?: string | null
  stages?: { id: string; name: string; order: number }[]
  recruiter?: Contact | null
  mentor?: Contact | null
  updatedAt?: string | null
}

export interface CandidateMentor {
  employeeId: string
  fullName: string
  firstName: string
  lastName: string
}

export interface RolePermissionCatalog {
  roles: { code: string; permissions: string[] }[]
  permissions: { code: string; description?: string | null; eligibleRoles: string[] }[]
}
