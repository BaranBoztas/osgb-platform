import { Link, Navigate, NavLink, Outlet, useLocation } from 'react-router'
import { useAuth } from './useAuth'

export function ProtectedLayout() {
  const { user, signedOutByUser, signOut } = useAuth()
  const location = useLocation()

  if (user === null) {
    // After Sign out the next user may be someone else, so they start from the home page.
    const state = signedOutByUser ? null : { from: location.pathname + location.search }
    return <Navigate to="/login" replace state={state} />
  }

  return (
    <>
      <header className="top-bar">
        <Link to="/" className="app-name">OSGB Platform</Link>
        <nav aria-label="Main">
          <NavLink to="/" end>Certificates</NavLink>
          <NavLink to="/customers">Customers</NavLink>
          <NavLink to="/employees">Employees</NavLink>
          <NavLink to="/workload">Workload</NavLink>
        </nav>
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
