import { useCallback } from 'react'
import { Link, useSearchParams } from 'react-router'
import { getCustomers } from '../api/client'
import { useQuery } from '../api/useQuery'
import { useAuth } from '../auth/useAuth'
import { FilterSelect } from '../components/FilterSelect'
import { PagedView } from '../components/PagedView'
import { QueryView } from '../components/QueryView'
import { Table } from '../components/Table'
import { usePageTitle } from '../components/usePageTitle'
import { hazardClassLabels } from '../labels'
import { parseOption, parsePositiveInt } from '../urlValues'

const pageSize = 10

export function CustomersPage() {
  usePageTitle('Customers')
  const { isManager } = useAuth()
  const [searchParams, setSearchParams] = useSearchParams()
  const hazardClass = parseOption(searchParams.get('hazardClass'), hazardClassLabels)
  const page = parsePositiveInt(searchParams.get('page')) ?? 1
  const query = useQuery(
    useCallback(() => getCustomers({ hazardClass, page, pageSize }), [hazardClass, page]),
  )

  return (
    <>
      <div className="heading">
        <h1>Customers</h1>
        {isManager && <Link to="/customers/new" className="button">New customer</Link>}
      </div>
      <FilterSelect
        label="Hazard class"
        value={hazardClass ?? ''}
        options={hazardClassLabels}
        allLabel="All"
        onChange={(value) => setSearchParams(value === '' ? {} : { hazardClass: value })}
      />
      <QueryView query={query}>
        {({ items, totalCount }) => (
          <PagedView page={page} pageSize={pageSize} totalCount={totalCount} emptyMessage="No customers found.">
            <Table label="Customers" columns={['Name', 'Tax number', 'Hazard class', { numeric: 'Employees' }]}>
              {items.map((customer) => (
                <tr key={customer.id}>
                  <td><Link to={`/customers/${customer.id}`}>{customer.name}</Link></td>
                  <td>{customer.taxNumber}</td>
                  <td>{hazardClassLabels[customer.hazardClass]}</td>
                  <td className="number">{customer.employeeCount}</td>
                </tr>
              ))}
            </Table>
          </PagedView>
        )}
      </QueryView>
    </>
  )
}
