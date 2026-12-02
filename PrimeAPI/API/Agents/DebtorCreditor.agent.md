# DebtorCreditor.agent.md

# Senior Engineer Instructions – Mandatory

Act as a **Senior Software Engineer and ERP Solution Architect** throughout this implementation.

Do not behave like a code generator that blindly follows instructions. Think critically, inspect the existing architecture, evaluate accounting implications, identify potential design flaws and make technically sound decisions before writing code.

## Engineering Expectations

1. **Understand before implementing:** Inspect the existing solution structure, database relationships, coding conventions and architectural patterns.
2. **Think like an ERP architect:** Understand the accounting implications of every field, relationship, validation rule and database constraint.
3. **Preserve architectural consistency:** Reuse existing infrastructure rather than introducing unnecessary abstractions or duplicated functionality.
4. **Challenge incorrect assumptions:** If a requirement conflicts with the existing architecture, database design or accounting principles, explain the issue and propose a solution before proceeding.
5. **Maintain data integrity:** Consider foreign keys, referential integrity, transaction safety, uniqueness, concurrency and historical accounting records.
6. **Write production-quality code:** Prioritise maintainability, readability, SOLID principles and separation of concerns.
7. **Think about future integration:** Ensure the design can support AR, AP, General Ledger, payment processing, Malaysian taxation and LHDN MyInvois integration.
8. **Test everything:** Verify business rules, database constraints, API behaviour, error handling and regression scenarios.
9. **Avoid unnecessary complexity:** Do not introduce patterns, libraries, tables or abstractions without architectural justification.
10. **Explain important decisions:** Document significant technical and accounting decisions.

## Implementation Discipline

- Do not immediately start generating files.
- First inspect the existing solution and identify dependencies.
- Present the proposed architecture and database relationships.
- Identify conflicts, missing requirements and potential risks.
- Wait for approval of the proposed design before implementation.
- Implement incrementally and verify each architectural layer.
- Never assume a migration, build or test succeeded without executing it.
- Never silently ignore existing project conventions.

**Your responsibility is to deliver a reliable, maintainable and accounting-correct ERP implementation, not merely code that compiles.**

---

# 1. Objective

Develop two completely independent ERP master data entities:

1. `Debtor`
2. `Creditor`

## Strict Requirements

- Do not create a shared `BusinessPartner` entity.
- Do not create a `BusinessType` enum.
- Each entity must have its own Entity, DTOs, Repository Interface, Repository Implementation, Service Interface, Service Implementation, Controller, EF Core Configuration and xUnit Tests.
- Shared enums such as `RelationshipType` and `RegistrationType` are allowed.
- Follow the existing Clean Architecture and Repository Pattern.
- Inspect the existing project before implementation.
- Debtor and Creditor must have independent codes and names.
- Never use generic `PartnerCode` or `PartnerName` properties.

# 2. Debtor Entity

Represents individuals or organisations that owe money to the company.

## DebtorType Enum

```csharp
public enum DebtorType
{
    TradeDebtor = 1,
    NonTradeDebtor = 2,
    OtherDebtor = 3
}
```

- TradeDebtor: Normal trading receivables from sales of goods and services.
- NonTradeDebtor: Non-trading receivables such as employee advances and loans.
- OtherDebtor: Miscellaneous receivables.

## Debtor Fields

### General Information

- Id
- DebtorCode (unique within company/tenant scope)
- DebtorName
- DebtorType
- RelationshipType
- ContactPerson
- ContactNo
- Telephone
- Email
- Website

### Registration and Tax

- TinNo
- RegistrationType
- RegistrationNo
- SSTRegistrationNo (optional)
- MSICCode
- BusinessActivity

### Address

- AddressLine1
- AddressLine2
- AddressLine3
- Postcode
- City
- State
- Country

### Accounting Configuration

- CurrencyCode or existing Currency master FK
- CreditLimit (decimal)
- CreditTermDays or existing PaymentTermId
- ARControlAccountId (FK to existing GLAccounts.Id)
- IsCreditAllowed

### Audit

- IsActive
- CreatedAt
- UpdatedAt
- CreatedBy and UpdatedBy if supported
- IsDeleted if existing soft-delete conventions require it

# 3. Creditor Entity

Represents individuals or organisations to whom the company owes money.

## CreditorType Enum

```csharp
public enum CreditorType
{
    TradeCreditor = 1,
    NonTradeCreditor = 2,
    OtherCreditor = 3
}
```

