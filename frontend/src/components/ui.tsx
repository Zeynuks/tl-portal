import { useEffect, useId, useRef } from 'react'
import type { ButtonHTMLAttributes, ReactNode } from 'react'
import { Link } from 'react-router-dom'
import type { LinkProps } from 'react-router-dom'
import type { Contact } from '../api/types'
import { initials } from '../lib/format'
import type { Tone } from '../lib/format'
import { useBlobUrl } from '../lib/hooks'

export function Logo({ to = '/' }: { to?: string }) {
  return (
    <Link to={to} className="logo" aria-label="TL Portal">
      <span className="logo-mark">
        <svg viewBox="0 0 24 24" width="22" height="22" aria-hidden="true">
          <rect x="3.5" y="5" width="10" height="3.2" rx="1.2" fill="#fff" />
          <rect x="6.9" y="5" width="3.2" height="14" rx="1.2" fill="#fff" />
          <rect x="15.4" y="5" width="3.2" height="14" rx="1.2" fill="#fff" />
          <rect x="15.4" y="15.8" width="6" height="3.2" rx="1.2" fill="#fff" />
        </svg>
      </span>
      <span className="logo-text">TL Portal</span>
    </Link>
  )
}

type Variant = 'primary' | 'secondary' | 'soft' | 'ghost' | 'danger'
type Size = 'md' | 'sm'

interface ButtonProps extends ButtonHTMLAttributes<HTMLButtonElement> {
  variant?: Variant
  size?: Size
  loading?: boolean
}

export function Button({
  variant = 'primary',
  size = 'md',
  loading,
  disabled,
  className = '',
  type = 'button',
  children,
  ...rest
}: ButtonProps) {
  return (
    <button
      type={type}
      className={`btn btn-${variant} btn-${size} ${className}`}
      disabled={disabled || loading}
      aria-busy={loading || undefined}
      {...rest}
    >
      {loading && <span className="spinner spinner-sm" aria-hidden="true" />}
      {children}
    </button>
  )
}

export function LinkButton({
  variant = 'primary',
  size = 'md',
  className = '',
  ...rest
}: LinkProps & { variant?: Variant; size?: Size }) {
  return <Link className={`btn btn-${variant} btn-${size} ${className}`} {...rest} />
}

export function Field({
  label,
  hint,
  error,
  className = '',
  children,
}: {
  label: string
  hint?: string
  error?: string | null
  className?: string
  children: ReactNode
}) {
  return (
    <label className={`field ${className}`}>
      <span className="field-label">{label}</span>
      {children}
      {error ? <span className="field-error">{error}</span> : hint ? <span className="field-hint">{hint}</span> : null}
    </label>
  )
}

export function Card({
  title,
  actions,
  className = '',
  children,
}: {
  title?: string
  actions?: ReactNode
  className?: string
  children: ReactNode
}) {
  return (
    <section className={`card ${className}`}>
      {(title || actions) && (
        <div className="card-head">
          {title && <h2 className="card-title">{title}</h2>}
          {actions && <div className="row">{actions}</div>}
        </div>
      )}
      {children}
    </section>
  )
}

export function PageHeader({
  title,
  subtitle,
  actions,
  back,
}: {
  title: string
  subtitle?: ReactNode
  actions?: ReactNode
  back?: { to: string; label: string }
}) {
  return (
    <div className="page-header">
      <div>
        {back && (
          <Link to={back.to} className="back-link">
            ← {back.label}
          </Link>
        )}
        <h1 className="page-title">{title}</h1>
        {subtitle && <div className="page-sub">{subtitle}</div>}
      </div>
      {actions && <div className="row">{actions}</div>}
    </div>
  )
}

export function Badge({ tone = 'neutral', children }: { tone?: Tone; children: ReactNode }) {
  return <span className={`badge badge-${tone}`}>{children}</span>
}

export function Loading({ full, text = 'Загрузка…' }: { full?: boolean; text?: string }) {
  return (
    <div className={full ? 'loading loading-full' : 'loading'} role="status" aria-live="polite" aria-busy="true">
      <span className="spinner" aria-hidden="true" />
      <span>{text}</span>
    </div>
  )
}

export function ErrorBox({ message, onRetry }: { message: string; onRetry?: () => void }) {
  return (
    <div className="notice notice-error" role="alert">
      <span>{message}</span>
      {onRetry && (
        <Button variant="secondary" size="sm" onClick={onRetry}>
          Повторить
        </Button>
      )}
    </div>
  )
}

export function Notice({ tone = 'info', children }: { tone?: 'info' | 'success' | 'warn' | 'error'; children: ReactNode }) {
  const role = tone === 'error' || tone === 'warn' ? 'alert' : 'status'
  return (
    <div className={`notice notice-${tone}`} role={role} aria-live={role === 'alert' ? 'assertive' : 'polite'}>
      {children}
    </div>
  )
}

export function Empty({ title, text, action }: { title: string; text?: string; action?: ReactNode }) {
  return (
    <div className="empty">
      <div className="empty-title">{title}</div>
      {text && <p className="muted">{text}</p>}
      {action}
    </div>
  )
}

const FOCUSABLE_SELECTOR = [
  'a[href]',
  'button:not([disabled])',
  'input:not([disabled]):not([type="hidden"])',
  'select:not([disabled])',
  'textarea:not([disabled])',
  '[tabindex]:not([tabindex="-1"])',
].join(',')

