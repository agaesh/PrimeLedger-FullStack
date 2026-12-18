# BillDetails Agent Guidance

## Scope

Implement commercial document line items for Purchase Orders (PO), Sales Orders (SO),
Purchase Invoices, and Sales Invoices (INV). GRN and inventory receiving are excluded.

## Architecture

- Follow the existing ASP.NET Core clean-layer structure:
  `API -> Application/Interface -> Application/Service -> Infrastructure/Repositories -> Domain`.
- Reuse `AppDbContext`, `ProductMetadata`, `TaxTreatment`, and `GlAccount`.
- Use DTO types in `PrimeLedger.Shared/DTO`.
- Use SQL Server EF Core migrations and existing DI conventions.

## Domain and database rules

- Add `BillDetail` with `bill_details` snake_case columns.
- `DocId` is an external commercial document identifier; this repository has no PO/SO/INV
  header entity yet. Do not add a foreign key or invent a document hierarchy.
- `DocType`, `RefType`, and `RefId` are optional loose reference metadata. They have no
  foreign-key relationships and must not trigger reference lookups.
- `DocType` and `RefType` are nullable strings with a 50-character limit. `RefId` is
  nullable and, when supplied, must be greater than zero.
- Use `DocumentType` to distinguish `PO`, `SO`, `INV`.
- Add the minimal `Uom` and `ProductUom` entities required for the conversion dependency.
- `UomQuantity` is a snapshot. Never recalculate historical line quantities from the
  current `ProductUom` configuration.
- Use `decimal`, explicit precision, and server-side calculations. Never accept client
  calculated discount, tax, subtotal, or base quantity values.

## Validation

- Product, tax treatment, account, UOM, and ProductUOM references must exist where used.
- ProductUom must belong to both the selected product and UOM and must be active.
- Quantity must be greater than zero.
- UOM quantity and base quantity must be positive.
- Discount and tax rates must be between 0 and 100.
- Description and remarks must not exceed 500 and 1000 characters.

## Calculations

- GrossAmount = Quantity * Amount
- DiscountAmount = GrossAmount * DiscountRate / 100
- Subtotal = GrossAmount - DiscountAmount
- TaxAmount = Subtotal * TaxRate / 100
- SubtotalInclTax = Subtotal + TaxAmount
- BaseQuantity = Quantity * UomQuantity

Round money to 2 decimal places and quantity fields to their configured EF precision,
using `decimal` and `MidpointRounding.AwayFromZero`.

## Verification

- Build `PrimeAPI` and `PrimeTest`.
- The document-line GET endpoint accepts `pageNumber` and `pageSize` and returns
  `PagedResult<BillDetailDto>`, matching existing collection endpoint conventions.
- Add focused service/repository tests for conversion, mismatch, historical snapshots,
  discounts, taxes, and PO/SO/INV document types.
- Generate and inspect an `AddBillDetails` migration. Do not claim success without the
  migration files and model snapshot being generated.
