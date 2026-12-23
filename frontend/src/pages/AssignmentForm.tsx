import { useState, type FormEvent } from 'react'
import { createAssignment, getEmployees, type ContractDetail } from '../api/client'
import { useQuery } from '../api/useQuery'
import { FormErrors, SelectField } from '../components/fields'
import { QueryView } from '../components/QueryView'
import { useForm } from '../components/useForm'
import { assignmentRoleLabels, toOptions } from '../labels'
import { parseOption, parsePositiveInt } from '../urlValues'

interface AssignmentFormProps {
  contract: ContractDetail
  refreshFailed: boolean
  onRefresh: () => void
}

// 100 is the API's largest page.
function getActiveEmployees() {
  return getEmployees({ isActive: true, page: 1, pageSize: 100 })
}

export function AssignmentForm({ contract, refreshFailed, onRefresh }: AssignmentFormProps) {
  const employees = useQuery(getActiveEmployees)
  const [employeeIdText, setEmployeeIdText] = useState('')
  const [roleText, setRoleText] = useState('')
  const [assignedName, setAssignedName] = useState<string | null>(null)
  // The assignment that the list on the page does not show yet.
  const [awaited, setAwaited] = useState<{ previous: ContractDetail; employeeIdText: string; roleText: string } | null>(null)
  const form = useForm(['employeeId', 'role'])

  if (awaited !== null && awaited.previous !== contract) {
    setAwaited(null)
    // Cleared so that a second click does not assign twice, unless something else was selected meanwhile.
    if (awaited.employeeIdText === employeeIdText && awaited.roleText === roleText) {
      setEmployeeIdText('')
      setRoleText('')
    }
  }

  function handleSubmit(event: FormEvent) {
    event.preventDefault()
    setAssignedName(null)

    const employeeId = parsePositiveInt(employeeIdText)
    const role = parseOption(roleText, assignmentRoleLabels)
    if (employeeId === null || role === undefined) {
      form.reject({
        employeeId: employeeId === null ? 'Select an employee.' : null,
        role: role === undefined ? 'Select a role.' : null,
      })
      return
    }

    void form.submit(async () => {
      const assignment = await createAssignment(contract.id, { employeeId, role })
      form.reset()
      setAssignedName(assignment.employeeFullName)
      setAwaited({ previous: contract, employeeIdText, roleText })
      onRefresh()
    })
  }

  return (
    <form className="card" onSubmit={handleSubmit} noValidate>
      <h2>Assign staff</h2>
      <FormErrors messages={form.errors.form} />
      <QueryView query={employees}>
        {({ items, totalCount }) => (
          <>
            <SelectField
              label="Employee"
              name="employeeId"
              value={employeeIdText}
              options={items.map((employee) => ({ value: String(employee.id), label: `${employee.fullName} – ${employee.title}` }))}
              onChange={setEmployeeIdText}
              errors={form.errors.fields.employeeId}
            />
            {totalCount > items.length && (
              <p className="muted">Only the first {items.length} of {totalCount} active employees are listed.</p>
            )}
            <SelectField
              label="Role"
              name="role"
              value={roleText}
              options={toOptions(assignmentRoleLabels)}
              onChange={setRoleText}
              errors={form.errors.fields.role}
            />
            <button type="submit" disabled={form.isSending || awaited !== null}>{form.isSending ? 'Assigning…' : 'Assign'}</button>
          </>
        )}
      </QueryView>
      {assignedName !== null && (
        <p role="status">
          {awaited !== null && refreshFailed
            ? `${assignedName} was assigned, but the page could not be refreshed. Use “Try again” at the top.`
            : `${assignedName} was assigned.`}
        </p>
      )}
    </form>
  )
}
