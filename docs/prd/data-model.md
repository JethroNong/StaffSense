# Staff Sense Data Model (Draft)

## 1. Overview
This document outlines the core relational entities and relationships for the Staff Sense platform. The schema is organized around five bounded contexts:

1. **Tenant & Company** – provisioning, organizational hierarchy, consultants, public holidays.
2. **Employee** – employee master data, emergency contacts, schedules, user accounts.
3. **Compliance** – document categories/types, employee documents, alerts, audit trails.
4. **Leave** – leave types, balances, rules, applications, capacity constraints.
5. **Billing & Commissions** (phase 2+) – billing configuration, staff snapshots, invoices, consultant commissions.

Each context is designed for multi-tenant operation, with tenant isolation achieved either through separate databases per tenant or shared tables using a `TenantId` (GUID) column. All tables include standard metadata columns: `CreatedAt`, `CreatedBy`, `ModifiedAt`, `ModifiedBy`, `IsActive` (soft delete), and `RowVersion` for optimistic concurrency.

---

## 2. Entity Reference Tables

### 2.1 Company & Tenant Context

| Entity | Key Fields | Relationships | Notes |
| --- | --- | --- | --- |
| `Tenant` | `TenantId` (PK, GUID), `Name`, `NormalizedName`, `Status`, `PrimaryDomain`, `Region`, `Timezone` | 1→1 `Company`; 1→Many `TenantSetting`, `TenantConnection`, `TenantFeatureFlag` | Populated via Orchard Shell settings. |
| `Company` | `CompanyId` (PK), `TenantId` (FK), `TradingName`, `RegisteredName`, `RegistrationNumber`, `VatNumber`, `BillingTier`, `PaymentMethod` | 1→Many `Group`, `CompanyConsultant`, `CompanyPolicy`, `PublicHoliday` | Business profile per tenant. |
| `Group` | `GroupId` (PK), `CompanyId` (FK), `Name`, `ParentGroupId` (nullable), `MinCapacityPercent` | Many→Many `Employee` via `EmployeeGroup`; 1→Many `LeaveRule`, `GroupManager` | Supports hierarchy via `ParentGroupId`. |
| `GroupManager` | Composite PK (`GroupId`, `EmployeeId`), `IsPrimary` | FK to `Group`, FK to `Employee` | Allows multiple managers per group. |
| `Consultant` | `ConsultantId` (PK), `Name`, `Email`, `Phone`, `BaseCommissionPct`, `FinderFeeEligible` | Many→Many `Company` via `CompanyConsultant` | Managed centrally; optional multi-company association. |
| `CompanyConsultant` | `CompanyConsultantId` (PK), `CompanyId` (FK), `ConsultantId` (FK), `CommissionPctOverride`, `AssignedOn` | | Tracks consultant assignments. |
| `PublicHoliday` | `PublicHolidayId` (PK), `CompanyId` (FK, nullable), `CountryCode`, `Region`, `Date`, `Name`, `IsRecurring` | | Company-specific overrides if `CompanyId` populated; otherwise global lookup. |
| `CompanyPolicy` | `CompanyPolicyId` (PK), `CompanyId` (FK), `PolicyType`, `Version`, `EffectiveFrom`, `EffectiveTo`, `JsonPayload` | | Stores serialized policy configs (e.g., compliance categories toggle). |

### 2.2 Employee Context

| Entity | Key Fields | Relationships | Notes |
| --- | --- | --- | --- |
| `Employee` | `EmployeeId` (PK), `CompanyId` (FK), `EmployeeNumber`, `FirstName`, `LastName`, `PreferredName`, `Email`, `Phone`, `DateOfBirth`, `Nationality`, `IdNumber`, `EmploymentType`, `StartDate`, `EndDate`, `PrimaryGroupId` (FK), `ManagerId` (FK→Employee) | Many→Many `Group` via `EmployeeGroup`; 1→Many `EmergencyContact`, `WorkSchedule`, `EmployeeDocument`, `LeaveBalance`, `LeaveApplication`, `UserAccount` | Primary record; include status fields (`EmploymentStatus`). |
| `EmployeeGroup` | Composite PK (`EmployeeId`, `GroupId`), `AssignmentType` (Primary/Secondary), `AssignedOn` | | Supports multi-group membership. |
| `EmergencyContact` | `EmergencyContactId` (PK), `EmployeeId` (FK), `Name`, `Relationship`, `Phone`, `AltPhone`, `Email` | | |
| `WorkSchedule` | `WorkScheduleId` (PK), `EmployeeId` (FK), `DayOfWeek`, `ScheduleType` (Full, Half, Off), `StartTime`, `EndTime` | | Supports flexible schedules. |
| `UserAccount` | `UserAccountId` (PK), `EmployeeId` (FK), `IdentityProvider` (AzureAD/Local), `ExternalUserId`, `IsLoginEnabled`, `LastLoginAt` | | Mirrors identity state; local accounts optional. |
| `EmployeeHighlight` | `EmployeeHighlightId` (PK), `EmployeeId` (FK), `HighlightType` (Birthday, Tenure), `Date` | | For dashboard callouts. |

