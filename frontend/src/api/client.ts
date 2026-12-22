export type Query = Record<string, string | number | boolean | null | undefined>

interface RequestOptions {
  method?: string
  body?: unknown
  form?: FormData
  query?: Query
  signal?: AbortSignal
  accept?: string
  errors?: Partial<Record<number, string>>
}

let accessToken: string | null = null
let authLostHandler: (() => void) | null = null
let pendingRefresh: Promise<string | null> | null = null

export const tokenStore = {
  get: () => accessToken,
  set: (value: string | null) => {
    accessToken = value
  },
}

export function setAuthLostHandler(fn: (() => void) | null) {
  authLostHandler = fn
}

export class ApiError extends Error {
  status: number
  code?: string
  fieldErrors?: Record<string, string[]>

  constructor(message: string, status: number, code?: string, fieldErrors?: Record<string, string[]>) {
    super(message)
    this.name = 'ApiError'
    this.status = status
    this.code = code
    this.fieldErrors = fieldErrors
  }
}

const statusMessages: Record<number, string> = {
  400: 'Проверьте введённые данные',
  401: 'Нужно войти в систему',
  403: 'Недостаточно прав для этого действия',
  404: 'Запись не найдена. Обновите список или проверьте ссылку.',
  409: 'Действие недоступно в текущем состоянии. Обновите страницу и проверьте данные.',
  410: 'Ссылка больше не действует. Запросите новую.',
  413: 'Файл слишком большой',
  415: 'Этот тип файла не поддерживается',
  422: 'Проверьте введённые данные',
  429: 'Слишком много запросов. Попробуйте чуть позже',
}

export function errorMessage(e: unknown): string {
  if (e instanceof ApiError) return e.message
  if (e instanceof TypeError) return 'Нет связи с сервером'
  if (e instanceof Error && /[а-яё]/i.test(e.message)) return e.message
  return 'Не удалось выполнить действие. Повторите попытку позже.'
}

const fieldNames: Record<string, string> = {
  email: 'электронная почта', candidateemail: 'почта кандидата', password: 'пароль',
  firstname: 'имя', lastname: 'фамилия', phone: 'телефон', hhprofileurl: 'ссылка на профиль',
  vacancyid: 'вакансия', sourceid: 'источник отклика', recruiteremployeeid: 'рекрутер',
  mentoremployeeid: 'ментор', code: 'код подтверждения', title: 'название', name: 'название',
  salarymin: 'минимальная зарплата', salarymax: 'максимальная зарплата',
}

async function toApiError(res: Response, errors: RequestOptions['errors']): Promise<ApiError> {
  const data: unknown = await res.json().catch(() => null)
  const body = (data && typeof data === 'object' ? data : {}) as Record<string, unknown>
  const rawErrors = body.errors && typeof body.errors === 'object' && !Array.isArray(body.errors)
    ? (body.errors as Record<string, unknown>)
    : undefined
  const fieldErrors: Record<string, string[]> | undefined = rawErrors
    ? Object.fromEntries(
        Object.entries(rawErrors).map(([field, value]) => [
          field,
          Array.isArray(value)
            ? value.filter((item): item is string => typeof item === 'string')
            : typeof value === 'string'
              ? [value]
              : [],
        ]),
      )
    : undefined
  const fields = Object.keys(fieldErrors ?? {})
    .map(key => fieldNames[key.replace(/^.*\./, '').toLowerCase()])
    .filter(Boolean)
  const message = errors?.[res.status]
    ?? (fields.length ? `Проверьте поля формы — ${fields.join(', ')}.` : statusMessages[res.status])
    ?? (res.status >= 500 ? 'Сервис временно недоступен. Попробуйте позже.' : 'Не удалось выполнить действие. Проверьте данные.')
  const code = typeof body.code === 'string' ? body.code : typeof body.errorCode === 'string' ? body.errorCode : undefined
  return new ApiError(message, res.status, code, fieldErrors)
}

function buildUrl(path: string, query?: Query): string {
  if (!query) return path
  const params = new URLSearchParams()
  for (const [key, value] of Object.entries(query)) {
    if (value === undefined || value === null || value === '') continue
    params.set(key, String(value))
  }
  const qs = params.toString()
  return qs ? `${path}?${qs}` : path
}

function send(path: string, opts: RequestOptions, token: string | null): Promise<Response> {
  const headers: Record<string, string> = { Accept: opts.accept ?? 'application/json' }
  if (token) headers.Authorization = `Bearer ${token}`
  let body: BodyInit | undefined
  if (opts.form) {
    body = opts.form
  } else if (opts.body !== undefined) {
    headers['Content-Type'] = 'application/json'
    body = JSON.stringify(opts.body)
  }
  return fetch(buildUrl(path, opts.query), {
    method: opts.method ?? (body ? 'POST' : 'GET'),
    headers,
    body,
    credentials: 'include',
    signal: opts.signal,
  })
}

export function refreshSession(): Promise<string | null> {
  if (!pendingRefresh) {
    pendingRefresh = (async () => {
      try {
        const res = await fetch('/api/auth/refresh', {
          method: 'POST',
          credentials: 'include',
          headers: { Accept: 'application/json' },
        })
        if (!res.ok) {
          accessToken = null
          return null
        }
        const data = (await res.json()) as { accessToken?: string }
        accessToken = data.accessToken ?? null
        return accessToken
      } catch {
        accessToken = null
        return null
      }
    })().finally(() => {
      pendingRefresh = null
    })
  }
  return pendingRefresh
}

async function execute(path: string, opts: RequestOptions): Promise<Response> {
  let res = await send(path, opts, accessToken)
  if (res.status === 401 && !path.startsWith('/api/auth/')) {
    const fresh = await refreshSession()
    if (fresh) {
      res = await send(path, opts, fresh)
    } else if (authLostHandler) {
      authLostHandler()
    }
  }
  if (!res.ok) throw await toApiError(res, opts.errors)
  return res
}

export async function request<T = void>(path: string, opts: RequestOptions = {}): Promise<T> {
  const res = await execute(path, opts)
  if (res.status === 204) return undefined as T
  const text = await res.text()
  if (!text) return undefined as T
  try {
    return JSON.parse(text) as T
  } catch {
    return undefined as T
  }
}

function parseFileName(header: string | null): string | null {
  if (!header) return null
  const utf = /filename\*=UTF-8''([^;]+)/i.exec(header)
  if (utf) {
    try {
      return decodeURIComponent(utf[1])
    } catch {
      return utf[1]
    }
  }
  const plain = /filename="?([^";]+)"?/i.exec(header)
  return plain ? plain[1] : null
}

export async function requestBlob(path: string): Promise<{ blob: Blob; fileName: string | null }> {
  const res = await execute(path, { accept: '*/*' })
  return { blob: await res.blob(), fileName: parseFileName(res.headers.get('Content-Disposition')) }
}
