import { useState, type FormEvent } from 'react'
import { Navigate, useLocation } from 'react-router'
import { ApiError } from '../api/client'
import { useAuth } from '../auth/useAuth'
import { usePageTitle } from '../components/usePageTitle'

// "//host" would leave the application.
function returnPath(state: unknown): string {
  const from = (state as { from?: unknown } | null)?.from
  return typeof from === 'string' && /^\/(?![/\\])/.test(from) ? from : '/'
}

export function LoginPage() {
  usePageTitle('Sign in')
  const { user, signIn } = useAuth()
  const location = useLocation()
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [isSending, setIsSending] = useState(false)
  const [formError, setFormError] = useState<string | null>(null)
  const [fieldErrors, setFieldErrors] = useState<Record<string, string[]>>({})

  if (user !== null) {
    return <Navigate to={returnPath(location.state)} replace />
  }

  async function handleSubmit(event: FormEvent) {
    event.preventDefault()
    setIsSending(true)
    setFormError(null)
    setFieldErrors({})

    try {
      await signIn(email, password)
    } catch (error) {
      if (error instanceof ApiError && (error.errors.email || error.errors.password)) {
        setFieldErrors(error.errors)
      } else {
        setFormError(error instanceof Error ? error.message : 'Something went wrong.')
      }
      setIsSending(false)
    }
  }

  return (
    <main className="page login">
      <h1>OSGB Platform</h1>
      {/* noValidate: the API's messages are shown instead of the browser's. */}
      <form className="card" onSubmit={handleSubmit} noValidate>
        {formError && <p className="error" role="alert">{formError}</p>}

        <div className="field">
          <label htmlFor="email">Email</label>
          <input
            id="email"
            type="email"
            autoComplete="username"
            value={email}
            onChange={(event) => setEmail(event.target.value)}
            aria-invalid={fieldErrors.email !== undefined}
            aria-describedby="email-error"
          />
          <FieldError id="email-error" messages={fieldErrors.email} />
        </div>

        <div className="field">
          <label htmlFor="password">Password</label>
          <input
            id="password"
            type="password"
            autoComplete="current-password"
            value={password}
            onChange={(event) => setPassword(event.target.value)}
            aria-invalid={fieldErrors.password !== undefined}
            aria-describedby="password-error"
          />
          <FieldError id="password-error" messages={fieldErrors.password} />
        </div>

        <button type="submit" disabled={isSending}>{isSending ? 'Signing in…' : 'Sign in'}</button>
      </form>
    </main>
  )
}

function FieldError({ id, messages }: { id: string; messages?: string[] }) {
  return messages ? <p id={id} className="error" role="alert">{messages.join(' ')}</p> : null
}
