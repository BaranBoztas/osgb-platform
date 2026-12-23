import { Link } from 'react-router'
import { usePageTitle } from './usePageTitle'

interface NotFoundProps {
  what: string
  backTo: string
  backLabel: string
}

export function NotFound({ what, backTo, backLabel }: NotFoundProps) {
  usePageTitle(`${what} not found`)

  return (
    <>
      <h1>{what} not found</h1>
      <Link to={backTo}>{backLabel}</Link>
    </>
  )
}
