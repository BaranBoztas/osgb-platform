import { useState } from 'react'
import { ApiError } from '../api/client'

interface FormErrorState {
  status: number | null
  // Shown above the form.
  form: string[]
  // Field name -> messages, shown under the field.
  fields: Record<string, string[]>
}

const noErrors: FormErrorState = { status: null, form: [], fields: {} }

function toErrorState(error: unknown, fieldNames: string[]): FormErrorState {
  if (!(error instanceof ApiError)) {
    return { ...noErrors, form: [error instanceof Error ? error.message : 'Something went wrong.'] }
  }

  const entries = Object.entries(error.errors)
  if (entries.length === 0) {
    return { status: error.status, form: [error.detail], fields: {} }
  }

  return {
    status: error.status,
    form: entries.filter(([name]) => !fieldNames.includes(name)).flatMap(([, messages]) => messages),
    fields: Object.fromEntries(entries.filter(([name]) => fieldNames.includes(name))),
  }
}

export function useForm(fieldNames: string[]) {
  const [isSending, setIsSending] = useState(false)
  const [errors, setErrors] = useState(noErrors)

  // Shows messages without sending anything; null means the field is fine.
  function reject(messages: Record<string, string | null>) {
    const fields: Record<string, string[]> = {}
    for (const [name, message] of Object.entries(messages)) {
      if (message !== null) {
        fields[name] = [message]
      }
    }
    setErrors({ ...noErrors, fields })
  }

  // After success the form stays locked until it leaves the page or calls reset().
  async function submit(send: () => Promise<void>) {
    setIsSending(true)
    setErrors(noErrors)
    try {
      await send()
    } catch (error) {
      setErrors(toErrorState(error, fieldNames))
      setIsSending(false)
    }
  }

  function reset() {
    setIsSending(false)
    setErrors(noErrors)
  }

  return { isSending, errors, reject, submit, reset }
}
