# OSGB Platform

[![CI](https://github.com/BaranBoztas/osgb-platform/actions/workflows/ci.yml/badge.svg)](https://github.com/BaranBoztas/osgb-platform/actions/workflows/ci.yml)

A backend API for occupational health and safety (OHS) service companies in Turkey: it tracks client companies, staff and the validity of their certificates, service contracts, and assignments of staff to contracts.
It is a portfolio project built with ASP.NET Core and SQL Server; all data is synthetic.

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
- **Reports:** certificates that have expired or expire within N days; workload of each professional on active contracts, ranked.

## Tech stack

- .NET 10, ASP.NET Core Web API (controllers + one Minimal API group)
- EF Core 10, SQL Server
- Dapper
- FluentValidation
- API versioning (`/api/v1/...`)
- OpenAPI + Scalar
- xUnit, Testcontainers
- GitHub Actions

## Technical highlights

- Errors in many shapes → one format: ProblemDetails (`application/problem+json`) through `IExceptionHandler`, with a clear status code policy: 400 invalid request, 404 not found, 409 conflict with the current state, 422 business rule violation.
- Two users editing the same contract → optimistic concurrency with `rowversion`; an update based on an old version gets 409 instead of silently overwriting.
- Duplicate tax numbers, even from two simultaneous requests → a unique index in the database; the second request gets 409.
- Over-fetching and large lists → DTO projections, and filtering, counting and paging done in the database.
- A ranking report that is awkward in LINQ → hand-written SQL with a CTE and `RANK()`, run through Dapper.
- Invalid data that bypasses the API → check constraints and foreign keys in the database; indexes for the queries in use.

## Getting started

Prerequisites: .NET 10 SDK; SQL Server Express or another SQL Server instance.

From the repository root:

```
dotnet tool restore
dotnet ef database update --project OsgbPlatform.Api
dotnet run --project OsgbPlatform.Api --launch-profile http
```

Then open `http://localhost:5083/scalar` to explore and call the API. Sample requests are in `OsgbPlatform.Api/OsgbPlatform.Api.http`.

The default connection string is in `OsgbPlatform.Api/appsettings.Development.json` (`.\SQLEXPRESS`, Windows authentication). For another server, instead of editing that file, set the `ConnectionStrings__Osgb` environment variable (or use user secrets after `dotnet user-secrets init --project OsgbPlatform.Api`).

### Reset the database

```
dotnet ef database drop -f --project OsgbPlatform.Api
dotnet ef database update --project OsgbPlatform.Api
```

### Schema changes

```
dotnet ef migrations add <Name> --output-dir Data/Migrations --project OsgbPlatform.Api
dotnet ef database update --project OsgbPlatform.Api
```

Migrations are not applied at startup; `database update` applies them.

## Tests

```
dotnet test
```

Unit tests cover the certificate rules and request validation. Integration tests call the API against a real SQL Server that runs in a container, so Docker must be running. They do not use the development database. Every push to `main` and every pull request runs the build and the tests on GitHub Actions.

## Project structure

```
OsgbPlatform.Api/
  Controllers/        HTTP endpoints (controllers)
  Endpoints/          Minimal API endpoints (employees)
  Data/               DbContext, table configurations, migrations, sample data
  Models/             Entities and enums
  Dtos/               Request and response shapes
  Mapping/            Entity <-> DTO conversions
  Services/           Business logic and EF Core queries
  Reports/            SQL reports (Dapper)
  Validators/         FluentValidation rules
  Exceptions/         Application-specific exceptions
  ExceptionHandlers/  Turn exceptions into ProblemDetails responses
  OsgbPlatform.Api.http  Sample requests
OsgbPlatform.Tests/
  Unit/               Business rules and validators
  Integration/        API tests against SQL Server in a container
.github/workflows/    CI: build and test
docs/
  api-conventions.md  Errors, versioning, paging, concurrent updates, reports
```

## API

| Resource | Methods | Path |
|---|---|---|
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

Status codes, paging and report rules: [docs/api-conventions.md](docs/api-conventions.md). The full endpoint list is in `/scalar` while the application runs.

## Roadmap

- [ ] Clean Architecture (Domain, Application, Infrastructure, Api)
- [ ] Business rules in the domain (certificate class vs. hazard class)
- [ ] JWT authentication and roles
- [x] Unit and integration tests
- [ ] Structured logging and health checks
- [ ] Docker and docker-compose
- [x] CI with GitHub Actions
- [ ] React + TypeScript front end
- [ ] Cloud deployment