### 2.3 Compliance Context

| Entity | Key Fields | Relationships | Notes |
| --- | --- | --- | --- |
| `DocumentCategory` | `DocumentCategoryId` (PK), `CompanyId` (FK), `Name`, `Description`, `ActiveFrom`, `ActiveTo` | 1→Many `DocumentType` | |
| `DocumentType` | `DocumentTypeId` (PK), `DocumentCategoryId` (FK), `Name`, `Description`, `IsRequired`, `ImportanceLevel` (1-3), `HasExpiry`, `DefaultExpiryMonths`, `TemplateBlobUrl`, `RegionScope` | 1→Many `DocumentRequirement`, `EmployeeDocument` | Region scope handles multi-region policies. |
| `DocumentRequirement` | `DocumentRequirementId` (PK), `DocumentTypeId` (FK), `GroupId` (FK, nullable), `Region`, `EmploymentType`, `IsMandatory` | | Allows conditional rules (group, region). |
| `EmployeeDocument` | `EmployeeDocumentId` (PK), `EmployeeId` (FK), `DocumentTypeId` (FK), `Status` (Missing, PendingReview, Valid, ExpiringSoon, Expired, Rejected), `FileBlobUrl`, `FileChecksum`, `UploadedByUserId`, `UploadedAt`, `ExpiryDate`, `ReviewedByUserId`, `ReviewedAt`, `Notes` | 1→Many `EmployeeDocumentAudit` | Core compliance artifact. |
| `EmployeeDocumentAudit` | `EmployeeDocumentAuditId` (PK), `EmployeeDocumentId` (FK), `ActionType`, `ActionBy`, `ActionAt`, `MetadataJson` | | Immutable log history. |
| `ComplianceAlert` | `ComplianceAlertId` (PK), `EmployeeId` (FK), `DocumentTypeId` (FK), `AlertLevel` (Info/Warning/Critical), `TriggeredAt`, `Message`, `ResolvedAt`, `ResolvedBy` | | Drives notification system. |

### 2.4 Leave Context

| Entity | Key Fields | Relationships | Notes |
| --- | --- | --- | --- |
| `LeaveType` | `LeaveTypeId` (PK), `CompanyId` (FK), `Name`, `Code`, `DefaultAnnualDays`, `AccrualFrequency` (Monthly/Yearly), `AccrualRate`, `MaxCarryOverDays`, `CarryOverExpiryMonth`, `RequiresProof`, `ColorCode` | 1→Many `LeaveBalance`, `LeaveApplication` | |
| `LeaveBalance` | `LeaveBalanceId` (PK), `EmployeeId` (FK), `LeaveTypeId` (FK), `Year`, `AccruedDays`, `TakenDays`, `PendingDays`, `AdjustedDays`, `CarryOverDays` | | Supports multi-year tracking. |
| `LeaveRule` | `LeaveRuleId` (PK), `GroupId` (FK), `EffectiveFrom`, `EffectiveTo`, `MinCapacityPercent`, `MaxConcurrent` | | Group-level capacity rules. |
| `LeaveApplication` | `LeaveApplicationId` (PK), `EmployeeId` (FK), `LeaveTypeId` (FK), `StartDate`, `EndDate`, `TotalDays`, `Status` (Pending, AutoApproved, Approved, Denied, Cancelled), `DecisionReason`, `RequestedAt`, `DecidedAt`, `DecidedByUserId`, `ProofBlobUrl`, `EscalationLevel`, `CapacityImpactPercent` | 1→Many `LeaveApplicationLog` | Stores request lifecycle. |
| `LeaveApplicationLog` | `LeaveApplicationLogId` (PK), `LeaveApplicationId` (FK), `LogType`, `LoggedAt`, `LoggedBy`, `PayloadJson` | | Timeline for status changes, escalations. |
| `CapacitySnapshot` | `CapacitySnapshotId` (PK), `GroupId` (FK), `SnapshotDate`, `RequiredCapacityPercent`, `ActualCapacityPercent`, `Notes` | | For readiness reporting & audits. |

