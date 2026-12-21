# Development Log

Entries are newest first and summarize significant changes visible in Git history or the current implementation. The repository history spans 2026-05-14 through 2026-12-21. Detailed issue reports and operational deployment outcomes are not consistently recorded in commit history; where unavailable, they are identified as undocumented. Branch implementation status is distinguished from release and deployment status.

## 2026-12-21

### Product GL account references
**Implemented**

- Configured the optional Sales and Purchase GL IDs as restrictive foreign keys to `GlAccounts`, matching the existing Inventory and COGS account references.
- Added the `AddProductGlAccountForeignKeys` migration, including database indexes and foreign key constraints for the Sales and Purchase GL IDs.
- Added model-configuration coverage for all four GL account references and the unique `ProductCode` index.

**Validation**

- The focused product GL-account model test passed.
- `dotnet ef migrations has-pending-model-changes` reported no differences after generating the migration.

**Status**

- The migration is generated but has not been applied or verified against a database in this change.

**Next Steps**

- Apply the migration in a controlled environment and verify existing product GL IDs all match rows in `GlAccounts`.

## 2026-12-20

### Product API (current branch; unreleased)
**Implemented**

- Added product CRUD endpoints, filtered/paged listing, product GL-account assignment, and a global UOM catalog endpoint.
- Added the `Products` EF Core mapping and `AddProductTable` migration with a unique product-code index and optional inventory/COGS GL references.
- Added the nullable `category_code` field to the Product model and API DTOs, with a follow-up additive migration.
- Validation during the preceding implementation work passed: backend build, full test suite (43/43), and focused product-repository test (1/1). This documentation task did not rerun them.

**Technical Decisions**

- The new `Product` entity has a GUID key and snake_case columns. Its nullable Sales, Purchase, Inventory, and COGS GL references all have restrictive foreign keys to `GlAccounts`. `ProductCode` has a unique index.
- The UOM endpoint returns the global UOM catalog. Existing `ProductUom` relationships target integer-keyed `ProductMetadata`, not the new GUID-keyed `Product`.

**Issues & Solutions**

- The product table was absent from the model's migration history when the module was added; an EF migration was generated. Whether it has been applied to any database is not documented.
- The legacy product/UOM schema is not yet unified with the new Product entity.
- Product is the intended replacement for ProductMetadata, but the legacy entity, API, table, and bill-detail/UOM references remain in the current implementation.

**Status**

- In Progress. Product implementation and migrations are present on the current branch. The baseline product migrations were previously reported as applied to the local Compose database; the 2026-12-21 GL-account migration has not been applied or verified. No tagged release or other database rollout is established.

**Next Steps**

- Review and commit the module, apply the migration in a controlled environment, and add API-level coverage.
- Migrate ProductMetadata records and rewire bill details and product-specific UOMs to `Product`; remove the legacy entity/table/API only after dependents and data are migrated.

## 2026-12-19

### Docker development stack
**Implemented**

- Added Dockerfiles for the .NET API and React client, Nginx SPA fallback/API proxying, and a Compose stack using an Azure SQL Database container.
- Added a one-shot migrator/provisioning service and separate database-scoped migration and application users.

**Technical Decisions**

- The API listens on container port 8080; Nginx serves the client on port 80 and is exposed on host port 8081.
- Database migration is a prerequisite for starting the API. Database files persist in a named Docker volume.

**Issues & Solutions**

- Compose configuration separates application credentials from SQL administrator and migration credentials. A runtime smoke-test result is not documented here.

**Status**

- In Progress. Container configuration exists; production deployment readiness and runtime verification are not established.

**Next Steps**

- Run a clean Compose startup and verify provisioning, migration, API health, SPA fallback, and proxy behavior.

### Journal vouchers
**Implemented**

- Added `JournalEntry`, `JournalEntryLine`, and `JournalVoucherAudit` persistence and a controller/service/repository workflow.
- Added draft creation and editing, submit, approve, reject, return-to-draft, post, cancel, audit lookup, and reversal.
- Posting validation requires at least two lines, one positive debit or credit per line, and equal debit and credit totals. Reversal creates a posted entry with debit/credit sides swapped and links it to the original.

**Technical Decisions**

- State transitions and reversals use repository transactions for relational databases; journal numbers are generated with a year prefix.
- The database enforces one-sided positive journal lines and stores a rowversion for concurrency tracking.

**Issues & Solutions**

- Submit validation was moved into the transaction so the validation and status transition occur atomically.

**Status**

- In Progress as an accounting module: the standalone manual journal lifecycle is implemented, but billing does not generate journal vouchers automatically.

**Next Steps**

- Define and implement invoice-to-journal posting rules, account checks, posting idempotency, and reconciliation tests before describing invoice posting as complete.

## 2026-12-18

### Billing documents and contacts
**Implemented**

- Added debtor and creditor schemas and CRUD APIs.
- Added bill header/detail and purchase-order header schemas and APIs, including document paging, detail paging, reference validation, and calculated totals.
- Added tests covering header, PO-header, and decimal precision flows.
- Updated the backend CI workflow to use .NET 10.

**Technical Decisions**

- `BillHeader` represents `PO`, `SO`, and `INV` document types; a one-to-one `POHeader` extends purchase-order documents.
- Bill details validate product metadata, product/UOM association, optional tax treatment, optional posting-enabled GL account, and source-document conversion rules.
- `BillFinancialCalculator` handles exclusive and inclusive tax amounts and aggregates non-deleted details into header totals.

**Issues & Solutions**

- Source-document reference fields and their composite foreign keys were refined in subsequent migration work. Detailed incident notes are not documented in commit history.

**Status**

- In Progress. Document validation and calculations exist, but invoice status is not a posting state machine and no automatic GL/journal posting exists.

