import { useState } from 'react'
import type { DragEvent } from 'react'
import { errorMessage } from '../api/client'
import { asList } from '../api/endpoints'
import type { DocumentInfo, ListResponse } from '../api/types'
import { formatBytes, formatDateTime } from '../lib/format'
import { useQuery } from '../lib/hooks'
import { Button, Empty, ErrorBox, Loading, Notice } from './ui'

const maxDocumentBytes = 10 * 1024 * 1024
const allowedDocumentExtensions = new Set(['.pdf', '.png', '.jpg', '.jpeg'])

export function DocumentsPanel({
  cacheKey,
  load,
  upload,
  downloadDocument,
}: {
  cacheKey: string
  load: () => Promise<ListResponse<DocumentInfo>>
  upload?: (file: File) => Promise<unknown>
  downloadDocument: (document: DocumentInfo) => Promise<void>
}) {
  const query = useQuery(`documents:${cacheKey}`, load)
  const [busy, setBusy] = useState(false)
  const [over, setOver] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const items = asList(query.data)

  async function uploadAll(files: File[]) {
    if (!upload || files.length === 0) return
    const invalidType = files.find((file) => {
      const extension = file.name.slice(file.name.lastIndexOf('.')).toLowerCase()
      return !allowedDocumentExtensions.has(extension)
    })
    if (invalidType) {
      setError(`Файл «${invalidType.name}»: поддерживаются только PDF, PNG и JPEG.`)
      return
    }
    const tooLarge = files.find((file) => file.size < 1 || file.size > maxDocumentBytes)
    if (tooLarge) {
      setError(`Файл «${tooLarge.name}» должен быть больше нуля и не превышать 10 МиБ.`)
      return
    }
    setBusy(true)
    setError(null)
    try {
      for (const file of files) await upload(file)
      query.reload()
    } catch (e) {
      setError(errorMessage(e))
    } finally {
      setBusy(false)
    }
  }

  function onDrop(e: DragEvent) {
    e.preventDefault()
    setOver(false)
    void uploadAll(Array.from(e.dataTransfer.files))
  }

  function handleDownload(doc: DocumentInfo) {
    setError(null)
    downloadDocument(doc).catch((e: unknown) => setError(errorMessage(e)))
  }

  return (
    <div className="stack">
      {upload && (
        <label
          className={over ? 'dropzone over' : 'dropzone'}
          onDragOver={(e) => {
            e.preventDefault()
            setOver(true)
          }}
          onDragLeave={() => setOver(false)}
          onDrop={onDrop}
        >
          <input
            type="file"
            accept=".pdf,.png,.jpg,.jpeg,application/pdf,image/png,image/jpeg"
            multiple
            hidden
            onChange={(e) => {
              void uploadAll(Array.from(e.target.files ?? []))
              e.target.value = ''
            }}
          />
          {busy ? <Loading text="Загружаем…" /> : <span>Перетащите файлы сюда или <b>выберите на устройстве</b></span>}
        </label>
      )}
      {error && <Notice tone="error">{error}</Notice>}
      {query.loading && <Loading />}
      {query.error && <ErrorBox message={query.error} onRetry={query.reload} />}
      {!query.loading && !query.error && items.length === 0 && <Empty title="Документов пока нет" />}
      {items.length > 0 && (
        <ul className="doc-list">
          {items.map((doc) => (
            <li key={doc.id} className="doc-item">
              <div>
                <div className="strong">{doc.fileName}</div>
                <div className="muted small">
                  {[formatBytes(doc.sizeBytes), doc.uploadedByName, formatDateTime(doc.uploadedAt)].filter(Boolean).join(' · ')}
                </div>
              </div>
              <Button variant="secondary" size="sm" onClick={() => handleDownload(doc)}>
                Скачать
              </Button>
            </li>
          ))}
        </ul>
      )}
    </div>
  )
}