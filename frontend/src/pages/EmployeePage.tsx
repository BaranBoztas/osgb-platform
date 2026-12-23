import { useCallback } from 'react'
import { useParams } from 'react-router'
import { getEmployee, getEmployeeCertificates } from '../api/client'
import { useQuery } from '../api/useQuery'
import { Badge, ValidityBadge } from '../components/Badge'
import { NotFound } from '../components/NotFound'
import { QueryView } from '../components/QueryView'
import { Table } from '../components/Table'
import { usePageTitle } from '../components/usePageTitle'
import { daysUntil, formatDate } from '../format'
import { certificateTypeLabels } from '../labels'
import { parsePositiveInt } from '../urlValues'

const notFound = <NotFound what="Employee" backTo="/employees" backLabel="Back to employees" />

export function EmployeePage() {
  const id = parsePositiveInt(useParams().id)
  return id === null ? notFound : <EmployeeDetails id={id} />
}

function EmployeeDetails({ id }: { id: number }) {
  const query = useQuery(useCallback(() => getEmployee(id), [id]))
  usePageTitle(query.data?.fullName ?? 'Employee')

  return (
    <QueryView query={query} notFound={notFound}>
      {(employee) => (
        <>
          <h1>{employee.fullName}</h1>
          <dl className="details card">
            <div>
              <dt>Title</dt>
              <dd>{employee.title}</dd>
            </div>
            <div>
              <dt>Status</dt>
              <dd>
                <Badge tone={employee.isActive ? 'success' : 'neutral'}>{employee.isActive ? 'Active' : 'Inactive'}</Badge>
              </dd>
            </div>
          </dl>
          <h2>Certificates</h2>
          <EmployeeCertificates employeeId={employee.id} />
        </>
      )}
    </QueryView>
  )
}

function EmployeeCertificates({ employeeId }: { employeeId: number }) {
  const query = useQuery(useCallback(() => getEmployeeCertificates(employeeId), [employeeId]))

  return (
    <QueryView query={query}>
      {(certificates) => certificates.length === 0
        ? <p>No certificates yet.</p>
        : (
          <Table label="Certificates" columns={['Certificate', 'Class', 'Document number', 'Valid until', 'Status']}>
            {certificates.map((certificate) => (
              <tr key={certificate.id}>
                <td>{certificateTypeLabels[certificate.type]}</td>
                <td>{certificate.class ?? '—'}</td>
                <td>{certificate.documentNumber}</td>
                <td className="date">{formatDate(certificate.validUntil)}</td>
                <td><ValidityBadge daysRemaining={daysUntil(certificate.validUntil)} /></td>
              </tr>
            ))}
          </Table>
        )}
    </QueryView>
  )
}
