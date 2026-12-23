import { Fragment, type ReactNode } from 'react'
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

  if (data !== null) {
    return (
      <>
        {error && (
          <div className="card notice" role="alert">
            <p className="error">This page could not be refreshed. {error.message}</p>
            <button type="button" onClick={reload}>Try again</button>
          </div>
        )}
        <Fragment key="content">{children(data)}</Fragment>
      </>
    )
  }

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

  return <p role="status">Loading…</p>
}
