import type { ApplicationRow, Candidate } from '@/api/types'
import { isOpenOutcome } from '@/lib/format'

export function matchesCandidate(candidate: Candidate, query: string) {
  return [candidate.fullName, candidate.email, candidate.phone].join(' ').toLowerCase().includes(query)
}

export function matchesApplication(application: ApplicationRow, status: string, search: string) {
  const matchesStatus = !status || (status === 'active'
    ? isOpenOutcome(application.outcome)
    : application.outcome?.toLowerCase() === status)
  return matchesStatus && application.candidateName.toLowerCase().includes(search.toLowerCase())
}
