import { useState, type FormEvent } from 'react'
import { Navigate, useLocation } from 'react-router'
import { useAuth } from '../auth/useAuth'
import { FormErrors, TextField } from '../components/fields'
import { useForm } from '../components/useForm'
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
  const form = useForm(['email', 'password'])

  if (user !== null) {
    return <Navigate to={returnPath(location.state)} replace />
  }

  function handleSubmit(event: FormEvent) {
    event.preventDefault()
    void form.submit(() => signIn(email, password))
  }

  return (
    <main className="page login">
      <h1>OSGB Platform</h1>
      {/* noValidate: the API's messages are shown instead of the browser's. */}
      <form className="card" onSubmit={handleSubmit} noValidate>
        <FormErrors messages={form.errors.form} />
        <TextField
          label="Email"
          name="email"
          type="email"
          autoComplete="username"
          value={email}
          onChange={setEmail}
          errors={form.errors.fields.email}
        />
        <TextField
          label="Password"
          name="password"
          type="password"
          autoComplete="current-password"
          value={password}
          onChange={setPassword}
          errors={form.errors.fields.password}
        />
        <button type="submit" disabled={form.isSending}>{form.isSending ? 'Signing in…' : 'Sign in'}</button>
      </form>
    </main>
  )
}
