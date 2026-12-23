import { Link } from 'react-router'
import { getProfessionalWorkload } from '../api/client'
import { useQuery } from '../api/useQuery'
import { QueryView } from '../components/QueryView'
import { Table } from '../components/Table'
import { usePageTitle } from '../components/usePageTitle'

export function WorkloadPage() {
  usePageTitle('Workload')
  const query = useQuery(getProfessionalWorkload)

  return (
    <>
      <h1>Workload</h1>
      <QueryView query={query}>
        {(rows) => rows.length === 0
          ? <p>No one is assigned to an active contract.</p>
          : (
            <Table label="Workload" columns={[{ numeric: 'Rank' }, 'Employee', { numeric: 'Contracts' }, { numeric: 'Customers' }]}>
              {rows.map((row) => (
                <tr key={row.employeeId}>
                  <td className="number">{row.rank}</td>
                  <td><Link to={`/employees/${row.employeeId}`}>{row.fullName}</Link></td>
                  <td className="number">{row.contractCount}</td>
                  <td className="number">{row.customerCount}</td>
                </tr>
              ))}
            </Table>
          )}
      </QueryView>
      <p className="muted">Only active contracts are counted.</p>
    </>
  )
}
