# ClientPortal-API

Backend for the OWD client portal: an ASP.NET Core Web API that serves orders, ASNs (advance ship notices), inventory, dashboards and widgets to warehouse clients.

> A refactoring is under way. See [docs/REFACTORING_PLAN.md](docs/REFACTORING_PLAN.md) for the findings, target architecture and phases.

## Tech stack

| | |
|---|---|
| Runtime | .NET 10 (LTS, supported until November 2028). The SDK version is pinned in `global.json`. |
| Web | ASP.NET Core MVC controllers, JWT bearer authentication, Swagger (Swashbuckle) |
| Data | SQL Server: stored procedures through ADO.NET, and EF Core 10 for widget views and users |
| Integrations | OWD legacy XML API (order hold/void/line items, inventory SKU updates) |
| Telemetry | Azure Monitor OpenTelemetry distro, sending to Application Insights |

## Repository layout

The solution is moving to Clean Architecture (plan §5). Dependencies point inwards only, which `tests/ClientPortal.ArchitectureTests` enforces:

```
Api  ──►  Infrastructure  ──►  Application  ──►  Domain
 └──────────────────────────────►┘
```

| Path | Contents |
|---|---|
| `src/ClientPortal.Domain` | Entities, value objects and enums. Depends on nothing. Empty until features move in (Phase 4). |
| `src/ClientPortal.Application` | Use cases and the contracts they need. `Common/` holds the shared building blocks: exceptions that map to HTTP statuses, `ICurrentUser`, paging (`PageRequest`, `PagedResult<T>`, `SortWhitelist`) and `ICacheService`. |
| `src/ClientPortal.Infrastructure` | SQL Server and the XML API. `Sql/` runs stored procedures (`IStoredProcedureExecutor`, `SqlParameters`), `LegacyXmlApi/` is the one XML API client (with resilience), `Caching/` implements `ICacheService` on HybridCache, `Options/` holds the validated settings, `Repositories/` implements the feature repositories, `Persistence/` holds the read-only EF context over the widget views. |
| `src/ClientPortal.Api` | The web host. `Program.cs` only composes the layers; `Extensions/` registers services and the pipeline, `Common/` holds the exception handler, current user and pagination filter, `Controllers/` holds the migrated (thin) controllers. |
| `src/ClientPortal.Api/Operations/v1`, `Services/v1`, `DTOs/v1`, `Schemas/v1`, `Data/v1`, `Mappings/v1`, `Utility/v1` | The v1 code, still in its original shape (namespace `ClientPortal_API`). It moves into the layers feature by feature in Phase 4 (facilities, ship methods, widgets and dashboards so far); `AddLegacyFeatures` registers what is left. |
| `src/ClientPortal.Api/Migrations` | EF migrations (mostly stored-procedure scripts) |
| `SQL/v1` | Stored-procedure scripts |
| `tests/` | See [Tests](#tests) |
| `docs/` | Refactoring plan |

The API assembly is still called `ClientPortal-API.dll`, because the server's systemd unit runs that file.

## Getting started

### Prerequisites
- .NET SDK 10.0.100 or a later 10.0 feature band (see `global.json`).
- Access to an OWD SQL Server database, and the OWD XML API for order and inventory write operations.

### Configuration

Settings are **not** committed. Copy [`src/ClientPortal.Api/appsettings.Example.json`](src/ClientPortal.Api/appsettings.Example.json) to `appsettings.Development.json` in the same folder (git-ignored) and fill it in, or use user secrets:

```powershell
dotnet user-secrets set "ConnectionStrings:OWDDB" "<connection string>" --project src/ClientPortal.Api
```

The connection string, `JWT:Key`, `XMLAPI:HOST_URL`, `XMLAPI:AuthKey` and the cache lifetimes are **checked when the app starts**. If one is missing or invalid, the app stops with a message naming the key, instead of failing on the first request.

| Key | Purpose |
|---|---|
| `ConnectionStrings:OWDDB` | SQL Server connection string |
| `JWT:Key` | HMAC-SHA256 signing key for access tokens (at least 32 characters) |
| `JWT:Issuer`, `JWT:Audience` | Token issuer and audience (not validated yet; see plan item S6) |
| `XMLAPI:HOST_URL` | Base URL of the OWD XML API |
| `XMLAPI:AuthKey` | Key used to derive the per-client XML API authorization |
| `XMLAPI:TimeoutSeconds` | Optional. Per-request timeout of the shared XML API client (default 60). The v1 XML services still use their own 60 s / 30 s timeouts. |
| `XMLAPI:PinnedCertificateSha256` | Optional. SHA-256 thumbprint of the XML API host's certificate, accepted even if it is not publicly trusted. Leave unset when the certificate validates normally. |
| `RateLimiting:Auth:PermitLimit`, `RateLimiting:Auth:WindowSeconds` | Login/refresh attempts allowed per client IP per window (defaults 20 / 60). Over the limit: 429. |
| `MemCache:SlidingTTL`, `MemCache:AbsoluteTTL` | Cache lifetimes in seconds (defaults 60 / 3600). The new cache (HybridCache) has no sliding expiration and uses `AbsoluteTTL` only. |
| `APPLICATIONINSIGHTS_CONNECTION_STRING` | Application Insights connection string. Leave empty to turn telemetry off (the usual local setup). |
| `Logging:OpenTelemetry:LogLevel:Default` | Optional. Lowest log level sent to Application Insights. Defaults to `Warning`, as with the old SDK. |
| `PublicPathBase` | Prefix the reverse proxy adds in front of the API's routes, used for Swagger's URLs. `/api` in `appsettings.Production.json`; empty locally. |

In production, the pipeline downloads `appsettings.json` from Azure DevOps secure files.

### Run

```powershell
dotnet run --project src/ClientPortal.Api --launch-profile http
```

Swagger UI is then at http://127.0.0.1:5000/swagger. Get a token from `POST /api/v1/auth` and use the **Authorize** button.

## Tests

```powershell
dotnet test ClientPortal-API.sln
```

No database or XML API is needed for any of them.

| Project | What it covers |
|---|---|
| `tests/ClientPortal.IntegrationTests` | Starts the API in memory with `WebApplicationFactory`. Services that reach SQL Server or the XML API are replaced with fakes, and the user and refresh-token tables use the EF Core in-memory provider. They pin down the HTTP contract: routes, authentication, client isolation, status codes, the error body shape and pagination headers, so the refactoring can't change behaviour by accident. `Characterization/` describes how the API behaves and must stay green; `Security/` covers the Phase 1 fixes. |
| `tests/ClientPortal.UnitTests` | The building blocks without starting the API: paging and sort validation, SQL parameters and error outputs, the XML request envelope (byte-for-byte equal to the v1 services) and response handling, the cache, options validation, the exception handler, current user and pagination filter. `Legacy/` covers the Phase 1 helpers; `Mapping/MappingEquivalenceTests` checks the schema-to-DTO mappings against AutoMapper, which the API used before Phase 2. |
| `tests/ClientPortal.ArchitectureTests` | The dependency rule between the layers, namespace conventions, migrated controllers depending only on Application, and internal repositories. |

Testing the stored procedures themselves needs a SQL Server schema. That is planned for Phase 7 (database project and Testcontainers).

### Health checks

- `GET /health`: the process is up. No checks, no token.
- `GET /health/ready`: SQL Server and the XML API are reachable. Returns `503` if either is not. No token.

## CI/CD

[`.deployment/azure-pipelines.yml`](.deployment/azure-pipelines.yml):
- **Pull requests** to `main` or `master`: restore, build and run the tests.
- **Push to `master`**: the same checks, then publish to the server and restart the service. Deployment only runs if the tests pass.
- Both stages install the SDK from `global.json` with the `UseDotNet` task. The service itself runs on the server's system-wide runtime, so **the ASP.NET Core 10 runtime must be installed on the server**; the deploy stage checks for it and stops before touching the deployed files if it is missing.

For pull-request validation to block merges, add a **build validation** branch policy in Azure DevOps that uses this pipeline. A YAML `pr:` trigger alone is ignored for Azure Repos.
