import { useCallback } from 'react'
import { Link, useSearchParams } from 'react-router'
import { getEmployees } from '../api/client'
import { useQuery } from '../api/useQuery'
import { Badge } from '../components/Badge'
import { FilterSelect } from '../components/FilterSelect'
import { PagedView } from '../components/PagedView'
import { QueryView } from '../components/QueryView'
import { Table } from '../components/Table'
import { usePageTitle } from '../components/usePageTitle'
import { parseOption, parsePositiveInt } from '../urlValues'

const pageSize = 10
const activeOptions = { true: 'Active', false: 'Inactive' }

export function EmployeesPage() {
  usePageTitle('Employees')
  const [searchParams, setSearchParams] = useSearchParams()
  const activeFilter = parseOption(searchParams.get('isActive'), activeOptions)
  const page = parsePositiveInt(searchParams.get('page')) ?? 1
  const query = useQuery(
    useCallback(() => {
      const isActive = activeFilter === undefined ? undefined : activeFilter === 'true'
      return getEmployees({ isActive, page, pageSize })
    }, [activeFilter, page]),
  )

  return (
    <>
      <h1>Employees</h1>
      <FilterSelect
        label="Status"
        value={activeFilter ?? ''}
        options={activeOptions}
        allLabel="All"
        onChange={(value) => setSearchParams(value === '' ? {} : { isActive: value })}
      />
      <QueryView query={query}>
        {({ items, totalCount }) => (
          <PagedView page={page} pageSize={pageSize} totalCount={totalCount} emptyMessage="No employees found.">
            <Table label="Employees" columns={['Name', 'Title', 'Status']}>
              {items.map((employee) => (
                <tr key={employee.id}>
                  <td><Link to={`/employees/${employee.id}`}>{employee.fullName}</Link></td>
                  <td>{employee.title}</td>
                  <td>
                    <Badge tone={employee.isActive ? 'success' : 'neutral'}>{employee.isActive ? 'Active' : 'Inactive'}</Badge>
                  </td>
                </tr>
              ))}
            </Table>
          </PagedView>
        )}
      </QueryView>
    </>
  )
}
