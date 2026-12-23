import { useEffect, useState } from 'react'

export interface Query<T> {
  // Kept when a reload fails, so `data` and `error` can both be set.
  data: T | null
  error: Error | null
  reload: () => void
}

// `load` must be stable (useCallback): a new function means a new request.
export function useQuery<T>(load: () => Promise<T>): Query<T> {
  const [attempt, setAttempt] = useState(0)
  const [result, setResult] = useState<{ load: typeof load; data: T | null; error: Error | null }>({
    load,
    data: null,
    error: null,
  })

  useEffect(() => {
    // A late answer to an earlier request must not replace the current one.
    let ignore = false
    load().then(
      (data) => {
        if (!ignore) {
          setResult({ load, data, error: null })
        }
      },
      (error: unknown) => {
        if (!ignore) {
          setResult((current) => ({
            load,
            data: current.load === load ? current.data : null,
            error: error instanceof Error ? error : new Error('Something went wrong.'),
          }))
        }
      },
    )
    return () => {
      ignore = true
    }
  }, [load, attempt])

  function reload() {
    setResult((current) => ({ ...current, error: null }))
    setAttempt((current) => current + 1)
  }

  const isCurrent = result.load === load
  return { data: isCurrent ? result.data : null, error: isCurrent ? result.error : null, reload }
}
