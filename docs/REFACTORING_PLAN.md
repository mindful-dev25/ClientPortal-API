# ClientPortal-API — Refactoring Plan

_Status: proposal · Prepared 2026-12-09 · Scope: the whole `ClientPortal-API` repository_

---

## 1. What this project is

ClientPortal-API is the backend for the OWD client portal. It is an ASP.NET Core **.NET 7** Web API. Warehouse clients use it to view and manage their **orders, ASNs (advance ship notices), inventory, dashboards and widgets**.

| Area | Contents |
|---|---|
| `Program.cs` | Composition root: DI, JWT bearer auth, Swagger, EF Core, MemoryCache, App Insights |
| `Operations/v1` | 11 MVC controllers (~4,400 lines), about 40 endpoints |
| `Services/v1` | Business/data services (~3,300 lines): EF queries for widgets, raw ADO.NET stored-procedure calls for everything else, an HTTP client for the legacy **OWD XML API** |
| `Schemas/v1` | DB/JSON shapes (entities, stored-proc JSON results) |
| `DTOs/v1` | API request/response contracts, held as nested classes (`GridDTO.GetOrder`, `AsnDTO.UpdateAsn`, …) |
| `Data/v1/DataContext.cs` | EF Core context, mostly keyless **views** for widgets, plus `owd_users` and refresh tokens |
| `Migrations/` | 73 EF migrations, most of them `CREATE OR ALTER PROCEDURE` scripts. EF is being used to deploy stored procedures. |
| `SQL/v1/Procedures` | 7 stored procedures as plain `.sql` files (a second, partial source of truth) |
| `Utility/v1` | DB parameter helpers, error-response builder, cache-key "clear" via reflection, Blowfish crypto port (used to build the legacy XML API auth key) |
| `.deployment/azure-pipelines.yml` | Builds on the self-hosted agent and publishes straight to `/var/www` on every push to `master`. No tests, no PR validation. |

**How a request flows today:** Controller → reads `client_id` claim → (sometimes) checks ownership → Service → opens its own `SqlConnection` → stored proc that returns JSON in a `DataTable` → concatenated with a `StringBuilder` → `JsonSerializer` → AutoMapper → DTO. Errors go through ~158 hand-written `ErrorResponse` blocks.

There are **no tests**, the README is empty, and the git history is a single "Initial commit".

---

## 2. Findings

### 2.1 Security issues (fix first, before restructuring)

| # | Issue | Where |
|---|---|---|
| S1 | **Passwords are compared in plain text.** `owd_users.password` is matched with `Equals`, so passwords are stored unhashed. | `Services/v1/Auth/UserService.cs` `IsValidUser` |
| S2 | **Missing tenant (client) isolation, i.e. IDOR.** The ownership check is **commented out** in the Orders and ASN grids. There is no ownership check on `GET /orders/{id}`, `unpost`, `unhold`, `hold`, `void`, `DeactivateInventoryById`, `DeleteAsnItems`, `BulkImportAsnItems`, or on `UpdateInventorySku` (beyond the legacy key). `PUT /orders/{id}/line-items` returns whichever order the request **body** names, unchecked. Any logged-in client can read or change another client's data. | `OrdersGridOperations.cs:50-53`, `AsnGridOperations.cs:39-42`, `OrderOperations.cs`, `InventoryOperations.cs`, `AsnOperations.cs:1006-1045` |
| S3 | **TLS certificate validation is disabled** (`DangerousAcceptAnyServerCertificateValidator`) on calls to the XML API, which carry client auth codes. | `XMLOrderService.cs:24`, `XMLInventoryService.cs:20` |
| S4 | **`UseDeveloperExceptionPage()` runs in every environment**, and every error response echoes `ex.Message` / `InnerException.Message` (SQL errors included) to the caller. | `Program.cs`, all controllers |
| S5 | **Legacy API credential is inside the JWT.** `wms_api_key` is a claim, and JWT payloads are only base64, not encrypted. Anyone holding a token can also call the XML API directly. Hold and void also accept an `AuthCode` from the request body. | `JWTService.cs`, `OrderOperations.cs` |
| S6 | **Refresh tokens never expire**, are stored in plain text, and old ones are not revoked on login. JWT issuer and audience are not validated. Access tokens live for 6 hours. | `JWTService.cs`, `UserRefreshTokens.cs`, `Program.cs` |
| S7 | `unhold` takes the `creator` (audit user) from the **route** (`/{orderId}/{creator}/unhold`), so callers can spoof the audit trail. | `OrderOperations.cs:210` |
| S8 | No rate limiting on `/auth`, so passwords can be brute-forced. | `AuthOperations.cs` |
| S9 | **Inactive users can log in.** `IsValidUser` never checks `owd_users.is_active`. _(Found while writing the Phase 0 tests.)_ | `UserService.cs` |

