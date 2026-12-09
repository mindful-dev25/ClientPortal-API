# ClientPortal-API

Backend for the OWD client portal: an ASP.NET Core Web API that serves orders, ASNs (advance ship notices), inventory, dashboards and widgets to warehouse clients.

> A refactoring is under way. See [docs/REFACTORING_PLAN.md](docs/REFACTORING_PLAN.md) for the findings, target architecture and phases.

## Tech stack

| | |
|---|---|
| Runtime | .NET 7 (out of support; the upgrade to .NET 10 LTS is Phase 2 of the plan) |
| Web | ASP.NET Core MVC controllers, JWT bearer authentication, Swagger (Swashbuckle) |
| Data | SQL Server: stored procedures through ADO.NET, and EF Core 7 for widget views and users |
| Integrations | OWD legacy XML API (order hold/void/line items, inventory SKU updates) |
| Telemetry | Application Insights |

## Repository layout

| Path | Contents |
|---|---|
| `Operations/v1` | HTTP controllers |
| `Services/v1` | Business and data-access services |
| `DTOs/v1` | Request/response contracts |
| `Schemas/v1` | Database and stored-procedure result shapes |
| `Data/v1` | EF Core `DataContext` |
| `Migrations/` | EF migrations (mostly stored-procedure scripts) |
| `SQL/v1` | Stored-procedure scripts |
| `Utility/v1` | Helpers (DB parameters, error responses, legacy Blowfish crypto) |
| `tests/ClientPortal.IntegrationTests` | Characterization tests for the HTTP contract |
| `docs/` | Refactoring plan |

## Getting started

### Prerequisites
- .NET SDK 7.0 or newer. A newer SDK can build the `net7.0` project; see [Running on a newer runtime](#running-on-a-newer-runtime).
- Access to an OWD SQL Server database, and the OWD XML API for order and inventory write operations.

### Configuration

Settings are **not** committed. Copy [`appsettings.Example.json`](appsettings.Example.json) to `appsettings.Development.json` (git-ignored) and fill it in, or use user secrets:

```powershell
dotnet user-secrets set "ConnectionStrings:OWDDB" "<connection string>"
```

| Key | Purpose |
|---|---|
| `ConnectionStrings:OWDDB` | SQL Server connection string |
| `JWT:Key` | HMAC-SHA256 signing key for access tokens (at least 32 characters) |
| `JWT:Issuer`, `JWT:Audience` | Token issuer and audience (not validated yet; see plan item S6) |
| `XMLAPI:HOST_URL` | Base URL of the OWD XML API |
| `XMLAPI:AuthKey` | Key used to derive the per-client XML API authorization |
| `XMLAPI:PinnedCertificateSha256` | Optional. SHA-256 thumbprint of the XML API host's certificate, accepted even if it is not publicly trusted. Leave unset when the certificate validates normally. |
| `RateLimiting:Auth:PermitLimit`, `RateLimiting:Auth:WindowSeconds` | Login/refresh attempts allowed per client IP per window (defaults 20 / 60). Over the limit: 429. |
| `MemCache:SlidingTTL`, `MemCache:AbsoluteTTL` | Cache lifetimes in seconds (defaults 60 / 3600) |
| `APPLICATIONINSIGHTS_CONNECTION_STRING` | Application Insights connection string (optional locally) |

In production, the pipeline downloads `appsettings.json` from Azure DevOps secure files.

### Run

```powershell
dotnet run --launch-profile http
```

Swagger UI is then at http://127.0.0.1:5000/swagger. Get a token from `POST /api/v1/auth` and use the **Authorize** button.

## Tests

```powershell
dotnet test tests/ClientPortal.IntegrationTests
```

The integration tests start the API in memory with `WebApplicationFactory`. Services that reach SQL Server or the XML API are replaced with fakes, and the user and refresh-token tables use the EF Core in-memory provider. **No database is needed.** They pin down the current HTTP contract: routes, authentication, client isolation, status codes, the error body shape and pagination headers. That way the refactoring can't change behaviour by accident.

- `Characterization/` tests describe how the API behaves and must stay green.
- `Security/` tests cover the Phase 1 fixes: client isolation, auth hardening (inactive users, rate limiting) and error-body sanitizing.
- `Unit/` tests cover small helpers without starting the API.

Testing the stored procedures themselves needs a SQL Server schema. That is planned for Phase 7 (database project and Testcontainers).

### Running on a newer runtime

The API targets `net7.0`. The test project sets `RollForward=Major`, so if only a newer runtime (8, 9 or 10) is installed, the tests run on it.

## CI/CD

[`.deployment/azure-pipelines.yml`](.deployment/azure-pipelines.yml):
- **Pull requests** to `main` or `master`: restore, build and run the tests.
- **Push to `master`**: the same checks, then publish to the server and restart the service. Deployment only runs if the tests pass.

For pull-request validation to block merges, add a **build validation** branch policy in Azure DevOps that uses this pipeline. A YAML `pr:` trigger alone is ignored for Azure Repos.
