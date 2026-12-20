# PrimeLedger

PrimeLedger is an in-progress accounting and business-management application. The repository contains a .NET Web API, SQL Server persistence, a React web client, and a Windows Forms client. It is not yet a complete or production-ready ERP: several screens are prototypes, and invoice processing is not connected to automatic general-ledger posting.

## Project status

| Area | Current status |
|---|---|
| Backend API | Implemented endpoints for product metadata, products, GL accounts, tax setup, debtors/creditors, bill headers/details, purchase-order headers, and journal vouchers. |
| Product API | CRUD, filtered/paged listing, GL-account assignment, and UOM catalog endpoints are present on this branch. Product is the intended replacement for ProductMetadata, but that replacement is not complete and the ProductMetadata table/API still exist. |
| Billing | Bill header/detail validation and amount calculations are implemented. The document types are `PO`, `SO`, and `INV`; this is not a complete invoice lifecycle. |
| Journal vouchers | A standalone manual journal lifecycle supports draft, submit, approve, post, reject, return-to-draft, cancel, and reversal, with balancing validation and audit records. |
| Accounting integration | Bill/invoice posting does **not** create journal vouchers automatically. Inventory movements, payment processing, reconciliation, and financial reports are not implemented end-to-end. |
| React client | Dashboard and Chart of Accounts UI exist. Dashboard values are sample data; Invoice, Documents, and Directory routes are placeholders. |
| Windows Forms client | Existing desktop forms cover product setup and product metadata workflows; this is a separate legacy client, not the React application's backend layer. |
| Authentication and tenancy | No authentication handler, JWT flow, role-based authorization, or tenant isolation is wired into the current API. |

Use the [development log](DEVELOPMENT_LOG.md) for dated work and next steps. Detailed technical documentation:

- [Architecture](docs/architecture.md)
- [Database design](docs/database-design.md)
- [Accounting workflow](docs/accounting-workflow.md)
- [Changelog](CHANGELOG.md)

## Technology

- **API:** ASP.NET Core / .NET 10, C#, Entity Framework Core 10, SQL Server
- **Shared contracts:** `PrimeLedger.Shared` DTOs and enums
- **Web client:** JavaScript, React 19, Vite 8, React Router, Axios, Material UI, and Lucide
- **Desktop client:** .NET 10 Windows Forms
- **Tests:** xUnit test project in `PrimeTest`
- **Containers:** Docker Compose for the web client, API, Azure SQL Database container, and one-shot database migrator

The backend uses controller, service, repository, domain, and persistence components. It is layered, but it is not a strict Clean Architecture solution with separately enforced dependency boundaries. The frontend is JavaScript/JSX, not TypeScript.

## Run with Docker Compose

From the repository root:

```bash
cp .env.example .env
```

Set distinct strong values for `MSSQL_SA_PASSWORD`, `MSSQL_MIGRATOR_PASSWORD`, and `MSSQL_APP_PASSWORD` in `.env`, then start the stack:

```bash
docker compose up --build
```

Open [http://localhost:8081](http://localhost:8081). Compose starts an Azure SQL Database container, provisions separate migration and application users, applies EF Core migrations through the one-shot migrator, and then starts the API and Nginx-hosted React client. The database is bound to `127.0.0.1:1433`; persistent data is stored in the `azure_sql_data` named volume.

Stop the containers with `docker compose down`. `docker compose down -v` also removes the Azure SQL data volume. Do not use the latter if you need to preserve local database contents.

## Local development

### Backend

The API requires a SQL Server connection. Configure `ConnectionStrings:DefaultConnection`, or set the `Database:Server`, `Database:Username`, and `Database:Password` settings used by `Program.cs`.

```bash
dotnet run --project PrimeAPI/PrimeAPI.csproj
```

In Development, the API maps its built-in OpenAPI document. When running outside Compose, database provisioning and migration are controlled by the `Database:ProvisionOnStartup` and `Database:MigrateOnStartup` settings.

### Web client

```bash
cd client
npm ci
npm run dev
```

Set `VITE_API_BASE_URL` to the API base URL for local development. In Compose, Nginx serves the SPA and proxies `/PrimeApi` requests to the backend container.

### Tests

```bash
dotnet test PrimeTest/PrimeTest.csproj
```

The existing GitHub Actions workflow restores, builds, and tests `PrimeTest` with .NET 10. It does not currently run the frontend build or lint commands.

## Implemented backend areas

- **Product metadata (legacy):** taxonomy-style group, subgroup, category, and brand data, including parent/child metadata relationships. It remains in the current schema and is still used by bill details and product-UOM mappings.
- **Products:** product CRUD, optional GL references, category code, and a GUID-keyed table are implemented on this branch. Product is intended to replace ProductMetadata; the migration of existing data and removal of the legacy table/API are not complete.
- **General ledger setup:** GL account CRUD and parent-account relationships.
- **Tax setup:** tax treatment and tax regime APIs. Tax treatments store purchase and sales GL account references; regimes enforce a single active record per code type.
- **Contacts:** debtor and creditor master-data CRUD.
- **Commercial documents:** bill headers/details, paging, purchase-order header extension, reference validation, and calculated totals.
- **Manual journal vouchers:** CRUD for drafts, status transitions, balancing validation, audit records, and reversal.

Implementation details and limits are documented in the [architecture](docs/architecture.md), [database design](docs/database-design.md), and [accounting workflow](docs/accounting-workflow.md) documents. In particular, bill details currently use `ProductMetadata` and its UOM mapping, not the newer GUID-keyed `Product` table.

## Planned and incomplete work

The following are goals, not completed features:

- Link invoice validation and posting to journal-voucher generation and GL posting.
- Complete the replacement of ProductMetadata with `Product`: migrate existing records, rewire bill details and product-specific UOMs, and only then remove the legacy table/API.
- Integrate the replacement Product model with tax treatments and product GL accounts.
- Complete frontend document, directory, and invoice workflows and replace sample dashboard data with API data.
- Add authentication, authorization, tenant isolation, and appropriate security controls.
- Implement payments, inventory movement/valuation, bank reconciliation, reporting, and financial statements.
- Add frontend CI coverage and end-to-end application tests.

## License

Licensed under the MIT License.
