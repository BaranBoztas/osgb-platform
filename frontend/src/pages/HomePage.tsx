import { useAuth } from '../auth/useAuth'

export function HomePage() {
  const { user } = useAuth()
  return <h1>Welcome, {user?.fullName}</h1>
}
