import { Outlet } from 'react-router'
import { useAuth } from './useAuth'

export function ManagerOnly() {
  const { isManager } = useAuth()
  return isManager ? <Outlet /> : <p>Only managers can do this.</p>
}
