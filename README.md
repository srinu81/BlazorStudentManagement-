# College / School Management System

A management system for Indian colleges/schools built with **.NET 10**, **Clean
Architecture**, **CQRS (MediatR)**, **EF Core + SQL Server**, a **Blazor WebAssembly**
front-end, and **Docker Compose**.

## Modules

- **Auth** — ASP.NET Core Identity + JWT, roles **Admin** / **Staff**
- **Courses / Students / Enrollment**
- **Fees** — categories, course fee structures, per-student assignments, partial payments,
  **derived dues** (never stored), receipts, waivers
- **Attendance** — per-student + roster bulk marking, attendance %
- **Employees** — CRUD with employee types
- **Documents** — upload/download for students & employees (files on a volume, metadata in SQL)
- **Notifications** — interchangeable Email / SMS / WhatsApp channels with an audit log

## Architecture

```
src/
  Core/
    CollegeManagement.Domain          entities, enums, value objects, abstractions (no deps)
    CollegeManagement.Application      CQRS commands/queries, validators, pipeline behaviours
  Infrastructure/
    CollegeManagement.Infrastructure   EF Core, Identity, JWT, file storage, notifications
  Presentation/
    CollegeManagement.Api              ASP.NET Core Web API (controllers -> MediatR)
    CollegeManagement.Blazor           Blazor WebAssembly SPA
shared/
  CollegeManagement.Contracts          DTOs shared by API and Blazor
tests/                                 Domain / Application / Api integration tests
```

Dependencies point inward: `Api/Blazor -> Application -> Domain`, `Infrastructure -> Application`.
Cross-cutting: auditable + soft-delete base entities, filtered unique indexes, and
validation/logging/exception MediatR behaviours with RFC7807 problem-details responses.

## Running

### Option A — Docker Compose (full stack)

```bash
docker compose up --build
```

Brings up SQL Server, the API (`http://localhost:8080`, Swagger at `/swagger`) and the
Blazor client (`http://localhost:8081`). Migrations apply and seed data is created on startup.

### Option B — Local dev

```bash
# 1. SQL Server (via Docker)
docker compose up -d sqlserver

# 2. API  (http://localhost:5298, Swagger at /swagger)
dotnet run --project src/Presentation/CollegeManagement.Api

# 3. Blazor client (http://localhost:5056) — in a second terminal
dotnet run --project src/Presentation/CollegeManagement.Blazor --launch-profile http
```

### Default admin (seeded)

```
email:    admin@college.local
password: Admin@12345
```

Override via the `Seed:AdminEmail` / `Seed:AdminPassword` config. The dev JWT secret and SA
password in `appsettings.json` / `docker-compose.yml` are placeholders — change them for any
real deployment.

## Tests

```bash
dotnet test
```

- **Domain.Tests** — entity invariants
- **Application.Tests** — fee status/partial-payment logic and attendance (EF Core in-memory)
- **Api.IntegrationTests** — boots the real API pipeline (in-memory DB) for auth/validation

## Browser walkthrough (optional)

A Playwright script logs in and screenshots each module:

```bash
cd tools/e2e
npm install && npx playwright install chromium
# with the API (5298) and Blazor (5056) running:
node walkthrough.mjs        # screenshots saved to tools/e2e/screenshots/
```

## Notes / not yet done

- Notification channels currently use a logging stub for all three; wiring a real
  SMTP/Twilio/WhatsApp provider is a single DI registration in `Infrastructure`.
- Photo-upload fields exist on Student/Employee but are not surfaced in the UI yet.