**Next Steps**

- Add end-to-end document lifecycle tests, connect approved invoices to posting, and establish transactional behavior for header/detail updates.

## 2026-12-03

### React dashboard and navigation
**Implemented**

- Refactored dashboard components and styles, improved the sidebar, and added account-menu/logout UI changes.

**Technical Decisions**

- The dashboard is composed from separate UI components and currently receives its values from a local JavaScript data object.

**Issues & Solutions**

- Commit history records accessibility and sidebar UX changes; broader frontend defects and API integration status are not documented there.

**Status**

- In Progress. The dashboard is a presentation prototype with sample data; invoice, documents, and directory routes remain placeholders.

**Next Steps**

- Connect dashboard metrics to API data and complete the placeholder routes with loading, error, and empty states.

## 2026-11-30

### Journal voucher schema and workflow foundation
**Implemented**

- Added journal-entry, line, and audit entities with relationships and database constraints.
- Added controller, service, repository, and request/response DTOs for journal-voucher operations.

**Technical Decisions**

- Journal vouchers are stored independently from bill documents. Entry status and audit actions are persisted as strings.

**Issues & Solutions**

- The history records a later correction to make submit validation atomic; further detailed issue notes are not documented.

**Status**

- In Progress. The model and manual workflow are implemented; invoice-triggered voucher generation is not.

**Next Steps**

- Integrate posting with bill documents only after accounting rules and transactional requirements are specified.

## 2026-11-28

### Tax regime uniqueness
**Implemented**

- Added a filtered unique index that permits at most one active tax regime per code type.
- Added service-side active-regime checks during creation.

**Technical Decisions**

- The database index is the final concurrency-safe uniqueness guard; service validation provides an earlier error.

**Issues & Solutions**

- A duplicate active regime is rejected by service validation and protected against concurrent inserts by the unique index.

**Status**

- Implemented for this uniqueness rule; broader tax-period selection and invoice integration are incomplete.

**Next Steps**

- Define effective-date behavior and connect tax regime selection to the transaction workflow.

## 2026-06-29

### Tax treatment and tax regime APIs
**Implemented**

- Replaced the earlier tax-code setup/history service structure with tax treatment and tax regime entities, repositories, services, controllers, and migrations.
- Added paged tax-regime listing, API response helpers, integration-test infrastructure, and tax API tests.

**Technical Decisions**

- `TaxTreatment` stores a rate and separate purchase/sales GL accounts. `TaxRegime` stores code type and effective dates.

**Issues & Solutions**

- Earlier tax setup/history code was replaced to separate tax treatment configuration from regime history. More detailed migration rationale is not documented.

**Status**

- In Progress as a complete tax workflow. Configuration APIs exist, but automatic tax calculation/posting is not connected to invoice GL posting.

**Next Steps**

- Add tax-period selection and invoice-level integration tests once posting workflow requirements are defined.

## 2026-06-17

### General ledger accounts and tax accounts
**Implemented**

- Added the GL account model, EF mapping, migration, repository/service/controller layers, DTOs, and CRUD integration tests.
- Added parent-account relationships and changed tax setup from one GL account identifier to separate purchase and sales account identifiers.

**Technical Decisions**

- GL account hierarchy is represented by a self-reference; deleting a parent account is restricted when children exist.
- The GL table was renamed from `GlAccount` to `GlAccounts`.

**Issues & Solutions**

- Commit history records corrections to enum spelling, table naming, and account-ID representation. Detailed incident reports are not available.

**Status**

- Implemented as master-data setup; it does not by itself provide ledger posting or financial reporting.

**Next Steps**

- Enforce account eligibility consistently for each posting use case and connect transaction posting to the account model.

## 2026-06-13

### Product metadata and Windows Forms workflows
**Implemented**

- Added brand/category/group/subgroup metadata APIs and desktop CRUD workflows, including shared UI helpers and asynchronous API calls.
- Added metadata status and deletion behavior changes over the course of the June work.

**Technical Decisions**

- Product metadata uses a type discriminator and parent/child relationship to represent taxonomy-like records.
- Shared DTOs and enums were moved into `PrimeLedger.Shared` for reuse by the API and desktop client.

**Issues & Solutions**

- Commit history includes UI binding, endpoint, and deletion-behavior fixes; a complete issue-by-issue record is not documented.

**Status**

- Implemented for metadata maintenance; this legacy taxonomy model is distinct from the newer `Product` entity and is still used by bill details.

**Next Steps**

- Reconcile the legacy metadata model with the new product master and document an explicit migration path.

## 2026-05-16

### Backend and metadata foundation
**Implemented**

- Initialized the ASP.NET Core API and SQL Server `AppDbContext`.
- Added the `ProductMetadata` entity, initial migration, CRUD controller, and later service/repository separation.

**Technical Decisions**

- EF Core migrations are used to evolve the SQL Server schema; project history shows later changes to metadata code, type conversion, and soft-delete fields.

**Issues & Solutions**

- The history documents EF import/configuration corrections, but detailed root-cause notes are unavailable.

**Status**

- Implemented as the initial backend foundation; the resulting system has since expanded into separate accounting and document modules.

**Next Steps**

- Continue replacing prototype behavior with tested business workflows and keep the schema documentation aligned with migrations.

## 2026-05-15

### Initial desktop application
**Implemented**

- Added the Windows Forms main menu and initial Product Setup and Product Metadata forms.

**Technical Decisions**

- The desktop application was the first UI in the repository; the React web client was introduced later.

**Issues & Solutions**

- Historical implementation details beyond commit subjects are not documented.

**Status**

- In Progress historically; the desktop project remains in the repository as a separate client.

**Next Steps**

- Maintain or retire the desktop client deliberately as web workflows are completed.
