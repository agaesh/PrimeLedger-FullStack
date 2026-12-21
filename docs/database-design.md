# Database Design

This reference reflects the current `AppDbContext`, EF Core configurations, and model snapshot on this branch. It is not a claim about every database. The `AddProductTable` and `AddCategoryCodeToProducts` migrations were applied to the local Compose database during this task; rollout to other databases is not documented.

Column types below are SQL Server types from EF Core mappings or the model snapshot. `NOT NULL` and `NULL` describe the current model. Columns are listed as `column_name: type, nullability`; primary keys, indexes, defaults, and constraints are called out separately. The schema uses mixed naming conventions.

## Tables and columns

### `ProductMetadata`

| Column | SQL Server type | Nullability |
|---|---|---|
| `Id` | `int` | NOT NULL, primary key |
| `Code` | `nvarchar(450)` | NOT NULL |
| `Description` | `nvarchar(100)` | NOT NULL |
| `type` | `nvarchar(50)` | NOT NULL |
| `status` | `nvarchar(50)` | NOT NULL |
| `parent_id` | `int` | NULL |
| `isDeleted` | `bit` | NULL |
| `created_at` | `datetime2` | NOT NULL |
| `updated_at` | `datetime2` | NULL |

`type` and `status` enums are stored as strings. `ProductMetadata` is the legacy taxonomy/master-data entity. Product is intended to replace it, but bill details still use this entity as their product reference; no removal migration exists yet.

### `GlAccounts`

| Column | SQL Server type | Nullability |
|---|---|---|
| `Id` | `int` | NOT NULL, primary key |
| `account_code` | `nvarchar(max)` | NOT NULL |
| `account_name` | `nvarchar(max)` | NOT NULL |
| `account_type` | `nvarchar(50)` | NOT NULL |
| `normal_balance` | `nvarchar(6)` | NOT NULL |
| `parent_acc_id` | `int` | NULL |
| `is_allow_posting` | `bit` | NOT NULL |
| `is_active` | `bit` | NOT NULL |
| `created_date` | `datetime2` | NOT NULL |
| `updated_date` | `datetime2` | NULL |

Account type and normal balance are stored as strings.

### `TaxTreatment`

| Column | SQL Server type | Nullability |
|---|---|---|
| `Id` | `int` | NOT NULL, primary key |
| `code` | `nvarchar(450)` | NOT NULL |
| `description` | `nvarchar(max)` | NOT NULL |
| `type` | `nvarchar(10)` | NOT NULL |
| `tax_percentage` | `decimal(18,2)` | NOT NULL |
| `purchase_gl_id` | `int` | NOT NULL |
| `sales_gl_id` | `int` | NOT NULL |
| `created_date` | `datetime2` | NOT NULL |
| `updated_date` | `datetime2` | NULL |

### `TaxRegime`

| Column | SQL Server type | Nullability |
|---|---|---|
| `Id` | `int` | NOT NULL, primary key |
| `CodeType` | `nvarchar(10)` | NOT NULL |
| `effective_from` | `datetime2` | NOT NULL |
| `effective_to` | `datetime2` | NULL |
| `is_active` | `bit` | NOT NULL |
| `created_by` | `nvarchar(max)` | NOT NULL |
| `created_date` | `datetime2` | NOT NULL |
| `updated_date` | `datetime2` | NULL |

### `debtors`

| Column | SQL Server type | Nullability |
|---|---|---|
| `id` | `int` | NOT NULL, primary key |
| `debtor_code` | `nvarchar(50)` | NOT NULL |
| `debtor_name` | `nvarchar(200)` | NOT NULL |
| `debtor_type` | `nvarchar(30)` | NOT NULL |
| `relationship_type` | `nvarchar(30)` | NOT NULL |
| `registration_type` | `nvarchar(30)` | NULL |
| `credit_limit` | `decimal(18,2)` | NOT NULL |
| `currency_code` | `nvarchar(3)` | NOT NULL |
| `ar_control_account_id` | `int` | NOT NULL |
| `credit_term_days` | `int` | NOT NULL |
| `is_credit_allowed` | `bit` | NOT NULL |
| `is_active` | `bit` | NOT NULL |
| `is_deleted` | `bit` | NOT NULL |
| `contact_person` | `nvarchar(100)` | NULL |
| `contact_no` | `nvarchar(30)` | NULL |
| `telephone` | `nvarchar(30)` | NULL |
| `email` | `nvarchar(200)` | NULL |
| `website` | `nvarchar(500)` | NULL |
| `tin_no` | `nvarchar(30)` | NULL |
| `registration_no` | `nvarchar(50)` | NULL |
| `sst_registration_no` | `nvarchar(30)` | NULL |
| `msic_code` | `nvarchar(20)` | NULL |
| `business_activity` | `nvarchar(500)` | NULL |
| `address_line_1` | `nvarchar(250)` | NULL |
| `address_line_2` | `nvarchar(250)` | NULL |
| `address_line_3` | `nvarchar(250)` | NULL |
| `postcode` | `nvarchar(20)` | NULL |
| `city` | `nvarchar(100)` | NULL |
| `state` | `nvarchar(100)` | NULL |
| `country` | `nvarchar(100)` | NULL |
| `created_at` | `datetime2` | NOT NULL |
| `updated_at` | `datetime2` | NULL |
| `created_by` | `nvarchar(100)` | NULL |
| `updated_by` | `nvarchar(100)` | NULL |