export function Modal({
  title,
  onClose,
  footer,
  wide,
  children,
}: {
  title: string
  onClose: () => void
  footer?: ReactNode
  wide?: boolean
  children: ReactNode
}) {
  const titleId = useId()
  const panelRef = useRef<HTMLDivElement>(null)
  const onCloseRef = useRef(onClose)

  useEffect(() => {
    onCloseRef.current = onClose
  }, [onClose])

  useEffect(() => {
    const previouslyFocused = document.activeElement instanceof HTMLElement ? document.activeElement : null
    const previousOverflow = document.body.style.overflow
    const panel = panelRef.current

    document.body.style.overflow = 'hidden'

    const firstFocusable = panel?.querySelector<HTMLElement>(FOCUSABLE_SELECTOR)
    ;(firstFocusable ?? panel)?.focus()

    function onKeyDown(event: KeyboardEvent) {
      if (event.key === 'Escape') {
        event.preventDefault()
        onCloseRef.current()
        return
      }

      if (event.key !== 'Tab' || !panel) return

      const focusable = Array.from(panel.querySelectorAll<HTMLElement>(FOCUSABLE_SELECTOR))
      if (focusable.length === 0) {
        event.preventDefault()
        panel.focus()
        return
      }

      const first = focusable[0]
      const last = focusable[focusable.length - 1]
      const active = document.activeElement

      if (event.shiftKey && (active === first || !panel.contains(active))) {
        event.preventDefault()
        last?.focus()
      } else if (!event.shiftKey && (active === last || !panel.contains(active))) {
        event.preventDefault()
        first?.focus()
      }
    }

    window.addEventListener('keydown', onKeyDown)
    return () => {
      window.removeEventListener('keydown', onKeyDown)
      document.body.style.overflow = previousOverflow
      previouslyFocused?.focus()
    }
  }, [])

  return (
    <div
      className="modal-backdrop"
      onClick={(event) => {
        if (event.target === event.currentTarget) onClose()
      }}
    >
      <div
        ref={panelRef}
        className={wide ? 'modal modal-wide' : 'modal'}
        role="dialog"
        aria-modal="true"
        aria-labelledby={titleId}
        tabIndex={-1}
      >
        <div className="modal-head">
          <h2 id={titleId}>{title}</h2>
          <button type="button" className="icon-btn" onClick={onClose} aria-label="Закрыть">
            ×
          </button>
        </div>
        <div className="modal-body">{children}</div>
        {footer && <div className="modal-foot">{footer}</div>}
      </div>
    </div>
  )
}

export function Avatar({ name, fileId, isOwnProfile = false, size = 40 }: { name?: string | null; fileId?: string | null; isOwnProfile?: boolean; size?: number }) {
  // The backend exposes only the current candidate's avatar endpoint, not a generic avatar-by-id route.
  const url = useBlobUrl(isOwnProfile ? fileId : null)
  return (
    <span className="avatar" style={{ width: size, height: size, fontSize: size * 0.38 }}>
      {url ? <img src={url} alt="" /> : initials(name)}
    </span>
  )
}

export function SegTabs<T extends string>({
  items,
  value,
  onChange,
}: {
  items: { value: T; label: string; count?: number }[]
  value: T
  onChange: (value: T) => void
}) {
  return (
    <div className="seg" role="tablist">
      {items.map((item) => (
        <button
          key={item.value}
          type="button"
          role="tab"
          aria-selected={item.value === value}
          className={item.value === value ? 'seg-item active' : 'seg-item'}
          onClick={() => onChange(item.value)}
        >
          {item.label}
          {item.count !== undefined && <span className="seg-count">{item.count}</span>}
        </button>
      ))}
    </div>
  )
}

export function MoreButton({ shown, limit, onMore }: { shown: number; limit: number; onMore: () => void }) {
  if (shown < limit) return null
  return (
    <div className="center">
      <Button variant="secondary" onClick={onMore}>
        Показать ещё
      </Button>
    </div>
  )
}

export function ContactCard({ title, person }: { title: string; person?: Contact | null }) {
  return (
    <Card title={title} className="contact-card">
      {person ? (
        <div className="stack-sm">
          <div className="row">
            <Avatar name={person.fullName} size={48} />
            <div>
              <div className="strong">{person.fullName}</div>
              {person.position && <div className="muted small">{person.position}</div>}
            </div>
          </div>
          <div className="contact-lines">
            {person.email && <a href={`mailto:${person.email}`}>{person.email}</a>}
            {person.phone && <a href={`tel:${person.phone}`}>{person.phone}</a>}
            {person.telegram && (
              <a href={`https://t.me/${person.telegram.replace(/^@/, '')}`} target="_blank" rel="noreferrer">
                {person.telegram.startsWith('@') ? person.telegram : `@${person.telegram}`}
              </a>
            )}
          </div>
        </div>
      ) : (
        <p className="muted">Пока не назначен</p>
      )}
    </Card>
  )
}

export function StageTimeline({
  stages,
  currentId,
  finished,
  halted,
}: {
  stages: { id: string; name: string; order: number }[]
  currentId?: string | null
  finished?: boolean
  halted?: boolean
}) {
  const sorted = [...stages].sort((a, b) => a.order - b.order)
  const index = sorted.findIndex((s) => s.id === currentId)
  return (
    <ol className="timeline">
      {sorted.map((stage, i) => {
        const state = finished || i < index ? 'done' : i === index ? (halted ? 'halted' : 'current') : 'todo'
        return (
          <li key={stage.id} className={`step step-${state}`}>
            <span className="dot">{state === 'done' ? '✓' : state === 'halted' ? '×' : i + 1}</span>
            <span className="step-name">{stage.name}</span>
          </li>
        )
      })}
    </ol>
  )
}