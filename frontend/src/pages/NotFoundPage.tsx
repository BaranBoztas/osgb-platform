import { Link } from 'react-router'
import { usePageTitle } from '../components/usePageTitle'

export function NotFoundPage() {
  usePageTitle('Page not found')

  return (
    <main className="page">
      <h1>Page not found</h1>
      <Link to="/">Go to the home page</Link>
    </main>
  )
}
