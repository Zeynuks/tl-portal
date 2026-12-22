import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { api } from '@/api/endpoints'
import type { Candidate } from '@/api/types'
import { useAction } from '@/lib/hooks'

export function useCandidateRemoval(candidate: Candidate, refresh: () => void) {
  const navigate = useNavigate()
  const [open, setOpen] = useState(false)
  const action = useAction()
  const archive = candidate.removal === 'Archive'

  async function submit() {
    if (action.busy || !open || (!archive && candidate.removal !== 'Delete')) return
    const result = await action.run(() => api.candidates.remove(candidate.id, archive))
    if (result.ok) navigate('/app/candidates', { replace: true })
  }

  function close() {
    if (action.busy) return
    setOpen(false)
    if (action.error) refresh()
    action.setError(null)
  }

  return { open, archive, busy: action.busy, error: action.error, show: () => setOpen(true), close, submit }
}
