import { useEffect, useState } from 'react'
import { api } from '@/api/endpoints'
import type { Candidate } from '@/api/types'
import { useAction, useQuery } from '@/lib/hooks'
import { invitationState } from '../model/invitation'

export function useInvitation(candidate: Candidate, refresh: () => void) {
  const [issued, setIssued] = useState(false)
  const [confirming, setConfirming] = useState(false)
  const [now, setNow] = useState(Date.now)
  const first = candidate.canInvite && !issued
  const latest = useQuery(first ? null : `invitation:${candidate.id}`, () => api.candidates.latest(candidate.id))
  const action = useAction()
  const invitation = latest.data
  const state = invitation && invitationState(invitation, now)
  const busy = action.busy || latest.refreshing
  const waiting = !!state?.seconds

  useEffect(() => {
    if (!invitation) return
    const delay = waiting ? 1000 : Date.parse(invitation.expiresAt) - now
    if (!waiting && (invitation.status !== 'Pending' || delay <= 0)) return
    const timer = window.setTimeout(() => setNow(Date.now()), delay + 30)
    return () => window.clearTimeout(timer)
  }, [invitation, waiting, now])

  async function send() {
    if (busy || waiting || (!first && !invitation)) return
    const result = await action.run(() => invitation ? api.candidates.resend(invitation.id) : api.candidates.invite(candidate.id))
    if (result.ok) setIssued(true)
    setNow(Date.now())
    latest.reload()
    refresh()
  }

  async function revoke() {
    if (busy || !invitation) return
    const result = await action.run(() => api.candidates.revoke(invitation.id))
    if (result.ok) {
      setConfirming(false)
      latest.reload()
      refresh()
    }
  }

  function confirm(value: boolean) {
    if (busy) return
    action.setError(null)
    setConfirming(value)
  }

  return { latest, busy, error: action.error, first, state, confirming, confirm, send, revoke }
}
