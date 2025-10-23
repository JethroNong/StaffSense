# Data Model Validation Brief

## 1. Purpose
Equip engineering and QA teams with a concise summary of the draft Staff Sense data model, highlight validation checkpoints, and capture decisions required before ERDs are finalized.

## 2. Recap of Core Contexts
1. Company & Tenant: Tenant provisioning, company profile, group hierarchy, consultants, holidays, policy toggles.
2. Employee: Master data, multi-group membership, emergency contacts, schedules, identity accounts.
3. Compliance: Document categories/types, employee document lifecycle, alerts, audit trail.
4. Leave: Leave types, balances, group capacity rules, applications/logs, capacity snapshots.
5. Billing & Commissions (Phase 2+): Billing configs, monthly snapshots, invoices, commission rules/records.

## 3. Validation Checklist
- [ ] Confirm multi-tenant strategy (per-tenant DB vs shared DB with tenant column) and security implications.
- [ ] Agree on ledger vs aggregate model for leave balances and commission calculations.
- [ ] Validate need for effective dating/versioning on document requirements and leave rules.
- [ ] Decide on storage for integration events/configurations (future roadmap).
- [ ] Review auditing approach (table-level vs centralized audit log) with QA for traceability testing.
- [ ] Assess indexing/partitioning strategy for large tenants (performance testing plan).

## 4. Open Questions & Proposed Options
| # | Topic | Options | Recommendation | Owner |
| --- | --- | --- | --- | --- |
| 1 | Tenant isolation | A) Dedicated database per tenant; B) Shared DB with `TenantId` and row-level filters | Start with dedicated DB for compliance-critical tenants; support shared mode for pilots | Engineering Architecture |
| 2 | Leave balance model | A) Aggregated balances with adjustment logs; B) Transaction ledger recomputed on demand | Mix: Stored aggregate with periodic reconciliation job for accuracy | Engineering / Product |
| 3 | Rule versioning | A) Effective-from/to on `DocumentRequirement` + `LeaveRule`; B) Historical table per rule | Use effective dating with archive table for regulatory audits | Engineering |
| 4 | Audit storage | A) Table-specific audit logs; B) Unified audit event table | Keep existing table-specific logs for clarity; add aggregator view for reporting | QA / Data |
| 5 | Integration tables | Define `IntegrationConfig`, `IntegrationEvent`, `IntegrationJob` now or defer? | Document schema patterns now; implement when first integration scheduled | Product / Engineering |
| 6 | Billing data | Clarify pricing model inputs (tiers, brackets, discounts) | Schedule session with finance to confirm | Product |

## 5. Decision Log (to be updated)
| Decision | Date | Owner | Notes |
| --- | --- | --- | --- |
| Tenant DB strategy | TBD |  |  |
| Leave balance model | TBD |  |  |
| Rule versioning approach | TBD |  |  |

## 6. Recommended Next Steps
1. Schedule architecture review with engineering leads to pick tenant isolation model and confirm rule/versioning requirements.
2. Engage QA to define traceability scenarios for compliance documents and leave overrides.
3. Book a session with finance/stakeholders to finalize billing inputs before phase-2 design.
4. Once decisions are logged, update `data-model.md` and produce final ERD diagrams.
5. Prepare performance test plan aligned with indexing strategy.

---
*Prepared by: Business Analyst*
