import type { ComponentProps, ReactNode } from 'react'

interface FieldProps {
  label: string
  name: string
  errors?: string[]
}

function Field({ label, name, errors, children }: FieldProps & { children: ReactNode }) {
  return (
    <div className="field">
      <label htmlFor={name}>{label}</label>
      {children}
      {errors && <p id={`${name}-error`} className="error" role="alert">{errors.join(' ')}</p>}
    </div>
  )
}

type TextFieldProps = FieldProps & Omit<ComponentProps<'input'>, 'id' | 'onChange'> & {
  value: string
  onChange: (value: string) => void
}

export function TextField({ label, name, errors, onChange, ...input }: TextFieldProps) {
  return (
    <Field label={label} name={name} errors={errors}>
      <input
        {...input}
        id={name}
        name={name}
        onChange={(event) => onChange(event.target.value)}
        aria-invalid={errors !== undefined}
        aria-describedby={`${name}-error`}
      />
    </Field>
  )
}

export function DateField(props: TextFieldProps) {
  // max keeps the year at four digits, the most the API can read.
  return <TextField {...props} type="date" max="9999-12-31" />
}

interface SelectFieldProps extends FieldProps {
  value: string
  options: { value: string; label: string }[]
  onChange: (value: string) => void
}

export function SelectField({ label, name, errors, value, options, onChange }: SelectFieldProps) {
  return (
    <Field label={label} name={name} errors={errors}>
      <select
        id={name}
        name={name}
        value={value}
        onChange={(event) => onChange(event.target.value)}
        aria-invalid={errors !== undefined}
        aria-describedby={`${name}-error`}
      >
        <option value="">Select…</option>
        {options.map((option) => <option key={option.value} value={option.value}>{option.label}</option>)}
      </select>
    </Field>
  )
}

export function FormErrors({ messages }: { messages: string[] }) {
  return messages.length === 0 ? null : <p className="error" role="alert">{messages.join(' ')}</p>
}
