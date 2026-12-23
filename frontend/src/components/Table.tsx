import type { ReactNode } from 'react'

interface TableProps {
  label: string
  columns: (string | { numeric: string })[]
  children: ReactNode
}

export function Table({ label, columns, children }: TableProps) {
  return (
    <div className="table-wrap">
      <table aria-label={label}>
        <thead>
          <tr>
            {columns.map((column) =>
              typeof column === 'string'
                ? <th key={column} scope="col">{column}</th>
                : <th key={column.numeric} scope="col" className="number">{column.numeric}</th>,
            )}
          </tr>
        </thead>
        <tbody>{children}</tbody>
      </table>
    </div>
  )
}
