import { useCallback } from 'react'
import { Link, useParams } from 'react-router'
import { getCustomer, getCustomerContracts } from '../api/client'
import { useQuery } from '../api/useQuery'
import { useAuth } from '../auth/useAuth'
import { ContractStatusBadge } from '../components/Badge'
import { NotFound } from '../components/NotFound'
import { QueryView } from '../components/QueryView'
import { Table } from '../components/Table'
import { usePageTitle } from '../components/usePageTitle'
import { formatDate, formatMoney } from '../format'
import { hazardClassLabels } from '../labels'
import { parsePositiveInt } from '../urlValues'

const notFound = <NotFound what="Customer" backTo="/customers" backLabel="Back to customers" />

export function CustomerPage() {
  const id = parsePositiveInt(useParams().id)
  return id === null ? notFound : <CustomerDetails id={id} />
}

function CustomerDetails({ id }: { id: number }) {
  const { isManager } = useAuth()
  const query = useQuery(useCallback(() => getCustomer(id), [id]))
  usePageTitle(query.data?.name ?? 'Customer')

  return (
    <QueryView query={query} notFound={notFound}>
      {(customer) => (
        <>
          <h1>{customer.name}</h1>
          <dl className="details card">
            <div>
              <dt>Tax number</dt>
              <dd>{customer.taxNumber}</dd>
            </div>
            <div>
              <dt>Hazard class</dt>
              <dd>{hazardClassLabels[customer.hazardClass]}</dd>
            </div>
            <div>
              <dt>Employees</dt>
              <dd>{customer.employeeCount}</dd>
            </div>
          </dl>
          <div className="heading">
            <h2>Contracts</h2>
            {isManager && <Link to={`/customers/${customer.id}/contracts/new`} className="button">New contract</Link>}
          </div>
          <CustomerContracts customerId={customer.id} />
        </>
      )}
    </QueryView>
  )
}

function CustomerContracts({ customerId }: { customerId: number }) {
  const query = useQuery(useCallback(() => getCustomerContracts(customerId), [customerId]))

  return (
    <QueryView query={query}>
      {(contracts) => contracts.length === 0
        ? <p>No contracts yet.</p>
        : (
          <Table label="Contracts" columns={['Contract', 'Status', 'Start', 'End', { numeric: 'Monthly fee' }]}>
            {contracts.map((contract) => (
              <tr key={contract.id}>
                <td><Link to={`/contracts/${contract.id}`}>Contract {contract.id}</Link></td>
                <td><ContractStatusBadge status={contract.status} /></td>
                <td className="date">{formatDate(contract.startDate)}</td>
                <td className="date">{contract.endDate === null ? 'Open-ended' : formatDate(contract.endDate)}</td>
                <td className="number">{formatMoney(contract.monthlyFee)}</td>
              </tr>
            ))}
          </Table>
        )}
    </QueryView>
  )
}
