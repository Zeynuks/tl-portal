import type { Candidate } from '@/api/types'
import { Button } from '@/components/ui'
import { ConfirmDialog } from '@/components/ConfirmDialog'
import { useCandidateRemoval } from '../viewmodel/useCandidateRemoval'

export function CandidateRemoval({ candidate, refresh }: { candidate: Candidate; refresh: () => void }) {
  const vm = useCandidateRemoval(candidate, refresh)
  if (candidate.removal === 'ActiveApplications') {
    return <span className="muted small">Перед архивированием завершите все активные отклики.</span>
  }
  if (candidate.removal === 'SharedAccount') {
    return <span className="muted small">Удаление недоступно. У аккаунта есть другой профиль или роль.</span>
  }
  if (!candidate.removal) return null

  const label = vm.archive ? 'Архивировать' : 'Удалить'
  const description = vm.archive
    ? 'Профиль исчезнет из каталога, доступ к порталу и приглашения будут отозваны. История и файлы сохранятся.'
    : 'Профиль, аккаунт и приглашения будут удалены без возможности восстановления.'
  return (
    <>
      <Button variant="danger" onClick={vm.show}>{label} кандидата</Button>
      {vm.open && (
        <ConfirmDialog
          title={`${label} кандидата?`}
          description={`${candidate.fullName} (${candidate.email}). ${description}`}
          confirmLabel={label}
          danger
          busy={vm.busy}
          error={vm.error}
          onClose={vm.close}
          onConfirm={vm.submit}
        />
      )}
    </>
  )
}
