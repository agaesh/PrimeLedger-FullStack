# Architecture

This document describes the current repository implementation, not the full ERP feature set envisioned by the project. See the [README project status](../README.md#project-status) for incomplete and planned areas.

## System overview

PrimeLedger currently has two client applications that communicate with the same ASP.NET Core API:

- A React single-page web client in `client/`.
- A .NET Windows Forms client in `PrimeLedger - Window/`, primarily used for product setup and metadata workflows.

The API persists data in SQL Server through Entity Framework Core. `PrimeLedger.Shared` contains DTOs and enums shared with clients, and `PrimeTest` contains backend tests.

```mermaid
flowchart LR
    Web["React / Vite SPA"] -->|HTTP + JSON| API["ASP.NET Core API"]
    Desktop["Windows Forms client"] -->|HTTP + JSON| API
    API --> App["Services / domain rules"]
    App --> Repos["Repository interfaces"]
    Repos --> Infra["EF Core repositories and AppDbContext"]
    Infra --> SQL["SQL Server"]
    Shared["PrimeLedger.Shared DTOs and enums"] -. contracts .-> Web
    Shared -. contracts .-> Desktop
    Shared -. contracts .-> API
```

## Backend structure

`PrimeAPI` is an ASP.NET Core Web API targeting .NET 10. Its current directories follow a layered organization:

| Area | Responsibilities in the current code |
|---|---|
| `API/Controllers/` | HTTP routes, request binding, status codes, and API-facing DTO handling. |
| `Application/Interface/` | Service and repository contracts. |
| `Application/Service/` and `Application/Services/` | Use-case orchestration, validation, calculations, and DTO mapping. The repository currently uses both singular and plural directory names. |
| `Application/Helpers/` | Shared application helpers such as paged results. |
| `Domain/` | EF-backed business entities and selected domain validation, including journal-entry balance validation. |
| `Infrastructure/Repositories/` | SQL-backed implementations of repository contracts. |
| `Infrastructure/Configurations/` | EF Core entity configuration, including the current `Product` mapping. |
| `Infrastructure/Migrations/` | EF Core migration history and model snapshot. |
| `Infrastructure/` | `AppDbContext` and database provisioning support. |
| `PrimeLedger.Shared/` | DTOs and enums shared across the API and clients. |

Controllers generally delegate to services; services use repository interfaces for persistence. The layering is present, but this is not a strict Clean Architecture implementation: the API project hosts the layers, EF Core entities are used in some API paths, and no separate domain/application assemblies enforce dependency rules.

### Dependency injection and request pipeline

`PrimeAPI/Program.cs` registers controllers, OpenAPI, `AppDbContext`, services, and repositories. Most application services and repositories use scoped lifetimes. `AppDbContext` uses the SQL Server provider outside the `IntegrationTesting` environment; integration tests can provide their own context.

The API configures JSON enum serialization as strings. Built-in OpenAPI is mapped only in Development. The request pipeline uses HTTPS redirection and authorization middleware, but no authentication handler, JWT validation, authorization policy, or `[Authorize]` endpoint was found in the current implementation. `UseAuthorization()` alone does not provide authentication.

### Database and migrations

EF Core 10 with the SQL Server provider is the persistence layer. The `AppDbContext` exposes the current entities and applies explicit mappings, constraints, and relationship configurations. The complete mapped schema and migration record are in the [database design document](database-design.md).

Database startup is controlled by configuration:

- `Database:ProvisionOnStartup` provisions the database and application/migrator users.
- `Database:MigrateOnStartup` applies pending EF Core migrations.
- `Database:MigrationOnly` exits after provisioning/migration, which is used by the Compose migrator.

For a local schema change, add an EF migration from the repository root, for example:

```bash
dotnet ef migrations add <MigrationName> \
  --project PrimeAPI/PrimeAPI.csproj \
  --startup-project PrimeAPI/PrimeAPI.csproj \
  --output-dir Infrastructure/Migrations
```

Review the generated migration and model snapshot together. Apply migrations with the normal EF workflow in a configured environment, or use the Compose migrator. The presence of a migration file does not establish that it has been applied to a particular database.

## Frontend structure and API communication

### React web client

`client/` is a JavaScript/JSX application built with React 19, Vite, React Router, Axios, Material UI, and Lucide icons. `src/App.jsx` defines routes for Dashboard, Chart of Accounts, Invoice, Documents, and Directory. The latter three currently render placeholder content. The Dashboard is composed from several UI components but its displayed figures and activities come from a local static data object.

`src/API/AxiosClient.js` configures the shared Axios client with `VITE_API_BASE_URL` and credentials. The Chart of Accounts screen is the main API-backed page. The API base URL can be set for standalone development; Compose builds the client with `/PrimeApi`.

### Windows Forms client

`PrimeLedger - Window/` is a separate .NET 10 Windows Forms project. Its `ApiClient` uses `HttpClient`, JSON serialization, and an application setting named `BaseURL`. The desktop client uses shared DTOs from `PrimeLedger.Shared`; the repository history shows product setup and metadata workflows. It is not embedded in the React application.

## Docker and containerization

The Compose stack contains four services:

1. `db`: Azure SQL Database container, with data stored in the `azure_sql_data` volume and host access bound to `127.0.0.1:1433`.
2. `migrator`: runs the API image in migration-only mode, provisions the database users, then applies pending migrations.
3. `backend`: ASP.NET Core API image, listening on container port 8080 and using the application database user.
4. `frontend`: Vite-built static assets served by Nginx, exposed on host port 8081.

The migrator must complete successfully before the backend starts. Nginx serves the SPA with an `index.html` fallback and proxies `/PrimeApi` requests to `backend:8080`.

```mermaid
flowchart LR
    Browser["Browser :8081"] --> Nginx["Nginx / React SPA"]
    Nginx -->|/PrimeApi| API["API :8080"]
    API -->|application DB user| DB["Azure SQL DB container"]
    Migrator["One-shot provisioner / migrator"] -->|migration credentials| DB
    Migrator -. must complete first .-> API
```

The Compose configuration reads `MSSQL_SA_PASSWORD`, `MSSQL_MIGRATOR_PASSWORD`, and `MSSQL_APP_PASSWORD` from the environment. Keep actual secret values in local environment configuration; they are not documented here. The SQL administrator and migration credentials are not passed to the backend container.

The API Dockerfile uses .NET 10 SDK/runtime stages. The client Dockerfile uses Node 22 for the Vite build and Nginx for static hosting. Compose is a development setup; no production deployment topology is documented.

## Tests and CI

`PrimeTest` is the .NET test project. The GitHub Actions workflow restores, builds, and tests it with .NET 10 on pushes and pull requests to `master`. The workflow does not currently build or lint the React client.

## Architectural limits and decisions

- The new GUID-keyed `Product` entity is intended to replace legacy `ProductMetadata`, but that transition is incomplete. The legacy entity/API/table remain, and bill details plus `ProductUom` still reference `ProductMetadata`.
- Bill and invoice documents are not integrated with journal-voucher posting.
- The dashboard includes sample data, and several web routes are placeholders.
- No multi-tenant database routing, authentication, or authorization implementation is present.
- Current table naming is mixed: some entities use snake_case mappings, while others retain PascalCase names.
