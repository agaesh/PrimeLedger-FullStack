# Accounting Workflow

This document distinguishes implemented setup and transaction behavior from accounting flows that are not yet automated. The API currently validates and calculates commercial documents and supports manually entered journal vouchers, but it does not create a journal voucher when an invoice is posted.

## 1. Product and GL account configuration

### GL accounts

`GlAccounts` stores account code/name, account type, normal balance, active state, posting eligibility, and an optional parent account. The hierarchy is self-referencing, and deleting an account that is referenced as a parent is restricted. Debtors and creditors also carry AR/AP control-account references.

Journal-entry lines reference a GL account. The bill-detail service checks that an optional assigned account exists, is active, and allows posting. The manual journal workflow has a database FK to the GL account; its posting validation focuses on line shape and debit/credit balance.

### Product accounting fields

The current branch contains a `Product` model with optional `sales_gl_id`, `purchase_gl_id`, `inventory_gl_id`, and `cogs_gl_id`, plus selling and cost prices. All four nullable GL IDs have restrictive foreign keys to `GlAccounts`, and `product_code` has a unique index. The `AddProductGlAccountForeignKeys` migration adds the Sales and Purchase constraints;

`Product` is intended to replace `ProductMetadata`, but this migration is incomplete: bill details still reference the legacy entity by integer ID, while Product uses a GUID ID. The legacy entity and table remain in the current implementation. Therefore product GL assignments are configuration data, not evidence that invoice lines will post to those accounts.

## 2. Tax configuration

`TaxTreatment` stores a tax code, description, type, rate, purchase GL account, and sales GL account. Both GL account references are required and restrictive; a database check and service validation prevent the purchase and sales account identifiers from being the same.

`TaxRegime` stores a code type, effective dates, active state, and audit fields. A filtered unique index allows at most one active regime per code type. The current model does not link a tax regime directly to a bill detail or automatically select a regime based on document date.

Bill details may reference a tax treatment. The service checks that the treatment exists and that its rate is between 0 and 100, then copies the rate to the line for calculation.

## 3. Purchase, sales, and invoice document workflow

`BillHeader` represents document types `PO`, `SO`, and `INV`. It contains document number/date, optional due date and reference, contact ID, status text, currency, exchange rate, inclusive/exclusive line amount mode, totals, and remarks. `POHeader` is a one-to-one extension used only for `PO` documents.

### Header validation

The bill-header service:

- Requires a valid document type, document number, document date, status, three-character currency code, positive exchange rate, and positive contact ID.
- Rejects due dates earlier than the document date.
- Rejects duplicate document numbers; the database also has a unique index on the document number.
- Requires an active creditor for `PO`, an active debtor for `SO`, and an active debtor or creditor for `INV`.
- Requires the details collection to be present when creating a header.

The `status` value is stored as a bounded string. The service does not enforce a defined invoice status-transition workflow; accepting or updating a status is not equivalent to approving or posting an invoice.

### Detail validation and references

The bill-detail service:

- Requires positive quantity, non-negative amount, and a discount rate from 0 to 100.
- Requires an active `ProductMetadata` record, active UOM, and active `ProductUom` mapping that belongs to the selected product/UOM pair.
- Requires a positive UOM conversion factor.
- Validates optional tax treatment and optional GL account; an assigned line GL account must exist, be active, and allow posting.
- Requires source reference ID and type together. If a source detail is specified, it must belong to the referenced source document.
- Allows conversion into an `INV` from a `PO` or `SO`; `PO` and `SO` cannot be created as conversions from another document under the current conversion rules.

The database has composite keys and foreign keys for header/detail and source-document references, plus checks for reference-pair consistency, positive quantities, and percentage ranges.

### Amount calculation

For each line, the calculator first computes:

```text
gross = quantity × unit amount
discount = round(gross × discount rate / 100, 4)
after discount = gross - discount
```

For `EXCLUSIVE` line amounts:

```text
subtotal = after discount
tax = round(subtotal × tax rate / 100, 4)
subtotal including tax = subtotal + tax
```

For `INCLUSIVE` line amounts:

```text
subtotal = round(after discount / (1 + tax rate / 100), 4)
tax = after discount - subtotal
subtotal including tax = after discount
```

Money and base quantity are rounded to four decimal places using midpoint rounding away from zero. Base quantity is the entered quantity multiplied by the UOM conversion factor. Header subtotal, discount, tax, and total are sums of non-deleted detail values.

These are validation and calculation behaviors. The bill API does not currently implement a full purchase/sales invoice posting state machine or an automatic accounting posting operation.

## 4. Manual journal voucher workflow

Journal vouchers are created independently of bill documents. The service sets new entries to `Draft`, clears posting/reversal fields, and the repository assigns a number in the `JV-<year>-<sequence>` format.

The implemented lifecycle is:

```mermaid
stateDiagram-v2
    [*] --> Draft
    Draft --> Submitted: submit (validates balance)
    Draft --> Cancelled: cancel
    Submitted --> Approved: approve
    Submitted --> Rejected: reject
    Rejected --> Draft: return to draft
    Approved --> Posted: post (validates balance)
    Posted --> Reversed: reverse original
    Reversed --> [*]
    Cancelled --> [*]
```

Posting validation requires at least two lines; each line must have a positive debit or a positive credit, but not both; and total debits must equal total credits. The database additionally constrains each line to non-negative amounts with exactly one positive side. The aggregate equality check is application logic, not a database constraint.

The repository records audit rows for create, update, transition, and reversal operations. Draft deletion removes the draft. Reversal creates a new entry with debit and credit values swapped, marks the original as reversed, and stores links between the two entries. Journal writes and transitions use relational transactions; the database uses a rowversion column for concurrency tracking.

## 5. Automatic posting status

**Automatic Journal Voucher generation from purchase or sales invoices is not implemented.** The current bill-header/detail services do not call the journal-entry service, and invoice document creation or status updates do not debit or credit the ledger. Product GL assignments and tax-treatment GL accounts are not automatically used to create journal lines.

The following entries are illustrative accounting outcomes, not generated by current invoice code:

```text
Purchase invoice (illustrative)
  Dr Inventory or Expense           net amount
  Dr Purchase/Input Tax             tax amount
      Cr Accounts Payable           invoice total

Sales invoice (illustrative)
  Dr Accounts Receivable            invoice total
      Cr Sales Revenue              net amount
      Cr Sales/Output Tax            tax amount
```

The manual journal-voucher API can store balanced debit and credit lines entered by a caller. It does not currently derive these lines from bill details, tax treatment, debtor/creditor control accounts, or Product GL configuration.

## 6. Work required for an end-to-end accounting flow

The following are planned capabilities, not currently implemented end-to-end:

1. Define and enforce invoice lifecycle states, including authorization and posting eligibility.
2. Integrate the Product/UOM model used by bill details with the new Product entity.
3. Define account-selection rules for sales, purchases, inventory, COGS, tax, AR, and AP.
4. Generate journal lines and post the invoice and voucher atomically, with idempotency and audit behavior.
5. Add reversal/correction behavior for posted source documents and verify linked balances.
6. Add end-to-end tests that demonstrate the document-to-journal-to-ledger behavior.
