# OSGB Platform

[![CI](https://github.com/BaranBoztas/osgb-platform/actions/workflows/ci.yml/badge.svg)](https://github.com/BaranBoztas/osgb-platform/actions/workflows/ci.yml)

A web application (REST API and React front end) for occupational health and safety (OHS) service companies in Turkey: it tracks client companies, staff and the validity of their certificates, service contracts, and assignments of staff to contracts.
It is a portfolio project built with ASP.NET Core, SQL Server and React; all data is synthetic.

## Domain in brief

- **OSGB:** a company that provides occupational health and safety services to other companies (workplace safety specialists, occupational physicians, other health personnel).
- **Hazard class:** every client company has one: less dangerous (`LowHazard`), dangerous (`Hazardous`) or very dangerous (`VeryHazardous`).
- **Certificates:** OSGB staff hold professional certificates (safety specialist certificates also have a class A, B or C); each certificate is valid until a given date.
- **Contracts and assignments:** an OSGB signs a service contract with a client company and assigns staff to it as safety specialist, occupational physician or other health personnel; the assigned person must hold a valid certificate for the role, and a safety specialist's class must cover the customer's hazard class.

## Features

- **Customers:** list (hazard class filter, paging), get one, create.
- **Employees:** list (active / inactive filter, paging), get one.
- **Certificates:** list an employee's certificates, add a certificate, get one, update its validity date.
- **Contracts:** create a contract for a customer, list a customer's contracts, get contract details with its assignments, update the monthly fee and end date.
- **Assignments:** assign an employee to a contract, get one.
- **Authentication:** sign in with email and password, get the signed-in user. Managers read and write; staff only read.
- **Reports:** certificates that have expired or expire within N days; workload of each professional on active contracts, ranked.
- **Front end:** pages for expiring certificates, customers, contracts, employees and workload; filters and page numbers stay in the address. Managers add customers and contracts, edit a contract's fee and end date, and assign staff; staff see the same pages read-only.

## Tech stack

- .NET 10, ASP.NET Core Web API (controllers + one Minimal API group)
- EF Core 10, SQL Server
- Dapper
- ASP.NET Core Identity (user store, password hashing, lockout), JWT bearer authentication
- FluentValidation
- API versioning (`/api/v1/...`)
- OpenAPI + Scalar
- React 19, TypeScript, Vite, React Router (`frontend/`); API types generated from the OpenAPI document
- xUnit, Testcontainers
- GitHub Actions

## Technical highlights

- Business logic tied to one database product → the Application project depends on an interface (`IOsgbDbContext`), not on SQL Server; project references keep the dependency direction.
- Errors in many shapes → one format: ProblemDetails (`application/problem+json`) through `IExceptionHandler`, with a clear status code policy: 400 invalid request, 401 not signed in, 403 role not allowed, 404 not found, 409 conflict with the current state, 422 business rule violation.
- An endpoint left open by mistake → every API endpoint requires a token by default and only login opts out; write endpoints also require the `Manager` role.
- Two users editing the same contract → optimistic concurrency with `rowversion`; an update based on an old version gets 409 instead of silently overwriting. The edit form keeps what was typed, shows the conflict and offers "Load latest version"; it never retries on its own.
- Duplicate tax numbers, even from two simultaneous requests → a unique index in the database; the second request gets 409.
- Over-fetching and large lists → DTO projections, and filtering, counting and paging done in the database.
- A ranking report that is awkward in LINQ → hand-written SQL with a CTE and `RANK()`, run through Dapper.
- Invalid data that bypasses the API → check constraints and foreign keys in the database; indexes for the queries in use.

## Getting started

Prerequisites: .NET 10 SDK; SQL Server Express or another SQL Server instance; Node.js 24 for the front end.

From the repository root:

```
dotnet tool restore
dotnet ef database update --project OsgbPlatform.Infrastructure --startup-project OsgbPlatform.Api
```

`database update` also adds sample data to empty tables. Some certificate dates are relative to that day, so the expiry report has entries; as time passes these certificates expire, and resetting the database renews them.

Set the token signing key and the demo users' passwords as user secrets; they are not stored in the repository. In PowerShell:

```
dotnet user-secrets set "Jwt:Key" ([guid]::NewGuid().ToString("N") + [guid]::NewGuid().ToString("N")) --project OsgbPlatform.Api
dotnet user-secrets set "DemoUsers:ManagerPassword" '<password>' --project OsgbPlatform.Api
dotnet user-secrets set "DemoUsers:StaffPassword" '<password>' --project OsgbPlatform.Api
```

The key must be at least 32 bytes. Passwords need at least 10 characters, with upper and lower case letters, a digit and a symbol.

```
dotnet run --project OsgbPlatform.Api --launch-profile http
```

In Development, the application creates `manager@osgb.example` and `staff@osgb.example` with these passwords at startup if they do not exist.

Then open `http://localhost:5083/scalar`, call `POST /api/v1/auth/login` and use the returned `accessToken` as the bearer token. Sample requests are in `OsgbPlatform.Api/OsgbPlatform.Api.http`; in Visual Studio, select the `dev` environment so that the login requests read the passwords from user secrets.

The default connection string is in `OsgbPlatform.Api/appsettings.Development.json` (`.\SQLEXPRESS`, Windows authentication). For another server, instead of editing that file, set the `ConnectionStrings__Osgb` environment variable or the `ConnectionStrings:Osgb` user secret.

### Front end

While the API runs with the `http` profile:

```
cd frontend
npm ci
npm run dev
```

Open `http://localhost:5173` and sign in with one of the demo users. The API accepts browser requests only from this address.

The API address is `VITE_API_URL`; for development it is in `frontend/.env.development`. A production build does not read that file: copy `.env.example` to `.env.local` once (not committed), then:

```
npm run build
npm run preview
```

After a change in the API's request or response shapes, regenerate the types while the API is running: `npm run gen:api`.

### Reset the database

```
dotnet ef database drop -f --project OsgbPlatform.Infrastructure --startup-project OsgbPlatform.Api
dotnet ef database update --project OsgbPlatform.Infrastructure --startup-project OsgbPlatform.Api
```

### Schema changes

```
dotnet ef migrations add <Name> --output-dir Data/Migrations --project OsgbPlatform.Infrastructure --startup-project OsgbPlatform.Api
dotnet ef database update --project OsgbPlatform.Infrastructure --startup-project OsgbPlatform.Api
```

Migrations are not applied at startup; `database update` applies them.

## Tests

```
dotnet test
```

Unit tests cover the certificate rules, request validation and the JWT settings. Integration tests, including login, token validation and role checks, call the API against a real SQL Server that runs in a container, so Docker must be running. They do not use the development database. Every push to `main` and every pull request runs the build and the tests on GitHub Actions.

## Project structure

Dependencies point inward: Api → Infrastructure → Application → Domain; Api also references Application directly.

```
OsgbPlatform.Domain/
  Entities/           Entities
  Enums/              Enums
  Rules/              Certificate rules
OsgbPlatform.Application/
  Auth/               User roles
  Data/               Database interface used by the services
  Dtos/               Request and response shapes
  Mapping/            Entity <-> DTO conversions
  Services/           Business logic and EF Core queries
  Reports/            Report interface
  Validators/         FluentValidation rules
  Exceptions/         Application-specific exceptions
OsgbPlatform.Infrastructure/
  Auth/               Users, login, JWT settings and tokens
  Data/               DbContext, table configurations, migrations, sample data
  Reports/            SQL reports (Dapper)
OsgbPlatform.Api/
  Controllers/        HTTP endpoints (controllers)
  Endpoints/          Minimal API endpoints (employees)
  ExceptionHandlers/  Turn exceptions into ProblemDetails responses
  Auth/               Demo users, OpenAPI security scheme
  OsgbPlatform.Api.http  Sample requests
OsgbPlatform.Tests/
  Unit/               Business rules and validators
  Integration/        API tests against SQL Server in a container
frontend/
  src/api/            API client and generated types
  src/auth/           Session, signed-in user, protected pages
  src/components/     Shared tables, form fields, badges
  src/pages/          Pages
.github/workflows/    CI: build and test, front end lint and build
docs/
  api-conventions.md  Errors, authentication, versioning, paging, concurrent updates, reports
```

## API

Every endpoint except login needs a token; `POST` and `PATCH` also need the `Manager` role.

| Resource | Methods | Path |
|---|---|---|
| Auth | POST | `/api/v1/auth/login` |
| | GET | `/api/v1/auth/me` |
| Customers | GET, POST | `/api/v1/customers` |
| | GET | `/api/v1/customers/{id}` |
| Employees | GET | `/api/v1/employees` |
| | GET | `/api/v1/employees/{id}` |
| Certificates | GET, POST | `/api/v1/employees/{employeeId}/certificates` |
| | GET, PATCH | `/api/v1/certificates/{id}` |
| Contracts | GET, POST | `/api/v1/customers/{customerId}/contracts` |
| | GET, PATCH | `/api/v1/contracts/{id}` |
| Assignments | POST | `/api/v1/contracts/{contractId}/assignments` |
| | GET | `/api/v1/assignments/{id}` |
| Reports | GET | `/api/v1/reports/expiring-certificates` |
| | GET | `/api/v1/reports/professional-workload` |

Status codes, authentication, paging and report rules: [docs/api-conventions.md](docs/api-conventions.md). The full endpoint list is in `/scalar` while the application runs.

## Roadmap

- [x] Clean Architecture (Domain, Application, Infrastructure, Api)
- [x] Business rules in the domain (certificate class vs. hazard class)
- [x] JWT authentication and roles
- [x] Unit and integration tests
- [ ] Structured logging and health checks
- [ ] Docker and docker-compose
- [x] CI with GitHub Actions
- [x] React + TypeScript front end
- [ ] Cloud deployment
