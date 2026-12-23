import { createContext, useContext } from 'react'
import type { CurrentUser } from '../api/client'

export interface Auth {
  user: CurrentUser | null
  // Hides write actions only; the API enforces the role.
  isManager: boolean
  // False when the session ended by itself.
  signedOutByUser: boolean
  signIn: (email: string, password: string) => Promise<void>
  signOut: () => void
}

export const AuthContext = createContext<Auth | null>(null)

export function useAuth(): Auth {
  const auth = useContext(AuthContext)
  if (auth === null) {
    throw new Error('useAuth must be used inside AuthProvider.')
  }
  return auth
}
