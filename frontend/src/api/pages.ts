export type PageRequest = { offset: number; limit: number }
type ReadPage<T> = (page: PageRequest) => Promise<T[]>

export async function collectPages<T>(read: ReadPage<T>, signal?: AbortSignal) {
  const result: T[] = []
  const limit = 100
  for (;;) {
    signal?.throwIfAborted()
    const rows = await read({ offset: result.length, limit })
    result.push(...rows)
    if (rows.length < limit) return result
  }
}

export async function readPage<T>(read: ReadPage<T>, offset: number, size: number) {
  const rows = await read({ offset, limit: size + 1 })
  return { rows: rows.slice(0, size), hasNext: rows.length > size }
}