### 2.2 Correctness bugs found while reading

| # | Bug | Where |
|---|---|---|
| B1 | `cacheKey.Contains(x) != null` is always `true`, so **every ASN write clears the entire cache** for all clients. It also reads private `MemoryCache` fields (`_coherentState`) by reflection, which breaks on runtime upgrades. | `Utility/v1/CacheUtility.cs` |
| B2 | `DeclaredValue` (decimal) is sent as `SqlDbType.Int`, so the value is truncated. | `OrderService.UpdateOrder` |
| B3 | Query parameter `isValid` is bound to the `IsVoid` property. | `GetOrderSearchParameters.cs` |
| B4 | The manual content-type check rejects `application/json; charset=utf-8`. | All POST/PUT actions |
| B5 | `GetAsn` returns an empty DTO when the ASN is missing, and its `ClientFKey` is 0, so the caller gets **401 instead of 404**. Same pattern for inventory. | `AsnService.GetAsnById`, `AsnOperations.GetAsn` |
| B6 | 13 × `throw ex;` discard the stack trace. | Services |
| B7 | A new `HttpClient` is created per scoped service, which risks socket exhaustion under load. | XML services |
| B8 | `20230309065337_GetInventoryStoredProcedure` contains invalid SQL (missing commas). The migration history is not a reliable source of truth for the database. | `Migrations/` |
| B9 | "Not found" is detected with `ex.Message.Contains("not found")`. This is brittle and turns unrelated errors into 404s. | All controllers |

### 2.3 Structural problems (why the code is hard to reuse)

1. **Massive duplication.** Each action repeats the same content-type check, claim lookup, ownership check and three `catch` blocks of about 30 lines each. The controllers are ~70% boilerplate. `ResponseUtility` exists but only a few actions use it.
2. **No data-access abstraction.** 20 places hand-roll `SqlConnection` → `SqlCommand` → `DataTable` → `StringBuilder` → JSON. Each also repeats the same 6 output parameters (`@O_ErrorMessage`, …) and reads `_config["ConnectionStrings:OWDDB"]` directly.
3. **Caching is copy-pasted.** Every widget and dashboard method repeats the same TryGet/Set code and reparses TTL config in its constructor. Invalidation is broken (B1).
4. **Configuration uses magic strings** (`_config["JWT:Key"]`, `"XMLAPI:HOST_URL"`, `"MemCache:SlidingTTL"`). There is no options validation, so a missing key fails at request time instead of at startup.
5. **Dead or inconsistent code.** `AuthService`/`IAuthService` are obsolete and unused. `ServiceResponse<T>` is unused. `JWTService`/`UserService` are registered as concrete types, so their interfaces are ignored. A namespace is nested twice (`Operations.v1.ClientPortal_API.Operations.v1`). `Inventory/XMLService/IXMLOrderService.cs` actually declares `IXmlInventoryService`.
6. **Naming and layout.** "Operations" means controllers and "Schemas" means entities. DTOs are nested classes used as namespaces. `v1` sits in every namespace instead of using API versioning. Entities have snake_case C# properties (`client_fkey`).
7. **Inconsistent API surface.** Routes use both `api/v1/...` and `api/client-portal/v1/...`. There is a verb route (`getshippingmethods`). `client_id` is passed in the URL even though it is already in the token.
8. **Database code is split three ways:** EF migrations, `SQL/` files, and the live database.
9. **Unsupported platform.** .NET 7 reached end of support in May 2024. .NET 8 LTS ended November 2026. AutoMapper v15+ needs a commercial licence. The classic App Insights SDK is being replaced by OpenTelemetry.
10. **No safety net.** There are no tests, and CI deploys straight to production on push.

---

## 3. Target architecture

A pragmatic **layered / Clean Architecture**, organised **by feature (vertical slices)** inside each layer. Most business rules live in stored procedures, so the Domain layer stays thin. The reuse comes mainly from shared building blocks in Application and Infrastructure.

