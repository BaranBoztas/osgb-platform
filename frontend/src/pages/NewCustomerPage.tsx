import { useState, type FormEvent } from 'react'
import { useNavigate } from 'react-router'
import { createCustomer } from '../api/client'
import { FormErrors, SelectField, TextField } from '../components/fields'
import { useForm } from '../components/useForm'
import { usePageTitle } from '../components/usePageTitle'
import { parseWholeNumber, wholeNumberMessage } from '../formValues'
import { hazardClassLabels, toOptions } from '../labels'
import { parseOption } from '../urlValues'

export function NewCustomerPage() {
  usePageTitle('New customer')
  const navigate = useNavigate()
  const [name, setName] = useState('')
  const [taxNumber, setTaxNumber] = useState('')
  const [hazardClassText, setHazardClassText] = useState('')
  const [employeeCountText, setEmployeeCountText] = useState('')
  const form = useForm(['name', 'taxNumber', 'hazardClass', 'employeeCount'])

  function handleSubmit(event: FormEvent) {
    event.preventDefault()

    const hazardClass = parseOption(hazardClassText, hazardClassLabels)
    const employeeCount = parseWholeNumber(employeeCountText)
    if (hazardClass === undefined || employeeCount === null) {
      form.reject({
        hazardClass: hazardClass === undefined ? 'Select a hazard class.' : null,
        employeeCount: employeeCount === null ? wholeNumberMessage : null,
      })
      return
    }

    void form.submit(async () => {
      const customer = await createCustomer({ name, taxNumber, hazardClass, employeeCount })
      await navigate(`/customers/${customer.id}`)
    })
  }

  return (
    <>
      <h1>New customer</h1>
      <form className="card form" onSubmit={handleSubmit} noValidate>
        <FormErrors messages={form.errors.form} />
        <TextField label="Name" name="name" value={name} onChange={setName} errors={form.errors.fields.name} />
        <TextField
          label="Tax number"
          name="taxNumber"
          inputMode="numeric"
          value={taxNumber}
          onChange={setTaxNumber}
          errors={form.errors.fields.taxNumber}
        />
        <SelectField
          label="Hazard class"
          name="hazardClass"
          value={hazardClassText}
          options={toOptions(hazardClassLabels)}
          onChange={setHazardClassText}
          errors={form.errors.fields.hazardClass}
        />
        <TextField
          label="Number of employees"
          name="employeeCount"
          inputMode="numeric"
          value={employeeCountText}
          onChange={setEmployeeCountText}
          errors={form.errors.fields.employeeCount}
        />
        <button type="submit" disabled={form.isSending}>{form.isSending ? 'Saving…' : 'Save'}</button>
      </form>
    </>
  )
}
