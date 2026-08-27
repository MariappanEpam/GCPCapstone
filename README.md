# Play Theatre booking MVP

Runnable vertical slice for ETSTCC-13002: published event browsing, fixed-seat availability, ten-minute booking holds, idempotent booking commands, confirmation, retrieval, and a role-bound staff occupancy view.

## Local development

Prerequisites: .NET SDK 9.0.316 and Node.js 22+. The default API store is an in-memory adapter so the slice runs without services. This is intentionally not production persistence: restart loses bookings and one API instance owns state. The `IBookingStore` boundary is the replacement point for the PostgreSQL/Npgsql adapter described in the architecture docs.

Run the API and web commands in separate terminal sessions.

```powershell
dotnet run --project .\src\Api\Api.csproj --urls http://localhost:5000
Push-Location .\src\Web
npm install
npm run dev
Pop-Location
```

Open `http://localhost:5173`. The API exposes OpenAPI JSON at `/openapi/v1.json` in Development, `/health`, and `/ready`. Staff occupancy is deliberately a boundary demonstration: local calls must send `X-Role: theatre-manager`; replace this with OIDC middleware before deployment.

To exercise the API, create a hold with `Idempotency-Key`, then confirm it. Confirmation is not payment: the payment provider adapter and verified webhook are intentionally deferred, so this MVP must not be treated as production-qualified.

Staff report endpoints are available in Development with `X-Role: theatre-manager`: `/api/staff/reports/bookings?groupBy=Date|Auditorium|Department`, `/api/staff/reports/utilization`, and `/api/staff/reports/cancellations`. Optional `from` and `to` ISO-8601 query parameters define the reporting period. The web app displays these reports in the staff panel.

## Verification

```powershell
dotnet test .\tests\Api.Tests\Api.Tests.csproj
Push-Location .\src\Web; npm run build; Pop-Location
```

## Decisions and remaining gaps

- PostgreSQL schema, EF Core/Npgsql adapter, migrations, and cross-instance locking are pending; the in-memory lock proves behavior only within one process.
- OIDC authentication, theatre tenancy, payment authorization/webhook verification, cancellation/refunds, audit sink, notifications, rate limits, and TLS deployment are interfaces or release work, not faked successes.
- Add concurrency integration tests against PostgreSQL, accessibility/browser E2E tests, load/SLO evidence, threat modeling, backup/restore drills, and CI/container deployment before any production qualification decision.
