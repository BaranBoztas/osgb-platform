// The API's ids and page numbers are 32-bit integers.
const maxInt = 2_147_483_647

export function parsePositiveInt(text: string | null | undefined): number | null {
  if (!text || !/^[1-9]\d*$/.test(text)) {
    return null
  }
  const value = Number(text)
  return value <= maxInt ? value : null
}

// Returns undefined for a value that is not one of the options.
export function parseOption<T extends string>(text: string | null, options: Record<T, string>): T | undefined {
  return text !== null && Object.hasOwn(options, text) ? (text as T) : undefined
}
