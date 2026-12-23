import { useState, type FormEvent } from 'react'
import { updateContract, type ContractDetail } from '../api/client'
import { DateField, FormErrors, TextField } from '../components/fields'
import { useForm } from '../components/useForm'
import { toAmountText } from '../format'
import { amountMessage, dateMessage, isIncompleteDate, parseAmount } from '../formValues'

interface ContractEditFormProps {
  contract: ContractDetail
  refreshFailed: boolean
  onRefresh: () => void
}

// What to do when the contract that was asked for arrives; `previous` is the one it replaces.
type Awaited =
  | { reason: 'saved'; previous: ContractDetail; monthlyFee: number; endDate: string | null }
  | { reason: 'loadLatest'; previous: ContractDetail }

export function ContractEditForm({ contract, refreshFailed, onRefresh }: ContractEditFormProps) {
  const [monthlyFeeText, setMonthlyFeeText] = useState(toAmountText(contract.monthlyFee))
  const [endDate, setEndDate] = useState(contract.endDate ?? '')
  // Belongs to the values in the form, not to the latest `contract`: that one is also reloaded after an assignment,
  // and taking its version would silently overwrite someone else's change.
  const [version, setVersion] = useState(contract.version)
  const [awaited, setAwaited] = useState<Awaited | null>(null)
  const [isSaved, setIsSaved] = useState(false)
  const [fillCount, setFillCount] = useState(0)
  const form = useForm(['monthlyFee', 'endDate'])

  if (awaited !== null && awaited.previous !== contract) {
    setAwaited(null)
    if (awaited.reason === 'loadLatest') {
      setMonthlyFeeText(toAmountText(contract.monthlyFee))
      setEndDate(contract.endDate ?? '')
      setVersion(contract.version)
      setFillCount(fillCount + 1)
      form.reset()
    } else if (awaited.monthlyFee === contract.monthlyFee && awaited.endDate === contract.endDate) {
      setVersion(contract.version)
    }
    // Otherwise someone changed it right after this save; the old version makes the next save a 409.
  }

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setIsSaved(false)

    const monthlyFee = parseAmount(monthlyFeeText)
    const endDateIncomplete = isIncompleteDate(event.currentTarget, 'endDate')
    if (monthlyFee === null || endDateIncomplete) {
      form.reject({
        monthlyFee: monthlyFee === null ? amountMessage : null,
        endDate: endDateIncomplete ? dateMessage : null,
      })
      return
    }

    const changes = { monthlyFee, endDate: endDate === '' ? null : endDate }
    void form.submit(async () => {
      await updateContract(contract.id, { ...changes, version })
      form.reset()
      setIsSaved(true)
      setAwaited({ reason: 'saved', previous: contract, ...changes })
      onRefresh()
    })
  }

  function loadLatest() {
    setAwaited({ reason: 'loadLatest', previous: contract })
    onRefresh()
  }

  return (
    <form className="card" onSubmit={handleSubmit} noValidate>
      <h2>Edit contract</h2>
      <FormErrors messages={form.errors.form} />
      {form.errors.status === 409 && (
        <p><button type="button" className="secondary" onClick={loadLatest}>Load latest version</button></p>
      )}
      <TextField
        label="Monthly fee (TRY)"
        name="monthlyFee"
        inputMode="decimal"
        value={monthlyFeeText}
        onChange={setMonthlyFeeText}
        errors={form.errors.fields.monthlyFee}
      />
      {/* key: a half-typed date is not in the state, so only a new input clears it. */}
      <DateField
        key={fillCount}
        label="End (empty = open-ended)"
        name="endDate"
        value={endDate}
        onChange={setEndDate}
        errors={form.errors.fields.endDate}
      />
      <button type="submit" disabled={form.isSending || awaited !== null}>{form.isSending ? 'Saving…' : 'Save'}</button>
      {isSaved && (
        <p role="status">
          {awaited !== null && refreshFailed
            ? 'Saved, but the page could not be refreshed. Use “Try again” at the top before the next change.'
            : 'Saved.'}
        </p>
      )}
    </form>
  )
}
