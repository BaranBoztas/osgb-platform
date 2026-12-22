import { Link, Navigate, Outlet, useLocation } from 'react-router'
import { useAuth } from './useAuth'

export function ProtectedLayout() {
  const { user, signOut } = useAuth()
  const location = useLocation()

  if (user === null) {
    return <Navigate to="/login" replace state={{ from: location.pathname + location.search }} />
  }

  return (
    <>
      <header className="top-bar">
        <Link to="/" className="app-name">OSGB Platform</Link>
        <div className="user">
          <span>{user.fullName}</span>
          <span className="role">{user.role}</span>
          <button type="button" className="secondary" onClick={signOut}>Sign out</button>
        </div>
      </header>
      <main className="page">
        <Outlet />
      </main>
    </>
  )
}
