import type { InvitationState } from '@/api/types'

export const invitationLabels = {
  Pending: 'Приглашение отправлено',
  Accepted: 'Приглашение принято',
  Revoked: 'Приглашение отозвано',
  Locked: 'Исчерпаны попытки ввода кода',
  Expired: 'Срок приглашения истёк',
}

export function invitationState(invitation: InvitationState, now: number) {
  const expired = invitation.status === 'Pending' && Date.parse(invitation.expiresAt) <= now
  const status = expired ? 'Expired' : invitation.status
  const remaining = invitation.resendAvailableAt ? Date.parse(invitation.resendAvailableAt) - now : 0
  return {
    status,
    label: invitationLabels[status],
    seconds: Math.max(0, Math.ceil(remaining / 1000)),
  }
}

export function accountLabel(status: string) {
  if (status === 'Invited') return 'Ожидает активации'
  if (status === 'Active') return 'Активен'
  if (status === 'Blocked') return 'Заблокирован'
  return 'Статус неизвестен'
}
