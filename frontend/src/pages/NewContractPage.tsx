import { useCallback, useState, type FormEvent } from 'react'
import { Link, useNavigate, useParams } from 'react-router'
import { createContract, getCustomer } from '../api/client'
import { useQuery } from '../api/useQuery'
import { DateField, FormErrors, TextField } from '../components/fields'
import { NotFound } from '../components/NotFound'
import { QueryView } from '../components/QueryView'
import { useForm } from '../components/useForm'
import { usePageTitle } from '../components/usePageTitle'
import { amountMessage, dateMessage, isIncompleteDate, parseAmount } from '../formValues'
import { parsePositiveInt } from '../urlValues'

const notFound = <NotFound what="Customer" backTo="/customers" backLabel="Back to customers" />

export function NewContractPage() {
  const id = parsePositiveInt(useParams().id)
  return id === null ? notFound : <NewContract customerId={id} />
}

function NewContract({ customerId }: { customerId: number }) {
  usePageTitle('New contract')
  const query = useQuery(useCallback(() => getCustomer(customerId), [customerId]))

  return (
    <QueryView query={query} notFound={notFound}>
      {(customer) => (
        <>
          <h1>New contract</h1>
          <p>Customer: <Link to={`/customers/${customer.id}`}>{customer.name}</Link></p>
          <NewContractForm customerId={customer.id} />
        </>
      )}
    </QueryView>
  )
}

function NewContractForm({ customerId }: { customerId: number }) {
  const navigate = useNavigate()
  const [startDate, setStartDate] = useState('')
  const [endDate, setEndDate] = useState('')
  const [monthlyFeeText, setMonthlyFeeText] = useState('')
  const form = useForm(['startDate', 'endDate', 'monthlyFee'])

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()

    const monthlyFee = parseAmount(monthlyFeeText)
    const endDateIncomplete = isIncompleteDate(event.currentTarget, 'endDate')
    if (startDate === '' || endDateIncomplete || monthlyFee === null) {
      form.reject({
        startDate: startDate === '' ? dateMessage : null,
        endDate: endDateIncomplete ? dateMessage : null,
        monthlyFee: monthlyFee === null ? amountMessage : null,
      })
      return
    }

    void form.submit(async () => {
      const contract = await createContract(customerId, { startDate, endDate: endDate === '' ? null : endDate, monthlyFee })
      await navigate(`/contracts/${contract.id}`)
    })
  }

  return (
    <form className="card form" onSubmit={handleSubmit} noValidate>
      <FormErrors messages={form.errors.form} />
      <DateField label="Start" name="startDate" value={startDate} onChange={setStartDate} errors={form.errors.fields.startDate} />
      <DateField label="End (optional)" name="endDate" value={endDate} onChange={setEndDate} errors={form.errors.fields.endDate} />
      <TextField
        label="Monthly fee (TRY)"
        name="monthlyFee"
        inputMode="decimal"
        value={monthlyFeeText}
        onChange={setMonthlyFeeText}
        errors={form.errors.fields.monthlyFee}
      />
      <button type="submit" disabled={form.isSending}>{form.isSending ? 'Saving…' : 'Save'}</button>
    </form>
  )
}
