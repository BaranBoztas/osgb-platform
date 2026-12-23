import { useId } from 'react'

interface FilterSelectProps {
  label: string
  value: string
  options: Record<string, string>
  // Text of the empty choice; without it there is no such choice.
  allLabel?: string
  onChange: (value: string) => void
}

export function FilterSelect({ label, value, options, allLabel, onChange }: FilterSelectProps) {
  const id = useId()

  return (
    <div className="filter">
      <label htmlFor={id}>{label}</label>
      <select id={id} value={value} onChange={(event) => onChange(event.target.value)}>
        {allLabel && <option value="">{allLabel}</option>}
        {Object.entries(options).map(([option, text]) => <option key={option} value={option}>{text}</option>)}
      </select>
    </div>
  )
}
