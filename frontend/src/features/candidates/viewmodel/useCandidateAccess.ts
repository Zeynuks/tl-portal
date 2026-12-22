import { useState } from 'react'
import { api } from '@/api/endpoints'
import type { Candidate } from '@/api/types'
import { useAction } from '@/lib/hooks'

export function useCandidateAccess(candidate: Candidate, refresh: () => void) {
  const [open, setOpen] = useState(false)
  const action = useAction()
  const blocked = candidate.status === 'Blocked'
  const allowed = !!candidate.removal && candidate.removal !== 'SharedAccount'
    && (blocked || candidate.status === 'Active')

  async function submit() {
    if (!allowed || !open || action.busy) return
    const change = blocked ? api.candidates.unblock : api.candidates.block
    const result = await action.run(() => change(candidate.id))
    if (result.ok) {
      setOpen(false)
      refresh()
    }
  }

  function close() {
    if (action.busy) return
    setOpen(false)
    if (action.error) refresh()
    action.setError(null)
  }

  return { allowed, blocked, open, busy: action.busy, error: action.error, show: () => setOpen(true), close, submit }
}
