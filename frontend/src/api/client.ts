import { clearSession, readSession } from '../auth/session'
import type { components } from './schema'

type Schemas = components['schemas']
export type CurrentUser = Schemas['CurrentUserResponse']
type LoginRequest = Schemas['LoginRequest']
type LoginResponse = Schemas['LoginResponse']
type Problem = Partial<Schemas['ValidationProblemDetails']>

export class ApiError extends Error {
  readonly status: number
  readonly detail: string
  // Field name as in the request -> messages.
  readonly errors: Record<string, string[]>

  constructor(status: number, detail: string, errors: Record<string, string[]> = {}) {
    super(detail)
    this.name = 'ApiError'
    this.status = status
    this.detail = detail
    this.errors = errors
  }
}

export class ApiUnreachableError extends Error {
  constructor() {
    super('The API cannot be reached. Check that it is running and try again.')
    this.name = 'ApiUnreachableError'
  }
}

let sessionEndedHandler = () => {}

export function onSessionEnded(handler: () => void) {
  sessionEndedHandler = handler
}

function endSession(): ApiError {
  clearSession()
  sessionEndedHandler()
  return new ApiError(401, 'Your session has ended. Sign in again.')
}

interface RequestOptions {
  method?: 'GET' | 'POST' | 'PATCH'
  body?: unknown
  anonymous?: boolean
}

async function request<T>(path: string, options: RequestOptions = {}): Promise<T> {
  const { method = 'GET', body, anonymous = false } = options
  const headers = new Headers()

  if (!anonymous) {
    const session = readSession()
    if (session === null) {
      throw endSession()
    }
    headers.set('Authorization', `Bearer ${session.accessToken}`)
  }

  if (body !== undefined) {
    headers.set('Content-Type', 'application/json')
  }

  let response: Response
  try {
    response = await fetch(`${import.meta.env.VITE_API_URL}${path}`, {
      method,
      headers,
      body: body === undefined ? undefined : JSON.stringify(body),
    })
  } catch {
    throw new ApiUnreachableError()
  }

  if (response.status === 401 && !anonymous) {
    throw endSession()
  }

  if (!response.ok) {
    throw await toApiError(response)
  }

  return (await response.json()) as T
}

async function toApiError(response: Response): Promise<ApiError> {
  // A proxy or a crash may answer with something other than ProblemDetails.
  const problem = (await response.json().catch(() => null)) as Problem | null
  const detail = problem?.detail ?? problem?.title ?? `The request failed (${response.status}).`
  return new ApiError(response.status, detail, problem?.errors)
}

export function login(credentials: LoginRequest) {
  return request<LoginResponse>('/auth/login', { method: 'POST', body: credentials, anonymous: true })
}

export function getCurrentUser() {
  return request<CurrentUser>('/auth/me')
}
