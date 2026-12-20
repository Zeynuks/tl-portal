import type { ReactNode } from 'react'
import { Button, ErrorBox, Modal } from './ui'

interface ConfirmDialogProps {
  title: string
  description: ReactNode
  confirmLabel?: string
  cancelLabel?: string
  danger?: boolean
  busy?: boolean
  error?: string | null
  onClose: () => void
  onConfirm: () => void
}

export function ConfirmDialog({
  title,
  description,
  confirmLabel = 'Подтвердить',
  cancelLabel = 'Отмена',
  danger = false,
  busy = false,
  error,
  onClose,
  onConfirm,
}: ConfirmDialogProps) {
  const handleClose = () => {
    if (!busy) onClose()
  }

  return (
    <Modal
      confirmation
      busy={busy}
      description={typeof description === 'string' ? description : title}
      title={title}
      onClose={handleClose}
      footer={
        <>
          <Button variant="ghost" disabled={busy} onClick={handleClose}>
            {cancelLabel}
          </Button>
          <Button variant={danger ? 'danger' : 'primary'} loading={busy} onClick={onConfirm}>
            {confirmLabel}
          </Button>
        </>
      }
    >
      <div className="stack-sm">
        <p>{description}</p>
        {error && <ErrorBox message={error} />}
      </div>
    </Modal>
  )
}