### `creditors`

| Column | SQL Server type | Nullability |
|---|---|---|
| `id` | `int` | NOT NULL, primary key |
| `creditor_code` | `nvarchar(50)` | NOT NULL |
| `creditor_name` | `nvarchar(200)` | NOT NULL |
| `creditor_type` | `nvarchar(30)` | NOT NULL |
| `relationship_type` | `nvarchar(30)` | NOT NULL |
| `registration_type` | `nvarchar(30)` | NULL |
| `currency_code` | `nvarchar(3)` | NOT NULL |
| `payment_term_days` | `int` | NOT NULL |
| `ap_control_account_id` | `int` | NOT NULL |
| `bank_name` | `nvarchar(150)` | NULL |
| `bank_account_name` | `nvarchar(200)` | NULL |
| `bank_account_no` | `nvarchar(50)` | NULL |
| `bank_code` | `nvarchar(20)` | NULL |
| `swift_code` | `nvarchar(20)` | NULL |
| `is_active` | `bit` | NOT NULL |
| `is_deleted` | `bit` | NOT NULL |
| `contact_person` | `nvarchar(100)` | NULL |
| `contact_no` | `nvarchar(30)` | NULL |
| `telephone` | `nvarchar(30)` | NULL |
| `email` | `nvarchar(200)` | NULL |
| `website` | `nvarchar(500)` | NULL |
| `tin_no` | `nvarchar(30)` | NULL |
| `registration_no` | `nvarchar(50)` | NULL |
| `sst_registration_no` | `nvarchar(30)` | NULL |
| `msic_code` | `nvarchar(20)` | NULL |
| `business_activity` | `nvarchar(500)` | NULL |
| `address_line_1` | `nvarchar(250)` | NULL |
| `address_line_2` | `nvarchar(250)` | NULL |
| `address_line_3` | `nvarchar(250)` | NULL |
| `postcode` | `nvarchar(20)` | NULL |
| `city` | `nvarchar(100)` | NULL |
| `state` | `nvarchar(100)` | NULL |
| `country` | `nvarchar(100)` | NULL |
| `created_at` | `datetime2` | NOT NULL |
| `updated_at` | `datetime2` | NULL |
| `created_by` | `nvarchar(100)` | NULL |
| `updated_by` | `nvarchar(100)` | NULL |

### `uoms`

| Column | SQL Server type | Nullability |
|---|---|---|
| `id` | `int` | NOT NULL, primary key |
| `code` | `nvarchar(50)` | NOT NULL |
| `name` | `nvarchar(100)` | NOT NULL |
| `is_active` | `bit` | NOT NULL |
| `created_at` | `datetime2` | NOT NULL |
| `updated_at` | `datetime2` | NULL |

### `product_uoms`

| Column | SQL Server type | Nullability |
|---|---|---|
| `id` | `int` | NOT NULL, primary key |
| `product_id` | `int` | NOT NULL |
| `uom_id` | `int` | NOT NULL |
| `conversion_factor` | `decimal(18,6)` | NOT NULL |
| `is_active` | `bit` | NOT NULL |
| `created_at` | `datetime2` | NOT NULL |
| `updated_at` | `datetime2` | NULL |

### `bill_header`

