import type { Candidate } from '@/api/types'
import { ConfirmDialog } from '@/components/ConfirmDialog'
import { Button } from '@/components/ui'
import { useCandidateAccess } from '../viewmodel/useCandidateAccess'

export function CandidateAccess({ candidate, refresh }: { candidate: Candidate; refresh: () => void }) {
  const vm = useCandidateAccess(candidate, refresh)
  if (!vm.allowed) return null

  const label = vm.blocked ? 'Разблокировать' : 'Заблокировать'
  const description = vm.blocked
    ? 'Кандидат сможет снова войти в портал. Его можно будет добавлять на вакансии.'
    : 'Все сеансы будут завершены. Кандидат потеряет доступ к порталу. История откликов сохранится.'

  return (
    <>
      <Button variant="soft" onClick={vm.show}>{label}</Button>
      {vm.open && (
        <ConfirmDialog
          title={`${label} аккаунт кандидата?`}
          description={`${candidate.fullName} (${candidate.email}). ${description}`}
          confirmLabel={label}
          danger={!vm.blocked}
          busy={vm.busy}
          error={vm.error}
          onClose={vm.close}
          onConfirm={vm.submit}
        />
      )}
    </>
  )
}