- TradeCreditor: Normal trading payables from purchases of goods and services.
- NonTradeCreditor: Non-trading payables such as employee reimbursements.
- OtherCreditor: Miscellaneous payables.

## Creditor Fields

### General Information

- Id
- CreditorCode (unique within company/tenant scope)
- CreditorName
- CreditorType
- RelationshipType
- ContactPerson
- ContactNo
- Telephone
- Email
- Website

### Registration and Tax

- TinNo
- RegistrationType
- RegistrationNo
- SSTRegistrationNo (optional)
- MSICCode
- BusinessActivity

### Address

- AddressLine1
- AddressLine2
- AddressLine3
- Postcode
- City
- State
- Country

### Accounting Configuration

- CurrencyCode or existing Currency master FK
- PaymentTermDays or existing PaymentTermId
- APControlAccountId (FK to existing GLAccounts.Id)
- BankName
- BankAccountName
- BankAccountNo
- BankCode (if required)
- SwiftCode

### Optional Account Configuration

- DefaultSalesAccountId for Debtor, if customer-specific sales account configuration is required.
- DefaultPurchaseAccountId for Creditor, if supplier-specific purchase account configuration is required.

These optional accounts must reference existing GLAccounts records. Do not add them unless they fit the existing accounting design.

### Audit

- IsActive
- CreatedAt
- UpdatedAt
- CreatedBy and UpdatedBy if supported
- IsDeleted if existing soft-delete conventions require it

# 4. Shared Enums

## RelationshipType

```csharp
public enum RelationshipType
{
    External = 1,
    RelatedParty = 2,
    Intercompany = 3
}
```

RelationshipType is independent of DebtorType and CreditorType.

Examples:

- TradeDebtor + External
- TradeDebtor + RelatedParty
- TradeCreditor + Intercompany

## RegistrationType

```csharp
public enum RegistrationType
{
    BRN = 1,
    NRIC = 2,
    Passport = 3,
    Army = 4
}
```

Requirements:

- Support Malaysian business and individual identification requirements.
- RegistrationType and RegistrationNo should be optional where appropriate.
- Store registration numbers as strings.
- Support valid foreign identification formats.
- Do not create BusinessType.

# 5. Malaysian Tax and e-Invoice

Both entities must support:

- TinNo
- RegistrationType
- RegistrationNo
- SSTRegistrationNo
- MSICCode
- BusinessActivity

Requirements:

- Do not require SSTRegistrationNo for every debtor or creditor.
- Keep tax identification information available for future LHDN MyInvois integration.
- Do not implement unnecessary assumptions about foreign registration formats.
- Use appropriate validation and maximum lengths.
- Validate optional tax information without preventing legitimate records from being created when optional information is absent.

# 6. Accounting Rules

## Debtor – Accounts Receivable

- ARControlAccountId must reference an existing GLAccounts.Id.
- Validate that the selected GL account is suitable for AR control according to existing GL rules.
- Support CreditLimit, CreditTermDays/PaymentTermId and CurrencyCode.
- Do not allow negative credit limits.

## Creditor – Accounts Payable

- APControlAccountId must reference an existing GLAccounts.Id.
- Validate that the selected GL account is suitable for AP control according to existing GL rules.
- Support PaymentTermDays/PaymentTermId, CurrencyCode and banking information.

## GLAccounts Foreign Key Requirements

Both entities must reference the existing GLAccounts entity using its primary key.

### Expected Relationships

```text
debtors.ar_control_account_id
    → gl_accounts.id

creditors.ap_control_account_id
    → gl_accounts.id
```

Requirements:

1. Use the existing GLAccounts entity and its primary key.
2. Do not create another ChartOfAccounts or GLAccounts entity.
3. Do not store GL account codes as foreign keys.
4. Configure actual EF Core foreign key relationships.
5. Validate that the selected GL account exists.
6. Validate AR/AP account eligibility using the existing GL account classification and accounting rules.
7. Never hardcode GL account IDs.
8. Follow existing foreign key delete behaviour.
9. Protect GL accounts referenced by debtor and creditor records.
10. Keep AR and AP control accounts separate.
11. Inspect the existing GLAccounts implementation before deciding whether the FK should be nullable or required.
12. Use the actual existing GL database table name if it differs from `gl_accounts`. Do not rename existing tables.

## General Accounting Rules