### 2.5 Billing & Commissions Context (Phase 2+)

| Entity | Key Fields | Relationships | Notes |
| --- | --- | --- | --- |
| `BillingConfig` | `BillingConfigId` (PK), `CompanyId` (FK), `BillingTier`, `BaseRate`, `BaseStaffThreshold`, `BracketJson`, `DiscountPercent`, `PaymentMethod` | | Stores pricing rules. |
| `MonthlyStaffSnapshot` | `MonthlyStaffSnapshotId` (PK), `CompanyId` (FK), `YearMonth`, `ActiveStaffCount`, `CapturedAt`, `Source` | 1→Many `BillingRecord` (one per cycle) | Deterministic staffing baseline. |
| `BillingRecord` | `BillingRecordId` (PK), `CompanyId` (FK), `YearMonth`, `BaseFee`, `TierFee`, `Discount`, `Total`, `GeneratedAt`, `InvoiceNumber`, `InvoiceStatus` | | Exported to finance. |
| `CommissionRule` | `CommissionRuleId` (PK), `ConsultantId` (FK), `BasePercent`, `FinderFeeAmount`, `TierBreakpointJson` | | |
| `CommissionRecord` | `CommissionRecordId` (PK), `ConsultantId` (FK), `CompanyId` (FK), `YearMonth`, `RevenueAmount`, `CommissionPercent`, `CommissionAmount`, `PayableAt`, `Status` | | |

---

## 3. Relationship Diagram (Textual)

```
Tenant (1) ──── (1) Company ────< Group ────< LeaveRule
   │                    │  ↘             ↘
   │                    │   ↘             > EmployeeGroup > Employee
   │                    │    ↘                      ↘
   │                    │     > CompanyConsultant     ↘
   │                    │                             > LeaveBalance > LeaveType
   │                    │                             > LeaveApplication > LeaveApplicationLog
   │                    ↘
   │                     > PublicHoliday
   │
Employee ──< EmergencyContact
   │
   ├──< WorkSchedule
   │
   ├──< UserAccount
   │
   └──< EmployeeDocument ──< EmployeeDocumentAudit
                │
                └──> DocumentType ──< DocumentRequirement ──> Group
                         │
                         └──> DocumentCategory

ComplianceAlert ──> Employee / DocumentType
CapacitySnapshot ──> Group

MonthlyStaffSnapshot ──> BillingRecord
Consultant ──< CompanyConsultant ──> Company
Consultant ──< CommissionRule ──> CommissionRecord
```

---

## 4. Index & Performance Considerations
- `EmployeeDocument` composite indexes: `(EmployeeId, DocumentTypeId)`, `(Status, ImportanceLevel)`, `(ExpiryDate)` for alert queries.
- `LeaveApplication`: indexes on `(EmployeeId, StartDate)`, `(Status, RequestedAt)`, `(GroupId, StartDate)` via materialized view or computed column for capacity evaluation.
- `LeaveRule`: `(GroupId, EffectiveFrom, EffectiveTo)` to support active rule lookup.
- `EmployeeGroup`: `(GroupId, EmployeeId)` for quick membership checks.
- Multi-tenant shared DB scenario: all tables include index on `(TenantId)`.

---

## 5. Auditing & Soft Delete Strategy
- All business tables include `IsActive` and `DeletedAt`. Deletion actions create entries in audit tables (e.g., `EmployeeAudit`, `LeaveApplicationLog`).
- Immutable audit logs (`EmployeeDocumentAudit`, `LeaveApplicationLog`) store structured payloads to reconstruct state changes.

---

## 6. Open Questions
1. Will Tiered tenants require separate databases or shared DB with row-level security? Decision impacts migration strategy.
2. Do we need historical versions of compliance rules (`DocumentRequirement` effective dating) beyond `ActiveFrom`/`ActiveTo`? 
3. Should leave balances be recomputed from transactions (ledger approach) or maintained as aggregates with adjustment logs?
4. Billing/commission schema needs validation once pricing rules are finalized.

---

## 7. Next Steps
- Validate entity list with engineering and QA teams.
- Produce formal ER diagrams (e.g., using Draw.io/Lucidchart) from this blueprint.
- Define seed data and reference tables (countries, employment types, leave types).
- Align migration strategy (per-tenant DB vs shared DB) and update schema accordingly.
- Elaborate integration-specific tables (e.g., `IntegrationConfig`, `IntegrationEvent`) in subsequent iterations.
