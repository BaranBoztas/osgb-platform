import type { ReactNode } from 'react'
import { Link, useSearchParams } from 'react-router'

interface PagedViewProps {
  page: number
  pageSize: number
  totalCount: number
  emptyMessage: string
  children: ReactNode
}

// The page number is kept in the address, next to the filter.
export function PagedView({ page, pageSize, totalCount, emptyMessage, children }: PagedViewProps) {
  const [searchParams] = useSearchParams()
  const pageCount = Math.ceil(totalCount / pageSize)

  function linkTo(target: number) {
    const search = new URLSearchParams(searchParams)
    if (target === 1) {
      search.delete('page')
    } else {
      search.set('page', String(target))
    }
    return { search: search.toString() }
  }

  if (totalCount === 0) {
    return <p>{emptyMessage}</p>
  }

  if (page > pageCount) {
    return <p>There is no page {page}. <Link to={linkTo(1)}>Go to the first page</Link></p>
  }

  return (
    <>
      {children}
      <nav className="pagination" aria-label="Pages">
        {page > 1 && <Link to={linkTo(page - 1)}>Previous</Link>}
        <span>Page {page} of {pageCount}</span>
        {page < pageCount && <Link to={linkTo(page + 1)}>Next</Link>}
        <span className="muted">{totalCount} in total</span>
      </nav>
    </>
  )
}
