import { useCallback } from 'react'
import { Link, useParams } from 'react-router'
import { getContract } from '../api/client'
import { useQuery } from '../api/useQuery'
import { useAuth } from '../auth/useAuth'
import { ContractStatusBadge } from '../components/Badge'
import { NotFound } from '../components/NotFound'
import { QueryView } from '../components/QueryView'
import { Table } from '../components/Table'
import { usePageTitle } from '../components/usePageTitle'
import { formatDate, formatMoney } from '../format'
import { assignmentRoleLabels } from '../labels'
import { parsePositiveInt } from '../urlValues'
import { AssignmentForm } from './AssignmentForm'
import { ContractEditForm } from './ContractEditForm'

const notFound = <NotFound what="Contract" backTo="/customers" backLabel="Back to customers" />

export function ContractPage() {
  const id = parsePositiveInt(useParams().id)
  // key: the forms must not carry values over to another contract.
  return id === null ? notFound : <ContractDetails key={id} id={id} />
}

function ContractDetails({ id }: { id: number }) {
  usePageTitle(`Contract ${id}`)
  const { isManager } = useAuth()
  const query = useQuery(useCallback(() => getContract(id), [id]))

  return (
    <QueryView query={query} notFound={notFound}>
      {(contract) => (
        <>
          <h1>Contract {contract.id}</h1>
          <dl className="details three-columns card">
            <div>
              <dt>Customer</dt>
              <dd><Link to={`/customers/${contract.customerId}`}>{contract.customerName}</Link></dd>
            </div>
            <div>
              <dt>Status</dt>
              <dd><ContractStatusBadge status={contract.status} /></dd>
            </div>
            <div>
              <dt>Start</dt>
              <dd>{formatDate(contract.startDate)}</dd>
            </div>
            <div>
              <dt>End</dt>
              <dd>{contract.endDate === null ? 'Open-ended' : formatDate(contract.endDate)}</dd>
            </div>
            <div>
              <dt>Approved on</dt>
              <dd>{contract.approvedOn === null ? '—' : formatDate(contract.approvedOn)}</dd>
            </div>
            <div>
              <dt>Monthly fee</dt>
              <dd>{formatMoney(contract.monthlyFee)}</dd>
            </div>
          </dl>
          <h2>Assigned staff</h2>
          {contract.assignments.length === 0
            ? <p>No staff assigned yet.</p>
            : (
              <Table label="Assigned staff" columns={['Employee', 'Role']}>
                {contract.assignments.map((assignment) => (
                  <tr key={assignment.id}>
                    <td><Link to={`/employees/${assignment.employeeId}`}>{assignment.employeeFullName}</Link></td>
                    <td>{assignmentRoleLabels[assignment.role]}</td>
                  </tr>
                ))}
              </Table>
            )}
          {isManager && (
            <div className="forms">
              <ContractEditForm contract={contract} refreshFailed={query.error !== null} onRefresh={query.reload} />
              <AssignmentForm contract={contract} refreshFailed={query.error !== null} onRefresh={query.reload} />
            </div>
          )}
        </>
      )}
    </QueryView>
  )
}