| Column | SQL Server type | Nullability |
|---|---|---|
| `id` | `int` | NOT NULL, primary key |
| `document_number` | `nvarchar(50)` | NOT NULL |
| `document_type` | `nvarchar(10)` | NOT NULL |
| `document_date` | `date` | NOT NULL |
| `due_date` | `date` | NULL |
| `contact_id` | `int` | NOT NULL |
| `reference_number` | `nvarchar(100)` | NULL |
| `status` | `nvarchar(20)` | NOT NULL |
| `currency_code` | `nvarchar(3)` | NOT NULL |
| `exchange_rate` | `decimal(19,6)` | NOT NULL |
| `line_amount_types` | `nvarchar(20)` | NOT NULL |
| `subtotal` | `decimal(19,4)` | NOT NULL |
| `total_discount` | `decimal(19,4)` | NOT NULL |
| `total_tax` | `decimal(19,4)` | NOT NULL |
| `total_amount` | `decimal(19,4)` | NOT NULL |
| `remarks` | `nvarchar(1000)` | NULL |
| `created_at` | `datetime2` | NOT NULL |
| `updated_at` | `datetime2` | NULL |

`document_type` is stored as a string (`PO`, `SO`, or `INV`); `line_amount_types` is stored as a string (`EXCLUSIVE` or `INCLUSIVE`).

### `bill_details`

| Column | SQL Server type | Nullability |
|---|---|---|
| `id` | `int` | NOT NULL, primary key |
| `doc_id` | `int` | NOT NULL |
| `doc_type` | `nvarchar(50)` | NULL |
| `document_type` | `nvarchar(10)` | NOT NULL |
| `ref_type` | `nvarchar(10)` | NULL |
| `ref_id` | `int` | NULL |
| `ref_detail_id` | `int` | NULL |
| `product_id` | `int` | NOT NULL |
| `product_uom_id` | `int` | NOT NULL |
| `uom_id` | `int` | NOT NULL |
| `tax_id` | `int` | NULL |
| `account_id` | `int` | NULL |
| `uom_quantity` | `decimal(18,6)` | NOT NULL |
| `quantity` | `decimal(18,4)` | NOT NULL |
| `base_quantity` | `decimal(18,4)` | NOT NULL |
| `amount` | `decimal(19,4)` | NOT NULL |
| `discount_rate` | `decimal(9,4)` | NOT NULL |
| `discount_amount` | `decimal(19,4)` | NOT NULL |
| `subtotal` | `decimal(19,4)` | NOT NULL |
| `tax_rate` | `decimal(9,4)` | NOT NULL |
| `tax_amount` | `decimal(19,4)` | NOT NULL |
| `subtotal_incl_tax` | `decimal(19,4)` | NOT NULL |
| `description` | `nvarchar(500)` | NULL |
| `remarks` | `nvarchar(1000)` | NULL |
| `created_at` | `datetime2` | NOT NULL |
| `updated_at` | `datetime2` | NULL |
| `is_deleted` | `bit` | NOT NULL |

### `purchase_order_header`

| Column | SQL Server type | Nullability |
|---|---|---|
| `id` | `int` | NOT NULL, primary key |
| `bill_header_id` | `int` | NOT NULL |
| `document_type` | `nvarchar(10)` | NOT NULL |
| `expected_delivery_date` | `date` | NULL |
| `expected_arrival_date` | `date` | NULL |
| `delivery_address` | `nvarchar(1000)` | NULL |
| `attention_to` | `nvarchar(200)` | NULL |
| `telephone` | `nvarchar(30)` | NULL |
| `delivery_instructions` | `nvarchar(1000)` | NULL |

### `Products`

| Column | SQL Server type | Nullability |
|---|---|---|
| `id` | `uniqueidentifier` | NOT NULL, primary key; default `NEWID()` |
| `product_code` | `nvarchar(50)` | NOT NULL |
| `description` | `nvarchar(255)` | NOT NULL |
| `group_code` | `nvarchar(50)` | NULL |
| `brand_code` | `nvarchar(50)` | NULL |
| `sub_group_code` | `nvarchar(50)` | NULL |
| `category_code` | `nvarchar(50)` | NULL |
| `uom` | `nvarchar(20)` | NOT NULL |
| `is_inventory` | `bit` | NOT NULL; default `false` |
| `is_service` | `bit` | NOT NULL; default `false` |
| `is_assembly` | `bit` | NOT NULL; default `false` |
| `is_package` | `bit` | NOT NULL; default `false` |
| `is_deposit` | `bit` | NOT NULL; default `false` |
| `is_taxable` | `bit` | NOT NULL; default `false` |
| `tax_code` | `nvarchar(30)` | NULL |
| `selling_price` | `decimal(18,2)` | NOT NULL; default `0` |
| `cost_price` | `decimal(18,2)` | NOT NULL; default `0` |
| `sales_gl_id` | `int` | NULL |
| `purchase_gl_id` | `int` | NULL |
| `inventory_gl_id` | `int` | NULL |
| `cogs_gl_id` | `int` | NULL |
| `is_active` | `bit` | NOT NULL; default `true` |
| `created_at` | `datetime2` | NOT NULL; default `SYSUTCDATETIME()` |
| `updated_at` | `datetime2` | NULL |

