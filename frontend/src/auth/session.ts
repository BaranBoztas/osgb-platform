// The only file that touches sessionStorage.
const storageKey = 'osgb.session'

export interface Session {
  accessToken: string
  expiresAt: string
}

export function saveSession({ accessToken, expiresAt }: Session) {
  sessionStorage.setItem(storageKey, JSON.stringify({ accessToken, expiresAt }))
}

export function clearSession() {
  sessionStorage.removeItem(storageKey)
}

export function readSession(): Session | null {
  const stored = sessionStorage.getItem(storageKey)
  if (stored === null) {
    return null
  }

  const session = parseSession(stored)
  if (session === null || !(Date.parse(session.expiresAt) > Date.now())) {
    clearSession()
    return null
  }

  return session
}

// The stored text can be edited by hand in the browser.
function parseSession(stored: string): Session | null {
  try {
    const value = JSON.parse(stored) as Partial<Session> | null
    return typeof value?.accessToken === 'string' && typeof value.expiresAt === 'string'
      ? { accessToken: value.accessToken, expiresAt: value.expiresAt }
      : null
  } catch {
    return null
  }
}
