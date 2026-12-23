// API dates have no time zone; UTC on both sides keeps the day from shifting.
const dateFormat = new Intl.DateTimeFormat('en-GB', { day: 'numeric', month: 'short', year: 'numeric', timeZone: 'UTC' })

const moneyFormat = new Intl.NumberFormat('en-US', { style: 'currency', currency: 'TRY', currencyDisplay: 'code' })

export function formatDate(date: string): string {
  return dateFormat.format(new Date(date))
}

export function formatMoney(amount: number): string {
  return moneyFormat.format(amount)
}

// The form a money field accepts (parseAmount).
export function toAmountText(amount: number): string {
  return Number.isInteger(amount) ? String(amount) : amount.toFixed(2)
}

// Negative when the date has passed.
export function daysUntil(date: string): number {
  const now = new Date()
  const today = Date.UTC(now.getFullYear(), now.getMonth(), now.getDate())
  return Math.round((Date.parse(date) - today) / 86_400_000)
}