```
ClientPortal.sln
├── Directory.Build.props          # net10.0, nullable, analyzers, TreatWarningsAsErrors (phased)
├── Directory.Packages.props       # central package versions
├── .editorconfig
├── src/
│   ├── ClientPortal.Api/                  # HTTP only — thin controllers
│   │   ├── Controllers/{Orders,Asns,Inventory,Widgets,Dashboard,Auth,Facilities,ShipMethods}Controller.cs
│   │   ├── Infrastructure/                # exception handler, ProblemDetails mapping, CurrentUser, auth policies
│   │   ├── Extensions/                    # AddApi(), AddSwagger(), AddJwtAuth(), …
│   │   └── Program.cs                     # ~40 lines: builder.AddApplication().AddInfrastructure().AddApi()
│   ├── ClientPortal.Application/          # use cases, contracts, interfaces — no SQL, no HTTP
│   │   ├── Common/                        # PagedResult, ICurrentUser, exceptions, ICacheService, validation
│   │   ├── Orders/  (IOrderService, OrderService, DTOs, Validators, Mapper)
│   │   ├── Asns/  Inventory/  Widgets/  Dashboard/  Auth/  Facilities/  ShipMethods/
│   │   └── DependencyInjection.cs
│   ├── ClientPortal.Domain/               # entities, enums (OrderStatus, AsnStatus), domain exceptions
│   └── ClientPortal.Infrastructure/
│       ├── Persistence/                   # DataContext, EF configurations (IEntityTypeConfiguration), views
│       ├── Sql/                           # ISqlConnectionFactory, StoredProcedureExecutor, SpResult/error contract
│       ├── Repositories/                  # IOrderRepository → stored-proc implementation, per feature
│       ├── LegacyXmlApi/                  # OwdXmlApiClient (typed HttpClient), request builders, response parser
│       ├── Caching/                       # HybridCache-backed ICacheService with per-client tags
│       ├── Security/                      # JwtTokenService, PasswordHasher, Blowfish (legacy key derivation)
│       ├── Options/                       # JwtOptions, XmlApiOptions, CacheOptions (+ validation)
│       └── DependencyInjection.cs
├── db/
│   └── ClientPortal.Database/             # SQL project (or DbUp scripts) — single source of truth for procs & views
└── tests/
    ├── ClientPortal.UnitTests/            # services, validators, mappers, XML builders, auth policies
    ├── ClientPortal.IntegrationTests/     # WebApplicationFactory + Testcontainers SQL Server
    └── ClientPortal.ArchitectureTests/    # NetArchTest: Api ↛ Infrastructure internals, Application ↛ SqlClient
```

**Dependency rule:** `Api → Application ← Infrastructure`, and `Domain` has no dependencies. Controllers depend only on Application interfaces.

### 3.1 Reusable building blocks (this replaces most of the current code)

| Building block | Replaces | Sketch |
|---|---|---|
| **Global exception handler** (`IExceptionHandler` + RFC 9457 ProblemDetails) | ~158 `ErrorResponse` blocks, `ResponseUtility`, `ex.Message.Contains("not found")` | Typed exceptions → status: `NotFoundException` 404, `ForbiddenException` 403, `ValidationException` 400, `ConflictException` 409, `ExternalServiceException` 502. Internal messages are logged, never returned. |
| **`ICurrentUser`** | 40+ copies of `User.Claims.Where(c => c.Type == "client_id")…` | `int ClientId`, `string Username`, `bool IsAdmin`, with claim names held in one `ClaimNames` class |
| **Tenant authorization** | Ad-hoc, partly commented-out checks | Services always take `clientId` from `ICurrentUser`. Repositories pass `@clientId` to every proc so the **database filters by tenant** (defence in depth). A `ClientAccess` policy covers routes that still carry `client_id`. Explicit admin rule if `client_id = 0` is meant as "all clients". |
| **`IStoredProcedureExecutor`** (on Dapper or thin ADO.NET) | 20 hand-rolled `SqlConnection` blocks, `DbUtility`, the duplicated `@O_Error*` parameters | `QueryJsonAsync<T>(proc, params, ct)`, `ExecuteAsync(proc, params, ct)`, `ExecuteWithResultAsync<T>(…)`. It adds the standard error outputs, throws a typed `StoredProcedureException`, and uses `ISqlConnectionFactory`. |
| **Grid query pipeline** | 3 near-identical grid services + controllers | `GridQuery<TFilter>` base, a reusable `PagedResult<T>`, a `X-Pagination` header filter, and a whitelist sort validator (keep the existing whitelist idea) |
| **`ICacheService`** on .NET `HybridCache` | Copy-pasted TryGet/Set, reflection-based `CacheUtility` | `GetOrCreateAsync(key, factory, tags: [$"client:{id}:asn"])` and `RemoveByTagAsync`. TTLs come from `CacheOptions`. |
| **`OwdXmlApiClient`** typed `HttpClient` | Two copies of the XML service with duplicated request/response code | `AddHttpClient<…>()` + `AddStandardResilienceHandler()` (retry, timeout, circuit breaker). One envelope builder (`OWD_API_REQUEST`) and one response parser that throws `ExternalServiceException`. The auth key is derived **server-side**. |
| **Options pattern** | `_config["…"]` magic strings | `services.AddOptions<JwtOptions>().BindConfiguration("Jwt").ValidateDataAnnotations().ValidateOnStart()` |
| **Request validation** | `SuppressModelStateInvalidFilter` + manual checks | Automatic 400 ProblemDetails via `[ApiController]` (or FluentValidation), and `[Consumes("application/json")]` |
| **Mapping** | AutoMapper (v15+ is commercial) | **Mapperly** (source-generated, compile-time checked) or hand-written `ToDto()` extensions |

