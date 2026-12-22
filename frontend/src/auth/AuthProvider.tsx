import { useEffect, useState, type ReactNode } from 'react'
import { ApiError, getCurrentUser, login, onSessionEnded, type CurrentUser } from '../api/client'
import { clearSession, readSession, saveSession } from './session'
import { AuthContext } from './useAuth'

type AuthState =
  | { status: 'checking' }
  | { status: 'failed'; message: string }
  | { status: 'signedOut' }
  | { status: 'signedIn'; user: CurrentUser }

export function AuthProvider({ children }: { children: ReactNode }) {
  const [state, setState] = useState<AuthState>(() => ({
    status: readSession() === null ? 'signedOut' : 'checking',
  }))

  useEffect(() => onSessionEnded(() => setState({ status: 'signedOut' })), [])

  useEffect(() => {
    if (state.status !== 'checking') {
      return
    }

    let ignore = false
    getCurrentUser().then(
      (user) => {
        if (!ignore) {
          setState({ status: 'signedIn', user })
        }
      },
      (error: unknown) => {
        // On 401 the session has already ended; any other failure keeps it.
        if (!ignore && !(error instanceof ApiError && error.status === 401)) {
          setState({ status: 'failed', message: error instanceof Error ? error.message : 'Something went wrong.' })
        }
      },
    )
    return () => {
      ignore = true
    }
  }, [state.status])

  async function signIn(email: string, password: string) {
    saveSession(await login({ email, password }))
    setState({ status: 'checking' })
  }

  function signOut() {
    clearSession()
    setState({ status: 'signedOut' })
  }

  // No page renders before the check ends, so the sign-in page does not flash on reload.
  if (state.status === 'checking') {
    return <p className="page" role="status">Loading…</p>
  }

  if (state.status === 'failed') {
    return (
      <div className="page">
        <p className="error" role="alert">{state.message}</p>
        <button type="button" onClick={() => setState({ status: 'checking' })}>Try again</button>
      </div>
    )
  }

  const user = state.status === 'signedIn' ? state.user : null
  return (
    <AuthContext value={{ user, isManager: user?.role === 'Manager', signIn, signOut }}>
      {children}
    </AuthContext>
  )
}