### `JournalEntries`

| Column | SQL Server type | Nullability |
|---|---|---|
| `id` | `int` | NOT NULL, primary key |
| `entry_number` | `nvarchar(15)` | NOT NULL |
| `date` | `datetime2` | NOT NULL |
| `description` | `nvarchar(200)` | NOT NULL |
| `status` | `nvarchar(20)` | NOT NULL; default `DRAFT` |
| `created_at` | `datetime2` | NOT NULL; default `SYSUTCDATETIME()` |
| `updated_at` | `datetime2` | NOT NULL; default `SYSUTCDATETIME()` |
| `posted_at` | `datetime2` | NULL |
| `reversal_journal_voucher_id` | `int` | NULL |
| `reversed_journal_voucher_id` | `int` | NULL |
| `row_version` | `rowversion` | NOT NULL |

### `JournalEntryLine`

| Column | SQL Server type | Nullability |
|---|---|---|
| `id` | `int` | NOT NULL, primary key |
| `journal_entry_id` | `int` | NOT NULL |
| `account_id` | `int` | NOT NULL |
| `reference_type` | `nvarchar(max)` | NULL |
| `reference_id` | `int` | NULL |
| `debit` | `decimal(18,2)` | NOT NULL |
| `credit` | `decimal(18,2)` | NOT NULL |

### `JournalVoucherAudits`

| Column | SQL Server type | Nullability |
|---|---|---|
| `Id` | `int` | NOT NULL, primary key |
| `JournalEntryId` | `int` | NOT NULL |
| `Action` | `nvarchar(32)` | NOT NULL |
| `OccurredAtUtc` | `datetime2` | NOT NULL; default `SYSUTCDATETIME()` |
| `ActorId` | `nvarchar(200)` | NULL |
| `Details` | `nvarchar(max)` | NULL |

## Relationships

- `ProductMetadata.parent_id` references `ProductMetadata.Id` (self-referencing parent/children); deletion is restricted.
- `GlAccounts.parent_acc_id` references `GlAccounts.Id` (self-referencing parent/child accounts); deletion is restricted.
- `TaxTreatment.purchase_gl_id` and `sales_gl_id` each reference `GlAccounts.Id`; deletion is restricted.
- `debtors.ar_control_account_id` and `creditors.ap_control_account_id` reference `GlAccounts.Id`; deletion is restricted.
- `product_uoms.product_id` references `ProductMetadata.Id`, and `product_uoms.uom_id` references `uoms.id`; both deletes are restricted.
- `bill_details.product_id` references `ProductMetadata.Id`; `product_uom_id` references `product_uoms.id`; `uom_id` references `uoms.id`; optional `tax_id` references `TaxTreatment.Id`; optional `account_id` references `GlAccounts.Id`. These deletes are restricted.
- `bill_details(doc_id, document_type)` references the alternate key `bill_header(id, document_type)`. Source references use `ref_id/ref_type` to reference a header and `ref_detail_id/ref_id/ref_type` to reference a detail with matching document identity.
- `purchase_order_header(bill_header_id, document_type)` references `bill_header(id, document_type)` as a one-to-one extension. Its document type is constrained to `PO`.
- `JournalEntryLine.journal_entry_id` references `JournalEntries.id` with cascade delete; `account_id` references `GlAccounts.Id` with restricted delete.
- `JournalVoucherAudits.JournalEntryId` references `JournalEntries.id` with cascade delete.
- `JournalEntries.reversal_journal_voucher_id` and `reversed_journal_voucher_id` are self-references with restricted delete.
- `Products.sales_gl_id`, `purchase_gl_id`, `inventory_gl_id`, and `cogs_gl_id` are nullable references to `GlAccounts.Id`; all use restricted delete.
- `Products.group_code`, `brand_code`, `sub_group_code`, `tax_code`, and `uom` are scalar values without foreign keys to metadata, tax treatment, or UOM tables.
- **Replacement status:** `Product` is the intended replacement for `ProductMetadata`, but the transition is incomplete. `Products.id` is a GUID, while bill details and `product_uoms` still reference the integer-keyed `ProductMetadata` entity. There is no current FK from `Products` to `ProductMetadata`; the legacy table/API remain until data and dependent relationships are migrated.