### 3.2 Coding conventions to adopt

- File-scoped namespaces, one type per file, `sealed` by default, and `record` types for DTOs.
- PascalCase C# members. Map DB columns with `[Column]` / EF configuration and JSON names with `[JsonPropertyName]`.
- Real namespaces instead of nested "namespace classes" (`GridDTO.GetOrder` → `ClientPortal.Application.Orders.OrderGridItem`).
- `Async` suffix, with `CancellationToken` passed from controller to database.
- Structured logging templates (`_log.LogInformation("Getting order {OrderId}", id)`), no string interpolation, no PII.
- Nullable warnings fixed and enforced. Analyzers (`Microsoft.CodeAnalysis.NetAnalyzers`, optionally SonarAnalyzer). `dotnet format` runs in CI.
- XML doc comments on public Application interfaces and controllers (Swagger already consumes them).

---

## 4. Phased roadmap

Each phase is a set of small, reviewable PRs. The service keeps running and the frontend keeps working throughout (strangler approach). Nothing breaks the public contract until Phase 6, and only behind a new API version.

### Phase 0 — Safety net & housekeeping · _S_ · **done except branch policy**
- [ ] Protect the deploy branch: add an Azure DevOps **build validation** policy that uses the pipeline, so a failing build blocks the merge. _(Repository setting; needs an admin.)_
- [x] Pipeline: a **Validate** stage (restore, build, test, publish results) runs on PRs and pushes. **Deploy** runs only on `master` after Validate passes, and publishes the API project only. Which branch deploys is unchanged (`master`).
- [x] Junk removed: `__azurite_db_table__.json` (tracked) and `.DS_Store` deleted and git-ignored. `*.csproj.user` was already ignored. README written (setup, config keys, run, test, CI). `appsettings.Example.json` template added.
- [x] `tests/ClientPortal.IntegrationTests` with `WebApplicationFactory`. SQL- and XML-backed services are faked (NSubstitute), and users and refresh tokens use the EF in-memory provider, so **no database is needed**. It covers the route table, token required on every endpoint, client isolation where it exists, status codes, the error body, pagination headers, and login/refresh. `KnownIssues/` held skipped tests for S2, S4, S7, S9, B3, B4, B5 and B9; Phase 1 turned them into passing tests under `Security/` and `Characterization/` and removed the folder.
- [x] `.editorconfig`, `Directory.Build.props`, `Directory.Packages.props` (central package versions, no version changes). Dockerfile and `.dockerignore` updated to match.
- [ ] _Moved to Phase 7:_ database-backed tests (Testcontainers SQL Server), which need the procedure/view schema in source control first.

