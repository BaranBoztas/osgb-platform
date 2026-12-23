import type { ReactNode } from 'react'
import { ApiError } from '../api/client'
import type { Query } from '../api/useQuery'

interface QueryViewProps<T> {
  query: Query<T>
  // Shown instead of the error message on 404.
  notFound?: ReactNode
  children: (data: T) => ReactNode
}

export function QueryView<T>({ query, notFound, children }: QueryViewProps<T>) {
  const { data, error, reload } = query

  if (error !== null) {
    if (notFound && error instanceof ApiError && error.status === 404) {
      return notFound
    }
    return (
      <>
        <p className="error" role="alert">{error.message}</p>
        <button type="button" onClick={reload}>Try again</button>
      </>
    )
  }

  return data === null ? <p role="status">Loading…</p> : children(data)
}