## Indexes, uniqueness, defaults, and checks

- Unique indexes: `ProductMetadata.Code`, `Products.product_code`, `TaxTreatment.code`, `debtors.debtor_code`, `creditors.creditor_code`, and `uoms.code`.
- `TaxRegime.CodeType` has a filtered unique index for active rows (`is_active = 1`), limiting each code type to one active regime.
- `product_uoms` has a unique `(product_id, uom_id)` index and a check requiring `conversion_factor > 0`.
- `bill_header.document_number` has a unique index; `(id, document_type)` is an alternate key.
- `bill_details` has indexes on document, source reference, product, product UOM, and source detail. It has an alternate key on `(id, doc_id, document_type)`.
- `purchase_order_header` has a unique index on `(bill_header_id, document_type)`.
- `JournalEntries.entry_number` is unique. Filtered unique indexes protect non-null reversal-link columns. `row_version` is SQL Server rowversion.
- `JournalEntryLine` has a check requiring non-negative debit and credit values and exactly one positive side per line. Total journal balance is validated in application code, not by a database aggregate constraint.
- `TaxTreatment` requires different purchase and sales GL account IDs.
- `bill_header` checks require a positive exchange rate, positive contact ID, and due date on or after document date.
- `bill_details` checks require positive quantity and UOM quantity, discount and tax rates between 0 and 100, a complete `(ref_id, ref_type)` pair, no same-type source/target reference, and a source detail only when a source document is present.
- `purchase_order_header` requires `document_type = 'PO'`.
- `Products` defaults flags to `false` except `is_active` (`true`), prices to zero, `id` to `NEWID()`, and `created_at` to `SYSUTCDATETIME()`.
- `JournalEntries` defaults status to `DRAFT` and created/updated timestamps to `SYSUTCDATETIME()`.
- Entity property initializers are not necessarily SQL defaults. The list above contains the defaults configured in the EF model or migration.

## Migration history

Migration files in the repository record these schema milestones:

| Date | Migration(s) | Summary |
|---|---|---|
| 2026-05-16 | `ProductMetadata` | Initial product metadata table. |
| 2026-05-19 | `productmetadata-type-convert-tostring`; `productmetadata-add-column-code` | Store metadata type as text and add code. |
| 2026-06-08 | `add-isdelete-column-productmetadata` | Add metadata deletion flag. |
| 2026-06-10 | `remove-name-column-producmetadata` | Remove the redundant name column. |
| 2026-06-15 | `add-taxcodesetup-taxcodehistory-migration`; `add-audit-fields-of-taxcodesetup` | Add the earlier tax setup/history schema and audit dates. |
| 2026-06-16 | `add-gl-account-table-migration`; `change-glaccount-table-name-to-glaccounts` | Add GL accounts and rename their table. |
| 2026-06-17 | `remove-tax-account-id-introduce-dual-account-id` | Replace one tax account reference with purchase and sales account references. |
| 2026-06-28 | `add-taxtreatment-taxregime-glaccounts`; `change-codetype-tostring` | Introduce tax treatment/regime tables and string code types; retire earlier tax setup/history structures. |
| 2026-11-28 | `AddUniqueActiveTaxRegimePerCodeType` | Enforce one active regime per code type. |
| 2026-11-30 | `AddJournalEntryTables` | Add journal entries, lines, and voucher audits. |
| 2026-12-02 | `create-debtor-creditor` | Add debtor and creditor master tables. |
| 2026-12-18 | `AddBillDetails`; `AddBillDetailReferenceFields`; `AddBillHeaderAndPOHeader` | Add UOM/bill-detail schema, source references, bill headers, and PO header extension. |
| 2026-12-20 | `AddProductTable` | Add the GUID-keyed `Products` table. Applied to the local Compose database during this task. |
| 2026-12-20 | `AddCategoryCodeToProducts` | Add nullable `category_code` to `Products`. Applied to the local Compose database during this task. |
| 2026-12-21 | `AddProductGlAccountForeignKeys` | Add indexes and foreign-key constraints for product Sales and Purchase GL IDs. Application to a database has not been verified. |

The migration files and model snapshot do not reveal which migrations have been applied to a particular database. Check that database's `__EFMigrationsHistory` before making deployment or rollback decisions.

## Proposed or incomplete structures

No separate payment, stock-movement, inventory-valuation, reconciliation, or reporting tables are present in the current model snapshot. Completing the Product replacement requires migrating ProductMetadata data and dependent bill-detail/UOM relationships before dropping the legacy structure. These are gaps or future design work, not existing database structures.
