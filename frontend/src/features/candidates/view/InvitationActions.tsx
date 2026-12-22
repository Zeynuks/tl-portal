import type { Candidate } from '@/api/types'
import { useAuth } from '@/auth/authContext'
import { ConfirmDialog } from '@/components/ConfirmDialog'
import { Button, ErrorBox, Loading, Notice } from '@/components/ui'
import { formatDateTime } from '@/lib/format'
import { useInvitation } from '../viewmodel/useInvitation'

interface Props {
  candidate: Candidate
  refresh: () => void
}

export function InvitationActions(props: Props) {
  const { user } = useAuth()
  if (props.candidate.status !== 'Invited' || !user?.permissions.includes('CandidateInvitationManage')) return null
  return <InvitationPanel key={props.candidate.id} {...props} />
}

function InvitationPanel({ candidate, refresh }: Props) {
  const vm = useInvitation(candidate, refresh)
  const { state, latest } = vm
  if (latest.loading) return <Loading />
  if (latest.error) return <ErrorBox message={latest.error} onRetry={latest.reload} />

  return (
    <div className="stack-sm">
      {state && (
        <div className="small">
          <strong>{state.label}</strong>
          {state.status === 'Pending' && <> · действует до {formatDateTime(latest.data?.expiresAt)}</>}
          {import.meta.env.DEV && <> · <a href="http://localhost:8025" target="_blank" rel="noreferrer">Mailpit</a></>}
        </div>
      )}
      <div className="row">
        {vm.first && <Button variant="soft" loading={vm.busy} onClick={vm.send}>Пригласить в портал</Button>}
        {state && state.status !== 'Accepted' && (
          <Button variant="soft" disabled={vm.busy || state.seconds > 0} onClick={vm.send}>
            Отправить повторно{state.seconds > 0 && ` через ${state.seconds} с`}
          </Button>
        )}
        {state?.status === 'Pending' && (
          <Button variant="ghost" disabled={vm.busy} onClick={() => vm.confirm(true)}>Отозвать приглашение</Button>
        )}
      </div>
      {!vm.confirming && vm.error && <Notice tone="error">{vm.error}</Notice>}
      {vm.confirming && (
        <ConfirmDialog
          title="Отозвать приглашение?"
          description={`Кандидат ${candidate.fullName} не сможет активировать аккаунт по ссылке из этого письма.`}
          confirmLabel="Отозвать"
          danger
          busy={vm.busy}
          error={vm.error}
          onClose={() => vm.confirm(false)}
          onConfirm={vm.revoke}
        />
      )}
    </div>
  )
}
