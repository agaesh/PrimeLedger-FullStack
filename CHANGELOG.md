# Changelog

Notable project changes are recorded here. Entries are based on the available Git history and current working tree; this repository has no release tags, so no release versions or release dates are invented. Feature maturity is identified as implemented, partial, or planned in the [README](README.md) and [development log](DEVELOPMENT_LOG.md). Planned work is not presented as delivered.

## [Unreleased]

### Added
- **Implemented (2027-01-01; unreleased):** Added the `ProductUom` entity and migration, paginated product-metadata setup endpoints, and UOM API support, with integration and unit test coverage. Fixed `BillDetailServiceTests` to support testing bill details and headers.
- **Implemented (2027-01-01; unreleased):** Added foreign-key constraints linking product metadata records to products.
- * **Implemented (2026-12-26; unreleased):** Added product GL account foreign key constraints via EF Core migrations (with unique indexes on each constraint) and configured a GitHub Actions CI workflow to build and validate the stack with Docker Compose on pull requests and merges to `main`.
- **Implemented (2026-12-24; unreleased):** Product API CRUD, filtered/paged listing, GL-account assignment and UOM catalog endpoints, plus an EF Core migration for the `Products` table. The repository has no release tag for this work.
- **Implemented (2026-12-24; unreleased):** Added an optional product category code and an additive migration for the `category_code` column.
- **Implemented (2026-12-24; unreleased):** Added database foreign-key constraints from product Sales and Purchase GL IDs to `GlAccounts`; all four product GL IDs are now constrained, and the `ProductCode` unique index is covered by model tests.
- **Refactor by removing legacy application and moved files from shared project (2026-12-24; unreleased):** This day utilized to remove legacy window application project from the PrimeLedger to focus on ASP.NET Core Web Application and React Entirely. Successfully moved Debtor, Creditor and GLAccounts related DTOs to `Application/DTOs` and changed all referenced files that belong this three entity.
- **Implemented (2026-12-19):** Docker Compose development stack with API, React/Nginx frontend, Azure SQL Database container, and a one-shot database provisioner/migrator.
- **Implemented (2026-12-19):** Manual journal-voucher CRUD, status workflow, audit records, balanced-entry validation, and reversal support.
- **Implemented (2026-12-18):** Bill header/detail and purchase-order header endpoints, including paging, reference checks, and calculated totals.
- **Implemented (2026-12-18):** Debtor and creditor master-data CRUD endpoints and schema.
- **Implemented (2026-06-29):** Tax treatment and tax regime APIs, generic pagination, and API response helpers.
- **Implemented (2026-06-17):** GL account CRUD and parent-account relationships; tax setup was changed to hold separate purchase and sales GL account references.
- **Implemented (2026-05-16 onward):** Product metadata APIs and Windows Forms workflows for product metadata, groups, subgroups, brands, and categories.

### Changed

- **Implemented (2027-01-01; unreleased):** Allow products to share GL accounts while requiring distinct GL account IDs across roles on each individual product.
- **Implemented (2027-01-01; unreleased):** Changed product IDs from `Guid` to integer keys, updated product references and responses, and aligned bill-detail references with the product and UOM entities.
- **Implemented (2027-01-01; unreleased):** Replaced the product-metadata service flow with the product entity.
- **Implemented (2026-12-19):** Journal submission validation was moved into the repository transaction to keep validation and status transition atomic.
- **Partial (2026-12-03):** The React dashboard was componentized, but its displayed accounting data remains hard-coded sample data.
- **Implemented (2026-06-28):** Replaced the earlier tax setup/history model with `TaxTreatment` and `TaxRegime`; later changes added a database-enforced single active tax regime per code type.

### Fixed

- **Implemented (2026-12-18):** Added validation for tax-treatment account identifiers in the API.
- **Implemented (2026-12-19):** Corrected the bill-detail source-reference migration to use the document-type length expected by the referenced header key.
- **Implemented (2026-06-10):** Initialized product metadata status during subgroup creation.

### Removed

- **Implemented (2027-01-01; unreleased):** Removed the separate `Uom` entity/table; UOM catalog records are stored in `ProductMetadata`.
- **Implemented (2026-06-28):** Retired the old tax-code setup/history domain and tables in favor of tax treatment and tax regime entities.
- **Implemented (2026-06-10):** Removed the redundant `name` column from `ProductMetadata`.

### Security

- No verified security-specific changes were identified in the reviewed history. Authentication, JWT, role-based authorization, and tenant isolation are not implemented in the current API.
