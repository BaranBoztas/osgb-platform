import { clearSession, readSession } from '../auth/session'
import type { components, paths } from './schema'

type Schemas = components['schemas']
export type CurrentUser = Schemas['CurrentUserResponse']
export type ContractDetail = Schemas['ContractDetailResponse']
export type HazardClass = Schemas['HazardClass']
export type ContractStatus = Schemas['ContractStatus']
export type AssignmentRole = Schemas['AssignmentRole']
export type CertificateType = Schemas['CertificateType']
type CustomersQuery = paths['/api/v1/Customers']['get']['parameters']['query']
type EmployeesQuery = paths['/api/v1/employees']['get']['parameters']['query']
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

  // A successful update answers 204 without a body.
  const text = await response.text()
  return (text === '' ? undefined : JSON.parse(text)) as T
}

function withQuery(path: string, query: Record<string, string | number | boolean | undefined> = {}): string {
  const search = new URLSearchParams()
  for (const [name, value] of Object.entries(query)) {
    if (value !== undefined) {
      search.set(name, String(value))
    }
  }
  return search.size === 0 ? path : `${path}?${search}`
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

export function getCustomers(query: CustomersQuery) {
  return request<Schemas['PagedResponseOfCustomerResponse']>(withQuery('/customers', query))
}

export function getCustomer(id: number) {
  return request<Schemas['CustomerResponse']>(`/customers/${id}`)
}

export function createCustomer(customer: Schemas['CreateCustomerRequest']) {
  return request<Schemas['CustomerResponse']>('/customers', { method: 'POST', body: customer })
}

export function getCustomerContracts(customerId: number) {
  return request<Schemas['ContractResponse'][]>(`/customers/${customerId}/contracts`)
}

export function createContract(customerId: number, contract: Schemas['CreateContractRequest']) {
  return request<Schemas['ContractResponse']>(`/customers/${customerId}/contracts`, { method: 'POST', body: contract })
}

export function getContract(id: number) {
  return request<ContractDetail>(`/contracts/${id}`)
}

export function updateContract(id: number, changes: Schemas['UpdateContractRequest']) {
  return request<void>(`/contracts/${id}`, { method: 'PATCH', body: changes })
}

export function createAssignment(contractId: number, assignment: Schemas['CreateAssignmentRequest']) {
  return request<Schemas['AssignmentResponse']>(`/contracts/${contractId}/assignments`, { method: 'POST', body: assignment })
}

export function getEmployees(query: EmployeesQuery) {
  return request<Schemas['PagedResponseOfEmployeeResponse']>(withQuery('/employees', query))
}

export function getEmployee(id: number) {
  return request<Schemas['EmployeeResponse']>(`/employees/${id}`)
}

export function getEmployeeCertificates(employeeId: number) {
  return request<Schemas['CertificateResponse'][]>(`/employees/${employeeId}/certificates`)
}

export function getExpiringCertificates(withinDays: number) {
  return request<Schemas['ExpiringCertificateResponse'][]>(withQuery('/reports/expiring-certificates', { withinDays }))
}

export function getProfessionalWorkload() {
  return request<Schemas['ProfessionalWorkloadResponse'][]>('/reports/professional-workload')
}