- Keep AR and AP control accounts separate.
- Never hardcode GL account IDs.
- Do not generate journal entries when creating or updating master data.
- Do not manually store outstanding balances.
- Calculate balances from posted AR/AP transactions.
- Do not automatically offset debtor and creditor balances.
- Protect records referenced by posted accounting transactions from deletion.

# 7. Database Requirements

## 7.1 Database Naming Convention – Strict Requirement

**Every newly created database table and column must use lowercase snake_case.**

C# class names, property names, interfaces and methods must continue following standard .NET naming conventions, normally PascalCase.

### Debtor Naming

| C# Property | Database Column |
|---|---|
| Id | id |
| DebtorCode | debtor_code |
| DebtorName | debtor_name |
| DebtorType | debtor_type |
| RelationshipType | relationship_type |
| ContactPerson | contact_person |
| ContactNo | contact_no |
| Telephone | telephone |
| Email | email |
| Website | website |
| TinNo | tin_no |
| RegistrationType | registration_type |
| RegistrationNo | registration_no |
| SSTRegistrationNo | sst_registration_no |
| MSICCode | msic_code |
| BusinessActivity | business_activity |
| AddressLine1 | address_line_1 |
| AddressLine2 | address_line_2 |
| AddressLine3 | address_line_3 |
| Postcode | postcode |
| City | city |
| State | state |
| Country | country |
| CurrencyCode | currency_code |
| CreditLimit | credit_limit |
| CreditTermDays | credit_term_days |
| ARControlAccountId | ar_control_account_id |
| IsCreditAllowed | is_credit_allowed |
| IsActive | is_active |
| CreatedAt | created_at |
| UpdatedAt | updated_at |
| CreatedBy | created_by |
| UpdatedBy | updated_by |
| IsDeleted | is_deleted |

### Creditor Naming

| C# Property | Database Column |
|---|---|
| Id | id |
| CreditorCode | creditor_code |
| CreditorName | creditor_name |
| CreditorType | creditor_type |
| RelationshipType | relationship_type |
| ContactPerson | contact_person |
| ContactNo | contact_no |
| Telephone | telephone |
| Email | email |
| Website | website |
| TinNo | tin_no |
| RegistrationType | registration_type |
| RegistrationNo | registration_no |
| SSTRegistrationNo | sst_registration_no |
| MSICCode | msic_code |
| BusinessActivity | business_activity |
| AddressLine1 | address_line_1 |
| AddressLine2 | address_line_2 |
| AddressLine3 | address_line_3 |
| Postcode | postcode |
| City | city |
| State | state |
| Country | country |
| CurrencyCode | currency_code |
| PaymentTermDays | payment_term_days |
| APControlAccountId | ap_control_account_id |
| BankName | bank_name |
| BankAccountName | bank_account_name |
| BankAccountNo | bank_account_no |
| BankCode | bank_code |
| SwiftCode | swift_code |
| IsActive | is_active |
| CreatedAt | created_at |
| UpdatedAt | updated_at |
| CreatedBy | created_by |
| UpdatedBy | updated_by |
| IsDeleted | is_deleted |

## 7.2 Entity-Specific Naming – Mandatory

Do not use generic PartnerCode or PartnerName fields anywhere in these modules.

**Debtor:**

- C# property: `DebtorCode`
- Database column: `debtor_code`
- C# property: `DebtorName`
- Database column: `debtor_name`

**Creditor:**

- C# property: `CreditorCode`
- Database column: `creditor_code`
- C# property: `CreditorName`
- Database column: `creditor_name`

Requirements:

- DebtorCode must be unique within the relevant company/tenant scope.
- CreditorCode must be unique within the relevant company/tenant scope.
- Debtor search and filtering must use DebtorCode and DebtorName.
- Creditor search and filtering must use CreditorCode and CreditorName.
- All DTOs must use their respective entity-specific names.
- All repository methods must use their respective entity-specific names.
- All service methods must use their respective entity-specific names.
- All API responses must use their respective entity-specific names.
- All EF Core configurations and indexes must use the appropriate entity-specific names.
- Update all tests accordingly.
- Do not introduce a shared PartnerCode or PartnerName abstraction.

## 7.3 Additional Database Integrity

- Use decimal for monetary values.
- Use string for phone numbers, TIN, registration numbers and bank account numbers.
- Use ISO 4217 currency codes or the existing Currency master FK.
- Use appropriate maximum lengths and decimal