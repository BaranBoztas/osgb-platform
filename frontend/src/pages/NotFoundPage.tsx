import { Link } from 'react-router'

export function NotFoundPage() {
  return (
    <main className="page">
      <h1>Page not found</h1>
      <Link to="/">Go to the home page</Link>
    </main>
  )
}
