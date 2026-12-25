import { useEffect, useRef, useState } from 'react'
import type { FormEvent } from 'react'
import { errorMessage } from '../api/client'
import { api, asList } from '../api/endpoints'
import { formatBytes, formatDateTime, roleLabels } from '../lib/format'
import { saveBlob } from '../lib/download'
import { useAction, useQuery } from '../lib/hooks'
import { createChatConnection } from '../realtime/chatHub'
import type { MessageAddedPayload } from '../realtime/chatHub'
import type { ChatMessage, Role } from '../api/types'
import { Button, ErrorBox, Loading } from './ui'

const PAGE = 50
const maxFiles = 5
const maxFileBytes = 10 * 1024 * 1024
const maxTotalBytes = 20 * 1024 * 1024
const allowedExtensions = new Set(['.pdf', '.jpg', '.jpeg', '.png'])

export function Chat({ basePath, applicationId, selfId }: { basePath: string; applicationId: string; selfId: string }) {
  const [olderMessages, setOlderMessages] = useState<ChatMessage[]>([])
  const [hasOlderMessagesOverride, setHasOlderMessagesOverride] = useState<boolean | null>(null)
  const [loadingOlder, setLoadingOlder] = useState(false)
  const [olderError, setOlderError] = useState<string | null>(null)
  const [fileError, setFileError] = useState<string | null>(null)
  const [text, setText] = useState('')
  const [files, setFiles] = useState<File[]>([])
  const [downloadError, setDownloadError] = useState<string | null>(null)
  const send = useAction()
  const listRef = useRef<HTMLDivElement>(null)
  const lastReadRef = useRef<string | null>(null)

  const query = useQuery(`chat:${basePath}`, () => api.chat.messages(basePath, PAGE))
  const summary = useQuery(`chat-summary:${basePath}`, () => api.chat.summary(basePath))
  const reload = query.reload

  const hasOlderMessages = hasOlderMessagesOverride ?? (asList(query.data).length >= PAGE)
  const messages = [...new Map([...olderMessages, ...asList(query.data)].map((message) => [message.id, message])).values()]
    .sort((a, b) => a.createdAt.localeCompare(b.createdAt))
  const participantNames = new Map(asList(summary.data?.participants).map((participant) => [participant.accountId, participant.fullName]))
  const canSend = participantNames.has(selfId)
  const last = messages.length ? messages[messages.length - 1] : null
  const lastId = last?.id ?? null

  useEffect(() => {
    const connection = createChatConnection()
    const onAdded = (payload: MessageAddedPayload) => {
      if (payload.applicationId === applicationId) reload()
    }
    connection.on('MessageAdded', onAdded)
    connection.onreconnected(() => reload())
    connection.start().catch(() => undefined)
    const poll = setInterval(reload, 30000)
    return () => {
      clearInterval(poll)
      connection.off('MessageAdded', onAdded)
      void connection.stop()
    }
  }, [applicationId, reload])

  useEffect(() => {
    const el = listRef.current
    if (el) el.scrollTop = el.scrollHeight
  }, [lastId])

  useEffect(() => {
    if (!canSend || !lastId || lastReadRef.current === lastId) return
    lastReadRef.current = lastId
    api.chat.markRead(basePath, lastId).catch(() => undefined)
  }, [basePath, canSend, lastId])

  async function loadEarlier() {
    const cursor = messages[0]?.id
    if (!cursor || loadingOlder || !hasOlderMessages) return
    setLoadingOlder(true)
    setOlderError(null)
    try {
      const earlier = await api.chat.messages(basePath, PAGE, cursor)
      setOlderMessages((current) => [...earlier, ...current])
      setHasOlderMessagesOverride(earlier.length === PAGE)
    } catch (reason) {
      setOlderError(errorMessage(reason))
    } finally {
      setLoadingOlder(false)
    }
  }

  function addFiles(picked: File[]) {
    setFileError(null)
    const next = [...files, ...picked]
    if (next.length > maxFiles) {
      setFileError(`Можно прикрепить не более ${maxFiles} файлов к одному сообщению.`)
      return
    }
    if (picked.some((file) => !allowedExtensions.has(file.name.slice(file.name.lastIndexOf('.')).toLowerCase()))) {
      setFileError('Поддерживаются только PDF, PNG и JPEG.')
      return
    }
    if (next.some((file) => file.size < 1 || file.size > maxFileBytes)) {
      setFileError('Размер одного файла должен быть больше нуля и не превышать 10 МиБ.')
      return
    }
    if (next.reduce((sum, file) => sum + file.size, 0) > maxTotalBytes) {
      setFileError('Общий размер вложений не должен превышать 20 МиБ.')
      return
    }
    setFiles(next)
  }

  async function submit(e: FormEvent) {
    e.preventDefault()
    const body = text.trim()
    if (!body && files.length === 0) return
    const result = await send.run(() => api.chat.send(basePath, body, files))
    if (result.ok) {
      setText('')
      setFiles([])
      setFileError(null)
      reload()
    }
  }

  function download(fileId: string, fileName: string) {
    setDownloadError(null)
    const message = messages.find((item) => item.attachments?.some((attachment) => attachment.fileId === fileId))
    if (!message) return
    api.chat.attachmentBlob(basePath, message.id, fileId)
      .then((blob) => saveBlob(blob, fileName))
      .catch((e: unknown) => setDownloadError(errorMessage(e)))
  }

  if (query.loading) return <Loading text="Загружаем переписку…" />

  return (
    <div className="chat">
      {query.error && <ErrorBox message={query.error} onRetry={reload} />}
      <div className="chat-list" ref={listRef}>
        {hasOlderMessages && messages.length > 0 && (
          <div className="center">
            <Button variant="ghost" size="sm" onClick={loadEarlier} loading={loadingOlder}>
              Показать ранние сообщения
            </Button>
          </div>
        )}
        {olderError && <ErrorBox message={olderError} />}
        {!query.error && messages.length === 0 && <p className="muted center-text">Сообщений пока нет.{canSend && ' Напишите первым.'}</p>}
        {messages.map((m) => {
          const mine = m.senderId === selfId
          return (
            <div key={m.id} className={mine ? 'msg mine' : 'msg'}>
              <div className="bubble">
                {!mine && (
                  <div className="msg-author">
                    {participantNames.get(m.senderId) ?? m.senderName}
                    {m.senderRole && (
                      <span className="msg-role">{roleLabels[m.senderRole as Role] ?? m.senderRole}</span>
                    )}
                  </div>
                )}
                {m.body && <div className="msg-text">{m.body}</div>}
                {(m.attachments ?? []).map((a) => (
                  <button key={a.fileId} type="button" className="attach" onClick={() => download(a.fileId, a.fileName)}>
                    <span>📎 {a.fileName}</span>
                    {a.sizeBytes ? <span className="muted small">{formatBytes(a.sizeBytes)}</span> : null}
                  </button>
                ))}
                <div className="msg-meta">
                  {formatDateTime(m.createdAt)}
                </div>
              </div>
            </div>
          )
        })}
      </div>

      {downloadError && <ErrorBox message={downloadError} />}
      {fileError && <ErrorBox message={fileError} />}
      {send.error && <ErrorBox message={send.error} />}

      {summary.error && <ErrorBox message={summary.error} onRetry={summary.reload} />}
      {summary.data && !canSend && <p className="muted small">Только просмотр</p>}
      {canSend && <form className="chat-form" onSubmit={submit}>
        {files.length > 0 && (
          <div className="chat-files">
            {files.map((f, i) => (
              <span key={`${f.name}-${i}`} className="chip">
                {f.name}
                <button disabled={send.busy} type="button" onClick={() => { setFiles(files.filter((_, idx) => idx !== i)); setFileError(null) }} aria-label="Убрать файл">
                  ×
                </button>
              </span>
            ))}
          </div>
        )}
        <div className="chat-input-row">
          <label className="icon-btn attach-btn" title="Прикрепить файл">
            📎
            <input
              disabled={send.busy}
              type="file"
              accept=".pdf,.png,.jpg,.jpeg,application/pdf,image/png,image/jpeg"
              multiple
              hidden
              onChange={(e) => {
                addFiles(Array.from(e.target.files ?? []))
                e.target.value = ''
              }}
            />
          </label>
          <textarea
            disabled={send.busy}
            aria-label="Сообщение"
            className="textarea chat-textarea"
            rows={1}
            placeholder="Напишите сообщение…"
            value={text}
            onChange={(e) => setText(e.target.value)}
            onKeyDown={(e) => {
              if (e.key === 'Enter' && !e.shiftKey && !e.nativeEvent.isComposing) {
                e.preventDefault()
                e.currentTarget.form?.requestSubmit()
              }
            }}
          />
          <Button type="submit" loading={send.busy} disabled={send.busy || (!text.trim() && files.length === 0)}>
            Отправить
          </Button>
        </div>
      </form>}
    </div>
  )
}