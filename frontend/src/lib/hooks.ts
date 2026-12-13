import { useCallback, useEffect, useRef, useState } from 'react'
import { errorMessage } from '../api/client'
import { api } from '../api/endpoints'

interface Settled<T> {
  key: string
  data?: T
  error?: string
}

export function useQuery<T>(key: string | null, fetcher: () => Promise<T>) {
  const [settled, setSettled] = useState<Settled<T> | null>(null)
  const [tick, setTick] = useState(0)
  const fetcherRef = useRef(fetcher)

  useEffect(() => {
    fetcherRef.current = fetcher
  })

  useEffect(() => {
    if (key === null) return

    let cancelled = false

    // Promise.resolve also captures a synchronous exception thrown by a fetcher.
    void Promise.resolve()
      .then(() => fetcherRef.current())
      .then(
        (data) => {
          if (!cancelled) setSettled({ key, data })
        },
        (error: unknown) => {
          if (!cancelled) setSettled({ key, error: errorMessage(error) })
        },
      )

    return () => {
      cancelled = true
    }
  }, [key, tick])

  const reload = useCallback(() => setTick((t) => t + 1), [])
  const current = settled && settled.key === key ? settled : null

  return {
    data: current?.data,
    error: current?.error ?? null,
    loading: key !== null && current === null,
    reload,
  }
}

export type ActionResult<T> = { ok: true; value: T } | { ok: false }

export function useAction() {
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const activeRunsRef = useRef(0)
  const latestRunRef = useRef(0)

  const run = useCallback(async <T,>(fn: () => Promise<T>): Promise<ActionResult<T>> => {
    const runId = ++latestRunRef.current
    activeRunsRef.current += 1
    setBusy(true)
    setError(null)

    try {
      return { ok: true, value: await fn() }
    } catch (reason) {
      // An older request must not overwrite the error from a newer action.
      if (runId === latestRunRef.current) setError(errorMessage(reason))
      return { ok: false }
    } finally {
      activeRunsRef.current = Math.max(0, activeRunsRef.current - 1)
      setBusy(activeRunsRef.current > 0)
    }
  }, [])

  return { busy, error, run, setError }
}

export function useDebounced<T>(value: T, delay = 350): T {
  const [debounced, setDebounced] = useState(value)
  useEffect(() => {
    const timer = setTimeout(() => setDebounced(value), delay)
    return () => clearTimeout(timer)
  }, [value, delay])
  return debounced
}

export function useBlobUrl(fileId?: string | null): string | null {
  const [state, setState] = useState<{ id: string; url: string } | null>(null)

  useEffect(() => {
    if (!fileId) return
    let cancelled = false
    let created: string | null = null
    api.me
      .avatarBlob()
      .then((blob) => {
        if (cancelled) return
        created = URL.createObjectURL(blob)
        setState({ id: fileId, url: created })
      })
      .catch(() => undefined)
    return () => {
      cancelled = true
      if (created) URL.revokeObjectURL(created)
    }
  }, [fileId])

  return fileId && state?.id === fileId ? state.url : null
}