### Phase 1 — Critical security & bug fixes (in place, before moving files) · _M_ · **done, pending a green CI run**
Decisions taken: **no `client_id = 0` exception** (every endpoint serves only the caller's own client; §6 question 3 is closed), and a **fractional `declaredValue` is rejected with 400** instead of changing the procedure. Cross-client access stays **401**, as the existing checks returned; missing resources are **404**.

- [x] **S2** Ownership checks via `ClaimsPrincipalExtensions.EnsureBelongsToClient` on the order and ASN grids (strict, no `client_id 0`), `GET /orders/{id}`, `unpost`, `unhold`, `PUT /orders/{id}`, line-items (the order named in the **body** is checked before the XML call), inventory get/deactivate, and every ASN action including `delete-items` and `bulk-import-asn-items`. _Also found and fixed:_ ASN item update/delete took the item id without checking it belonged to the ASN in the route, so an item of another client's ASN could be changed through one's own ASN. The item must now be on that ASN (404 otherwise). `hold`, `void` and `sku-update` are already scoped by the XML API (token client id plus per-order auth code) and are unchanged until S5. Tests: `Security/ClientIsolationTests.cs`.
- [x] **S3** XML API clients come from `IHttpClientFactory` (`Utility/v1/XmlApiHttpClient.cs`, also fixes **B7**). Certificates are validated normally. If the host uses a certificate that is not publicly trusted, set `XMLAPI:PinnedCertificateSha256` to accept that one certificate. **Check before deploying** that the XML API host's certificate validates from the server, or set the pin.
- [x] **S4** Developer exception page only in Development; elsewhere `UseExceptionHandler` returns the standard error body with a trace id. `ServerErrorSanitizingFilter` replaces the exception text in every 5xx error body with a generic message and trace id (4xx messages are unchanged). Exceptions are still logged in full.
- [x] **S7** `unhold` records the username from the token. The `{creator}` route segment is still accepted, so the frontend keeps working, but ignored; drop it in v2.
- [x] **S8** Built-in rate limiter on `/auth` and `/refresh`: `RateLimiting:Auth:PermitLimit` (default 20) per `RateLimiting:Auth:WindowSeconds` (default 60) per client IP, 429 when exceeded. The client IP comes from the forwarded-headers middleware, so it is only right if nginx's address is trusted there (it is when nginx runs on the same host).
- [x] **S9** Inactive users cannot log in, and refresh is refused once a user is removed or deactivated. A malformed access token on refresh is now 401 instead of 500.
- [x] **B1** `CacheUtility` (reflection, cleared everything) replaced by `Utility/v1/CacheInvalidation.cs`: an ASN write drops that client's ASN grid pages (change-token region), ASN widget and dashboards only.
- [x] **B2** Fractional `declaredValue` returns 400 (`UpdateOrder.Validate`). Validation failures on `PUT /orders/{id}` are 400 instead of 500.
- [x] **B3** The void filter binds from `isVoid`; `isValid` is still accepted as a deprecated alias.
- [x] **B4** `RequestValidation.IsJsonContentType` accepts parameters such as `; charset=utf-8`.
- [x] **B5** Missing ASN, inventory or order is 404 (checked before ownership).
- [x] **B6** All 13 `throw ex;` are now `throw;`.
- [x] **B9** Services throw `NotFoundException` (via `KnownErrors`) for "does not exist / not found" from procedures and the XML API; controllers map the exception type to 404, not the message text.
- [ ] Plan **S1 / S5 / S6**, which need decisions (see §6) and are delivered in Phase 5.

### Phase 2 — Platform upgrade · _S–M_ · **done, pending a green CI run and the server runtime install**
- [x] .NET 7 → **.NET 10 (LTS)** for the API and tests; SDK pinned in `global.json`. Packages: EF Core 10.0.16, JwtBearer 10.0.16, Mvc.Testing 10.0.16, NSubstitute 5.3. Swashbuckle 6.4 → **9.0.6**, which keeps the Microsoft.OpenApi 1.x model (10.x moves to OpenApi 2.x; do it with Phase 6). The unused `Microsoft.AspNetCore.OpenApi` package is removed. Docker: `aspnet:10.0`, non-root, port 8080.
  - Pipeline: both stages install the SDK with `UseDotNet@2` from `global.json`. The deploy stage first checks that the server has the **ASP.NET Core 10 runtime** and stops if not (the service runs on the system-wide runtime). **Install it on the server before the first deploy.**
  - Microsoft.IdentityModel 8 rejects HMAC keys shorter than 256 bits, so `JWT:Key` is checked at startup (at least 32 bytes). **Check the production key length before deploying.**
- [x] AutoMapper 12 had three unfixed high-severity advisories (fixed only in the commercial v15+), so it is **replaced by explicit mapping methods** (`Mappings/v1/SchemaMappings.cs`) rather than Mapperly: only 19 of the 36 configured maps were used, two needed conversions (`int` → `bool`, `string` → `int`), and AutoMapper's null-list-to-empty-list rule had to be kept. `Unit/MappingEquivalenceTests` runs AutoMapper (test project only) beside the new methods and requires identical JSON. The unused maps and the identity maps for facilities and ship methods were dropped.
- [x] Classic Application Insights SDK → **Azure Monitor OpenTelemetry distro** (`Azure.Monitor.OpenTelemetry.AspNetCore`), on only when `APPLICATIONINSIGHTS_CONNECTION_STRING` is set. Logs sent to Application Insights stay at Warning and above, as with the old logger, unless `Logging:OpenTelemetry:LogLevel:Default` says otherwise. **Watch ingestion and sampling for a week after deploy**: the distro's defaults differ from the old SDK's adaptive sampling.
- [x] `/health` (liveness) and `/health/ready` (SQL via `AddDbContextCheck`, XML API reachability via `XmlApiHealthCheck`), both anonymous, with no details in the body.
- [x] Environment-based `/api` Swagger workaround replaced by the `PublicPathBase` setting (`/api` in the new `appsettings.Production.json`). **Not `UsePathBase`**, as first planned: every route already starts with `/api`, so `UsePathBase("/api")` would strip it from every request and 404 the whole API. If the server's `ASPNETCORE_ENVIRONMENT` is not `Production`, set `PublicPathBase` in the deployed `appsettings.json` instead.
- _Found:_ `FacilityService` asked AutoMapper to map `FacilityDTO.GetFacilities` to itself, with no map configured. It now returns the deserialized list directly.

### Phase 3 — Split the solution & build the shared blocks · _M_ · **done, pending a green CI run**
- [x] The 4 `src/` projects and 3 test projects from §3. The API moved to `src/ClientPortal.Api` with `git mv` (history kept). Its assembly is still named **`ClientPortal-API`**, so the deploy path and the systemd unit (`ClientPortal-API.dll`) do not change; only the publish command's project path did (pipeline and Dockerfile updated). `Program.cs` is now ~15 lines: `AddApplication()`, `AddInfrastructure()`, `AddLegacyFeatures()`, `AddApi()` and `UseApi()`.
- [x] Building blocks from §3.1, each with unit tests (`tests/ClientPortal.UnitTests`):
  - **Exceptions** (`Application/Common/Exceptions`): `NotFoundException` 404, `RequestValidationException` 400, `ForbiddenException` 403, `ConflictException` 409, `ExternalServiceException` 502, all deriving from `AppException`. **`ApiExceptionHandler`** (`IExceptionHandler`) maps them, returns their message, and hides everything else behind a generic 500 with a trace id. `[ErrorCode("ASN_GET")]` keeps a v1 per-action error code when an action stops catching. It runs in every environment; in Development the details include the exception, which replaces the developer exception page.
  - **`ICurrentUser`** (`HttpContextCurrentUser`) and `EnsureCanAccessClient` (403). Claim names live in `ClaimNames`; `JWTService` and `ClaimsPrincipalExtensions` use them.
  - **`IStoredProcedureExecutor`**: one connection per call, cancellation, the standard `@O_*` error outputs added and turned into `NotFoundException` / `StoredProcedureException`, `FOR JSON` chunks joined and deserialized (case-sensitive, as v1). `SqlParameters` leaves out nulls like `DbUtility`, and `AddPaging` adds the grid procedures' paging and sort parameters.
  - **`ICacheService`** on .NET's **HybridCache**: no stampedes, and invalidation by per-client tags (`CacheTags`) instead of hand-kept key lists.
  - **Options** (`JwtOptions`, `XmlApiOptions`, `DatabaseOptions`, `CacheOptions`) bound to the existing configuration keys and **validated at startup** (`ValidateDataAnnotations` + `ValidateOnStart`). The Phase 2 JWT key check is now `JwtOptions` validation.
  - **`IOwdXmlApiClient`**: builds the `OWD_API_REQUEST` envelope byte-for-byte like the v1 services (tested against their code), turns `results="ERROR"` into typed exceptions and transport failures into 502. It uses the standard resilience handler with **retries off for POST** (every XML call can change data), plus timeouts and a circuit breaker.
  - **Grid pipeline**: `PageRequest` (page ≥ 1, page size 1–100), `SortWhitelist` (exact field names, `asc`/`desc`), `GridQuery<TFilter>`, `PagedResult<T>`, and the **`[Paginated]`** result filter, which writes `X-Pagination` exactly like v1 and returns the items.
- [x] Architecture tests (`tests/ClientPortal.ArchitectureTests`): Domain references nothing in the solution and no web/data framework; Application references neither Infrastructure nor the API nor ASP.NET Core/EF/SqlClient; Infrastructure does not reference the API; types live under their assembly's namespace; Application exceptions derive from `AppException`.
- [x] Dead code deleted: `AuthService`, `IAuthService`, `ServiceResponse<T>` (`CacheUtility` went in Phase 1). `IXMLOrderService.cs` under Inventory, which declared `IXmlInventoryService`, is renamed to match.
- Deviations from the original plan:
  - Error bodies keep the **v1 shape** (`errorResponses[]`), not ProblemDetails: switching is a contract change for the frontend (§6 question 4), so it moves to Phase 6 with v2. The handler is the one place to change.
  - The validation exception is **`RequestValidationException`**, not `ValidationException`, to avoid clashing with `System.ComponentModel.DataAnnotations.ValidationException`.
  - Architecture tests read the compiled assemblies' references with reflection instead of using NetArchTest (unmaintained since 2021); no extra package.
  - **`ResponseUtility` and `DbUtility` stay** until Phase 4: every v1 service and controller still uses them. They go with the last feature that does. So do `ServerErrorSanitizingFilter`, the v1 `NotFoundException`/`KnownErrors` and `CacheInvalidation`.
  - `DataContext`, its entities and the migrations stay in the API project until the features that use them move (Phase 4); moving them now would only shuffle namespaces.
  - HybridCache has **no sliding expiration**: new code caches for `MemCache:AbsoluteTTL`. v1 services keep `IMemoryCache` with both lifetimes.
  - _Found:_ v1 grids disagree on empty pages: the orders grid returns 204, the ASN and inventory grids 200 with `[]`. `[Paginated(NoContentWhenEmpty = true)]` keeps each contract; align them in v2.
  - _Found:_ in Phase 2, `Unit/` tests lived in the integration test project; they moved to `ClientPortal.UnitTests` (`Legacy/`, `Mapping/`).

### Phase 4 — Migrate feature by feature (one PR each, smallest first) · _L_ · **in progress (4 of 8)**
Order: **Facilities → ShipMethods → Widgets → Dashboard → Inventory → Orders → ASN → Auth**.

Progress:
- [x] **Facilities** and **ShipMethods** (done together: both are one-action, client-independent reference lists). `FacilitiesController` / `ShipMethodsController` → `IFacilityService` / `IShipMethodService` (Application) → `IFacilityRepository` / `IShipMethodRepository` (Application interfaces, stored-procedure implementations in `Infrastructure/Repositories`). Routes, response JSON (PascalCase `Code`/`Display`, `ListValue`/`ReferenceNum`) and the two-item error body are unchanged. The legacy controllers, services and DTOs are deleted. The integration tests fake the **repositories**, so the real service, controller and exception handler run (`Characterization/ReferenceDataTests`).
  - Pattern decisions for the remaining features:
    - **Error body:** actions declare their v1 contract with `[ErrorCode("CODE", Message = …, Details = …)]`; `ApiExceptionHandler` then writes the same two items the v1 catch blocks built (summary, then the error, sanitized for 5xx). No try/catch in migrated actions.
    - **Read models** that are plain lists (facilities, ship methods) are Application DTOs with `[JsonPropertyName]`, deserialized straight from the procedure's JSON. Domain types are added when a feature has behaviour or invariants (orders, ASNs), not for lookup lists.
    - **Cancellation:** actions pass the request's `CancellationToken` to SQL and HTTP. A request the client abandoned is logged as information and gets 499, not a 500.
    - Reference data stays **uncached**, as in v1, so a new facility or ship method shows up at once.
  - _Fixed:_ the ship-methods error summary said "Error retrieving Widget." (copy-paste); it is now "Error retrieving the Shipping Methods.". `errorCode` and status are unchanged.
  - _Removed:_ the unused `listName` ("Service") that v1 passed but the procedure never read, and an unused read of the `client_id` claim.
- [x] **Widgets** and **Dashboard** (done together: a dashboard only assembles widgets). `WidgetsController` / `DashboardController` → `IWidgetService` / `IDashboardService` → `IWidgetRepository`, implemented with a read-only EF Core context over the widget views (`Infrastructure/Persistence/WidgetViewsDbContext`, keyless, no tracking). The widget arithmetic (status counts, shipped percentage, day/month/quarter/year windows, top 10, per-day grouping) moved unchanged into `WidgetCalculations` and is unit-tested. Routes, JSON names (including v1's `soldRank` on returned items) and error codes are unchanged.
  - **Client check:** the service calls `EnsureCanAccessClient` before touching the cache or the database. It throws `ClientAccessDeniedException`, which the handler maps to **401** as v1 did (it was a 403 `ForbiddenException` before this slice; nothing used it yet).
  - **Caching:** each widget is cached through `ICacheService`, tagged `client:{id}` (plus `:asn` / `:inventory`). Dashboards no longer keep their own copy; they are built from the cached widgets, so there is one entry to invalidate. ASN writes (`AsnService`, still legacy) now drop the ASN-tagged entries through `InvalidateAsnDataAsync`.
  - **Error details** may contain `{client_id}`; the handler fills it from the route, so the summary item still names the client as in v1.
  - _Changed (flag to the frontend):_
    - Freshness: v1 used a 60 s sliding / 1 h absolute expiry; HybridCache has no sliding expiry, so widgets now live for `MemCache:AbsoluteTTL` (1 h) unless an ASN write drops them. Lower the TTL if that is too stale for orders.
    - "MM/dd/yyyy" view dates are parsed with the invariant culture (v1 used the server culture, which only worked on en-US servers).
    - A 404 now has the v1 error body (v1 sent an empty 404). The 401 message reads "Client Id: 8" (v1 had a double space) and the per-action summary texts were made consistent (v1 had copy-paste variants such as "Promises Met" on the ASN widget).
  - _Kept, to fix with the frontend:_ `GET dashboard/returns/{id}` returns the **ASN and inventory** dashboard (v1 bug: it called the wrong service method). `IDashboardService.GetReturnsDashboardAsync` exists and is tested; switching the route is a one-line change once the frontend expects returns data.
  - _Removed:_ the legacy widget/dashboard services, operations, DTOs, schema classes, their `SchemaMappings` methods and AutoMapper equivalence tests, and the widget `DbSet`s on `DataContext`. The EF migration snapshot still lists the views; that history goes in Phase 7.
- [ ] Inventory · [ ] Orders · [ ] ASN · [ ] Auth

For each feature:
1. Move the entities and DTOs into the new namespaces (records, PascalCase, real namespaces).
2. Add a repository over `IStoredProcedureExecutor` (or EF for views) that always passes `clientId`.
3. Make the service use `ICurrentUser`, `ICacheService` and typed exceptions, with no try/catch boilerplate.
4. Make the controller thin: 3–8 lines per action, `[ProducesResponseType]` attributes, `CancellationToken`.
5. Keep the characterization tests green. Add unit tests for the service and its validators.

Expected result: the controllers drop from ~4,400 to ~600 lines, and `OrderService` / `AsnService` / `WidgetService` each shrink by more than half.

### Phase 5 — Authentication hardening · _M_ (needs decisions in §6)
- [ ] **S1** Hash passwords (PBKDF2 via `PasswordHasher<T>` or Argon2). If `owd_users` is shared with legacy systems, verify the old format and re-hash on successful login, so the migration is invisible to users.
- [ ] **S6** Refresh tokens: store a SHA-256 hash, add `ExpiresAt`, rotate on every refresh with **reuse detection** (revoke the whole family), and revoke on logout. Validate issuer and audience. Access token lifetime 15–30 minutes.
- [ ] **S5** Remove `wms_api_key` from the JWT. `OwdXmlApiClient` derives the key server-side from `ICurrentUser.ClientId`. Remove `AuthCode` from the hold/void bodies.

### Phase 6 — API surface v2 (optional, coordinated with the frontend) · _M_
- [ ] Add `Asp.Versioning.Mvc`. Keep v1 routes as they are. Introduce **v2** with:
  - one prefix (`/api/v2/...`); no `client_id` in URLs (it comes from the token);
  - REST naming (`GET /ship-methods`, `POST /orders/{id}:hold` or `PATCH /orders/{id}` with a status);
  - ProblemDetails errors and a consistent `PagedResult<T>` body (or keep the `X-Pagination` header).
- [ ] Mark v1 as deprecated (`Deprecation`/`Sunset` headers) once the frontend has migrated.

### Phase 7 — Database ownership · _M_
- [ ] Decide on a single source of truth for procs and views: an **SSDT SQL project** (`.sqlproj`, which can diff against the live DB) or **DbUp** scripts. Import the current live definitions, then retire `SQL/` and the procedure-only EF migrations (squash to a baseline).
- [ ] Add a CI step that deploys the database project to the Testcontainers instance used by the integration tests.

_Sizing: S ≈ a few days, M ≈ 1–2 weeks, L ≈ 3–5 weeks for one developer. Phases 0–1 are urgent. Phases 2–4 can overlap once Phase 3 has landed._

---

## 5. Example: one action before and after

**Before** (`AsnOperations.GetAsn`, ~95 lines including the duplicated catch blocks):
```csharp
string? clientId = User.Claims.Where(c => c.Type == "client_id").Select(x => x.Value).FirstOrDefault();
AsnDTO.GetAsn asn = await _asnService.GetAsnById(id);
if (clientId != asn.ClientFKey.ToString()) throw new UnauthorizedAccessException(...);
if (asn.ASNId > 0) return new OkObjectResult(asn); else return new NotFoundResult();
// + 2 catch blocks × ~35 lines building API.ErrorResponses by hand
```

**After:**
```csharp
[HttpGet("{id:int}")]
[ProducesResponseType<AsnDetails>(200), ProducesResponseType(404)]
public Task<AsnDetails> Get(int id, CancellationToken ct) => _asns.GetAsync(id, ct);

// AsnService
public async Task<AsnDetails> GetAsync(int id, CancellationToken ct)
{
    var asn = await _repo.GetByIdAsync(_user.ClientId, id, ct)   // proc filters by client
              ?? throw new NotFoundException("Asn", id);
    return asn.ToDetails();
}
```

---

## 6. Decisions needed before Phase 5–7

1. **Is `owd_users` shared with other OWD systems** (for example the legacy app behind the XML API)? This decides how passwords are migrated to hashes.
2. **Who owns the database schema and procedures:** this repo, or a DBA or another team? This decides the SQL project vs DbUp vs "read-only consumer" choice.
3. ~~**Is `client_id = 0` meant to be an admin who can see every client?**~~ **Decided in Phase 1: no.** Every endpoint serves only the caller's own client. An admin view, if needed, becomes an explicit role in Phase 5.
4. **Can the frontend take a v2 API** (new routes, ProblemDetails errors), or must the v1 contract stay frozen?
5. **Target runtime:** .NET 10 LTS is recommended. Confirm the self-hosted build agent and server can run it.
