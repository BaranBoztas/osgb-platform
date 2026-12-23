import { useEffect, useState, type ReactNode } from 'react'
import { ApiError, getCurrentUser, login, onSessionEnded, type CurrentUser } from '../api/client'
import { clearSession, readSession, saveSession } from './session'
import { AuthContext } from './useAuth'

type AuthState =
  | { status: 'checking' }
  | { status: 'failed'; message: string }
  | { status: 'signedOut'; byUser: boolean }
  | { status: 'signedIn'; user: CurrentUser }

export function AuthProvider({ children }: { children: ReactNode }) {
  const [state, setState] = useState<AuthState>(() =>
    readSession() === null ? { status: 'signedOut', byUser: false } : { status: 'checking' },
  )

  useEffect(() => onSessionEnded(() => setState({ status: 'signedOut', byUser: false })), [])

  useEffect(() => {
    // The back button can bring back a page as it was before Sign out, data included.
    function handlePageShow(event: PageTransitionEvent) {
      if (event.persisted) {
        setState(readSession() === null ? { status: 'signedOut', byUser: true } : { status: 'checking' })
      }
    }
    window.addEventListener('pageshow', handlePageShow)
    return () => window.removeEventListener('pageshow', handlePageShow)
  }, [])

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
    setState({ status: 'signedOut', byUser: true })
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
  const signedOutByUser = state.status === 'signedOut' && state.byUser
  return (
    <AuthContext value={{ user, isManager: user?.role === 'Manager', signedOutByUser, signIn, signOut }}>
      {children}
    </AuthContext>
  )
}
