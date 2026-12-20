import { useCallback, useEffect, useRef, useState } from 'react'
import { errorMessage } from '../api/client'
import { api } from '../api/endpoints'

interface Settled<T> {
  tick: number
  key: string
  data?: T
  error?: string
}

export function useQuery<T>(key: string | null, fetcher: (signal: AbortSignal) => Promise<T>) {
  const [settled, setSettled] = useState<Settled<T> | null>(null)
  const [tick, setTick] = useState(0)
  const fetcherRef = useRef(fetcher)

  useEffect(() => {
    fetcherRef.current = fetcher
  })

  useEffect(() => {
    if (key === null) return

    const controller = new AbortController()

    void Promise.resolve()
      .then(() => {
        controller.signal.throwIfAborted()
        return fetcherRef.current(controller.signal)
      })
      .then(
        (data) => {
          if (!controller.signal.aborted) setSettled({ tick, key, data })
        },
        (error: unknown) => {
          if (!controller.signal.aborted) setSettled({ tick, key, error: errorMessage(error) })
        },
      )

    return () => {
      controller.abort()
    }
  }, [key, tick])

  const reload = useCallback(() => setTick((t) => t + 1), [])
  const current = settled && settled.key === key && (settled.tick === tick || !settled.error) ? settled : null

  return {
    data: current?.data,
    error: current?.error ?? null,
    refreshing: current !== null && current.tick !== tick,
    loading: key !== null && current === null,
    reload,
  }
}

export type ActionResult<T> = { ok: true; value: T } | { ok: false }

export function useAction() {
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const running = useRef(false)

  const run = useCallback(async <T,>(fn: () => Promise<T>): Promise<ActionResult<T>> => {
    if (running.current) return { ok: false }
    running.current = true
    setBusy(true)
    setError(null)

    try {
      return { ok: true, value: await fn() }
    } catch (reason) {
      setError(errorMessage(reason))
      return { ok: false }
    } finally {
      running.current = false
      setBusy(false)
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