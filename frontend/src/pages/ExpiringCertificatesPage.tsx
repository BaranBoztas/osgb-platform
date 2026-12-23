import { useCallback } from 'react'
import { Link, useSearchParams } from 'react-router'
import { getExpiringCertificates } from '../api/client'
import { useQuery } from '../api/useQuery'
import { ValidityBadge } from '../components/Badge'
import { FilterSelect } from '../components/FilterSelect'
import { QueryView } from '../components/QueryView'
import { Table } from '../components/Table'
import { usePageTitle } from '../components/usePageTitle'
import { formatDate } from '../format'
import { certificateTypeLabels } from '../labels'
import { parseOption } from '../urlValues'

const periods = { 30: '30 days', 60: '60 days', 90: '90 days' }

export function ExpiringCertificatesPage() {
  usePageTitle('Certificates')
  const [searchParams, setSearchParams] = useSearchParams()
  const withinDays = Number(parseOption(searchParams.get('withinDays'), periods) ?? 30)
  const query = useQuery(useCallback(() => getExpiringCertificates(withinDays), [withinDays]))

  return (
    <>
      <h1>Expired and expiring certificates</h1>
      <FilterSelect
        label="Expiring within"
        value={String(withinDays)}
        options={periods}
        onChange={(value) => setSearchParams({ withinDays: value })}
      />
      <QueryView query={query}>
        {(certificates) => certificates.length === 0
          ? <p>No certificates expire within {withinDays} days.</p>
          : (
            <Table label="Certificates" columns={['Employee', 'Certificate', 'Document number', 'Valid until', 'Status']}>
              {certificates.map((certificate) => (
                <tr key={certificate.certificateId}>
                  <td><Link to={`/employees/${certificate.employeeId}`}>{certificate.employeeFullName}</Link></td>
                  <td>{certificateTypeLabels[certificate.type]}</td>
                  <td>{certificate.documentNumber}</td>
                  <td className="date">{formatDate(certificate.validUntil)}</td>
                  <td><ValidityBadge daysRemaining={certificate.daysRemaining} /></td>
                </tr>
              ))}
            </Table>
          )}
      </QueryView>
    </>
  )
}
