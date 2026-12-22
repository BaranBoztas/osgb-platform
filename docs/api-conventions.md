# API conventions

Rules that apply to every endpoint. The endpoint summary is in the README; the full list is in `/scalar` while the application runs.

## Errors

Every error response is ProblemDetails (`application/problem+json`).

| Code | When |
|---|---|
| 400 | The request itself is invalid: malformed JSON, a value of the wrong type, a missing or out-of-range field. |
| 401 | The access token is missing, invalid or expired; or the login failed. |
| 403 | The token is valid, but the user's role does not allow the request. |
| 404 | The address points to no record (unknown id in the path, unknown route). |
| 409 | The request conflicts with the current state: a duplicate unique value, or a stale `version`. |
| 422 | The request is well-formed but breaks a business rule that needs stored data (e.g. the employee in the body does not exist, is inactive, or has no valid certificate for the role or for the customer's hazard class). |

- Validation errors carry an `errors` object: field name as in the JSON body or the query string (`taxNumber`) → messages. A binding error on the Minimal API endpoints (`/employees`) has no `errors` field.
- Checks run in this order: 401 → 403 → 400 → 404 → 422.
- An unknown route is 404 even without a token.

## Authentication

- Every endpoint needs `Authorization: Bearer <access token>`, except `POST /auth/login`.
- `POST /auth/login` takes an email and a password and returns `accessToken` and `expiresAt`. `GET /auth/me` returns the signed-in user.
- An unknown email, a wrong password and a locked account get the same 401. Five failed attempts lock an account for 5 minutes.
- Each user has one role. `Manager` reads and writes; `Staff` only reads: every `POST` and `PATCH` except login is 403.
- A token is valid for 60 minutes. There is no refresh token: sign in again when it expires. A role change takes effect with the next token.

## Versioning

- The version is in the path: `/api/v1/...`.
- A breaking change gets a new version (`/api/v2/...`); the old one stays.

## Paging

Customer and employee lists are paged.

- `page`: starts at 1, default 1. `pageSize`: 1-100, default 20. A value out of range or not a number is 400; it is not clamped.
- Filter first, then order by `id` ascending, then count and slice. A record never appears on two pages.
- A page after the last one is 200 with `items: []`; `totalCount` is still correct.

```json
{
  "items": [ { "id": 3, "...": "..." } ],
  "page": 2,
  "pageSize": 2,
  "totalCount": 3,
  "totalPages": 2
}
```

`totalCount` counts every record that matches the filter, not only the ones on the page.

Not paged (plain array): an employee's certificates, a customer's contracts, and the reports.

## Concurrent updates

- Every contract response has a `version` field (base64 text).
- `PATCH /contracts/{id}` must send back the `version` it read, unchanged.
- If the contract has changed since then, the request gets 409. Read it again and retry.

## Reports

**`/reports/expiring-certificates?withinDays={n}`**
- Certificates whose last valid day is at most `withinDays` days from today; expired ones are included.
- `withinDays`: 1-365, default 30.
- `daysRemaining`: negative = expired, 0 = today is the last day. "Today" is the server's local date.
- Ordered by `validUntil`, then `id`.

**`/reports/professional-workload`**
- Counts only assignments on `Active` contracts; employees without one are not listed.
- Per employee: `contractCount` (distinct contracts), `customerCount` (distinct customers), `rank`.
- `rank` is by contract count; ties share a rank and the next one is skipped (1, 2, 2, 4).
- Ordered by `rank`, then name.
