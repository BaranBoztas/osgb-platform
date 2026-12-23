// Reads what was typed; ranges and other rules are checked by the API.
const minInt = -2_147_483_648
const maxInt = 2_147_483_647

export const wholeNumberMessage = 'Enter a valid whole number, for example 25.'
export const amountMessage = 'Enter the amount without thousands separators, for example 12500 or 12500.50.'
export const dateMessage = 'Enter a complete date.'

export function parseWholeNumber(text: string): number | null {
  if (!/^-?\d+$/.test(text.trim())) {
    return null
  }
  const value = Number(text)
  return value >= minInt && value <= maxInt ? value : null
}

// Strict on purpose: "12.500" typed for twelve thousand five hundred must not become 12.5.
export function parseAmount(text: string): number | null {
  const amount = text.trim()
  if (!/^\d+(\.\d{1,2})?$/.test(amount)) {
    return null
  }
  // JavaScript numbers are exact up to 15 digits.
  return amount.replace('.', '').length <= 15 ? Number(amount) : null
}

// The browser reports a half-typed date as empty; only `validity` tells them apart.
export function isIncompleteDate(form: HTMLFormElement, name: string): boolean {
  const input = form.elements.namedItem(name)
  return input instanceof HTMLInputElement && input.validity.badInput
}
