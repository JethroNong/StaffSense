# Staff Sense Product Requirements Document

## 1. Executive Overview

### 1.1 Vision & Purpose
Staff Sense delivers a Microsoft-first, multi-tenant HR and leave management platform tailored for small to medium-sized enterprises (SMEs) with fewer than 500 employees per tenant. The system must maintain a single canonical view of employee compliance and availability, proactively enforce legal and capacity requirements, and automate routine HR operations while preserving auditability.

### 1.2 Strategic Goals
- Provide real-time visibility into compliance, leave, and staffing capacity.
- Reduce manual administration by auto-evaluating compliance and leave rules.
- Deliver quick wins (alerts, auto-approvals, dashboards) within weeks of onboarding.
- Ensure trust through deterministic rule outcomes, immutable audit logs, and transparent decision rationales.
- Align with the Microsoft technology stack to speed delivery and leverage existing SME investments.

### 1.3 Success Metrics
- ≥70% of employees active in the platform within 90 days.
- ≥80% of Level-1 (critical) compliance documents uploaded within 60 days.
- ≥60% of leave requests auto-approved without escalation.
- <5% of employee profiles missing mandatory fields after onboarding.
- Admin/manager satisfaction score ≥8/10.

### 1.4 Out-of-Scope (MVP)
- Automated billing & commissions processing.
- Advanced leave configurability (carryover caps, special eligibility rules).
- Third-party integrations beyond Azure AD and email notifications.
- AI assistant features and predictive analytics.

---

## 2. Personas & Journeys

### 2.1 Admin
**Goals:** Configure tenant, manage compliance, resolve escalations, maintain data quality, and produce reports.
**Primary Journeys:**
- Morning dashboard review (compliance heatmap, capacity monitor, alert panel).
- Tenant configuration (groups, policies, consultants, holidays).
- Compliance remediation (drill-downs, document review, reminders).
- Escalated leave resolution with override justification.
- Data-quality cleanup and onboarding progress monitoring.
- Report generation (compliance matrix, leave utilization, audit packs).
**Pain Points:** Lack of decision context, unclear readiness to enforce rules, visibility into job failures.

### 2.2 Manager
**Goals:** Maintain team coverage, enforce compliance, approve leave with context.
**Primary Journeys:**
- Morning team snapshot (leave calendar with capacity overlay, compliance status).
- Handle auto-approved and escalated leave requests with balanced context (balance, overlaps, capacity impact).
- Resolve compliance alerts for direct reports; upload documents where needed.
- Weekly planning via digest (upcoming leave, compliance gaps).
**Pain Points:** Missing rationale for escalations, ambiguous compliance ownership, notification overload.

### 2.3 Employee
**Goals:** Stay compliant, manage leave, keep personal details accurate.
**Primary Journeys:**
- Home dashboard (leave balances, compliance checklist, notifications).
- Upload/replace compliance documents with mobile-friendly workflow.
- Submit leave request and track status.
- Update personal/emergency information.
**Pain Points:** Unclear why requests escalate, jargon-heavy compliance requirements, pending states without context.

### 2.4 Auditor / Consultant
**Goals:** Access compliance evidence, monitor assigned tenants, review commission performance (phase 2+).
**Primary Journeys:**
- View compliance audit packs via read-only portal.
- Export snapshots for regulators/clients.
- Track commission statements (future roadmap).
**Pain Points:** Need least-privilege access and tamper-evident history.

---

## 3. Scope & Roadmap

### 3.1 MVP Scope (Target: 6–12 Weeks)
- Tenant provisioning with Orchard recipes, company profile, region, holidays, groups, consultant assignment.
- Employee management with mandatory fields, emergency contacts, Azure AD invitation, onboarding checklist.
- Compliance module supporting categories, document types, uploads with virus scan, expiry engine, dashboards, alerts, audit logs.
- Leave management with BCEA-aligned defaults, accrual engine, public holiday awareness, deterministic capacity evaluation, auto-approval and escalation workflows, team calendars.
- Security & identity via Azure AD/Entra SSO, Orchard roles, policy-based authorization, tenant isolation.
- Migration tooling (CSV/Excel import templates, bulk document wizard, onboarding progress dashboard).
- Reporting dashboards (admin command center, manager team views) and manual exports (CSV, PDF, Excel).
- Observability (Application Insights dashboards, job health metrics, rule evaluation latency tracking).

### 3.2 Phase 2–3 Enhancements
- Billing & commissions module with monthly snapshots and exports.
- Advanced leave configurability (carryover rules, eligibility criteria, multi-region policies).
- Automated weekly/monthly report scheduling and Teams/Slack/Email notifications.
- Escalation workflow refinement (timeouts, reminders, justification templates).
- Integration framework (payroll, background checks, Teams calendar sync).
- Multi-group & multi-region rule layering with readiness automation toggles.
- Automated retention, privacy dashboard, right-to-forget workflow.

### 3.3 Long-Term Vision
- AI compliance assistant with predictive alerts.
- Industry-specific compliance packs marketplace.
- Cross-tenant benchmarking and policy recommendations.
- Extended employee self-service for payroll/benefits integrations.

---

## 4. Functional Requirements

### 4.1 Company & Tenant Management
- Provision Orchard tenant with shell settings, per-tenant connection string, blob container, default seed data.
- Manage company metadata (legal info, billing tier, timezone) and consultant assignments.
- Configure group hierarchy with minimum capacity percentages and managers.
- Maintain public holiday calendars per region and allow overrides.
- Audit log for all company-level changes.

### 4.2 Employee Management
- CRUD employee profiles with validation on mandatory fields (names, DOB, ID, contact, group, manager).
- Capture employment status, work schedules, emergency contacts.
- Azure AD/Entra invitation flow with fallback local accounts.
- Role assignment (Admin/Manager/Employee/Auditor) with least-privilege defaults.
- Onboarding checklist tracking and data-quality dashboard highlighting gaps.

### 4.3 Compliance Documents
- Define categories and document types (required flag, importance, expiry, templates).
- Auto-generate employee checklists on profile creation or import.
- Upload workflow with virus scanning, metadata capture (uploaded by, expiry date), versioning, immutable audit log.
- Status engine producing Green/Yellow/Red per employee with configurable lead-time alerts (14/30/60 days etc.).
- Dashboards at company, group, employee levels with drill-down.
- Alerts routed to employee, manager, admin (Level-1 critical) with override workflow requiring justification.

### 4.4 Leave Management
- Maintain leave types (defaults, colors, proof requirements) and accrual rules (monthly/yearly, pro-rata, caps).
- Track leave balances per employee/year, with manual adjustment workflow (audited).
- Capacity rules per group/time range, factoring public holidays and multi-group membership.
- Leave request workflow with conflict detection, real-time balance checks, supporting document upload.
- Auto-approve when rules pass, escalate with rationale when they fail.
- Manager actions: approve, deny, suggest alternate dates (with comments).
- Team calendars, leave history, utilization reports, shadow mode for staged rollout.

### 4.5 Notifications & Escalations
- In-app notification center filtered by role; optional email/Teams channels with per-role defaults.
- SLA-driven escalation ladder: employee → manager → HR/admin, with reminders after configurable intervals.
- Mandatory comments for overrides and exceptions, persisted in audit logs.
- System failure handling: technical faults trigger neutral user messaging and ops alerts.

### 4.6 Reporting & Exports
- Real-time dashboards for compliance, leave, capacity, onboarding progress.
- On-demand exports (CSV/Excel via EPPlus, PDF via QuestPDF) with timestamp and signature.
- Weekly manager digest (upcoming leave, compliance gaps, outstanding escalations).
- Monthly admin/finance export (compliance summary, leave utilization, billing snapshot placeholder).
- Audit evidence pack generator combining documents and logs.
- API endpoints for role-scoped BI pulls.

---

## 5. Architecture & Technical Requirements

### 5.1 Platform
- ASP.NET Core (.NET 8) hosted in Orchard Core for modular multi-tenancy.
- Custom Orchard modules: StaffSense.Company, Employees, Compliance, Leave, Billing, Reporting.
- Clean Architecture layering (Domain, Application, Infrastructure, UI) with MediatR and FluentValidation.
- Outbox pattern for reliable notifications; background processing via Hangfire or Azure Functions.

### 5.2 Data & Persistence
- SQL Server per tenant (preferred) or shared DB partitioned by TenantId.
- EF Core DbContexts per bounded context; migrations executed per tenant on activation.
- Redis distributed cache for hot lookups (document matrices, holidays, leave types).
- Soft deletes with IsActive/DeletedAt flags to preserve auditability.
- Index strategy targeting EmployeeDocument status/importance and LeaveApplication by employee/date.

### 5.3 File Storage
- Azure Blob Storage container per tenant with hierarchical paths (`/tenant/employees/{employeeId}/documents/{documentTypeId}/`).
- Server-side encryption, SAS tokens with short TTL, metadata (checksum, uploader, timestamps).
- Virus scanning via Azure Defender for Storage or ClamAV trigger; quarantine workflow on positives.

### 5.4 Identity & Access
- Azure AD/Entra ID with OpenID Connect (primary); Orchard Users fallback for non-AAD tenants.
- Role-based access (Admin, Manager, Employee, Auditor) with policy-based enforcement and claims (tenantId, role, groupIds).
- Conditional Access/MFA compatibility; 2FA fallback for local accounts.
- Secrets managed in Azure Key Vault.

### 5.5 Observability & Performance
- Application Insights for tracing, metrics, dependency tracking, dashboards (rule latency, job backlog, error rates).
- Serilog with sinks to App Insights and Blob storage.
- Autoscale rules for App Service based on CPU/memory/queue depth; SQL elastic pools for smaller tenants.
- Target p95 latency <300ms for rule evaluations; implement circuit breakers on external integrations.

---

## 6. Cross-Cutting Concerns

### 6.1 Security & Compliance
- TLS 1.2+ in transit, AES-256 at rest across SQL and Blob storage.
- Tenant isolation through Orchard shell settings and scoped services.
- Immutable audit logs capturing who/what/when/why for every action (viewable by auditors with permissions).
- Static analysis (Roslyn analyzers, SonarQube) and scheduled penetration tests.
- POPIA/GDPR adherence: data minimization, retention policies, access & erasure workflows.

### 6.2 Automation & Alerts
- Scheduled jobs for compliance expiry checks, leave accrual, billing snapshots, data-quality sweeps.
- SignalR (or equivalent) for real-time UI updates.
- Application Insights alerts for system failures (job crashes, latency breaches).

### 6.3 Data Quality Controls
- Mandatory field enforcement with inline validation; optional wizards for mass updates.
- Background audits for missing/invalid data, stale leave balances, unassigned employees.
- Data-quality KPIs surfaced on admin dashboards.

### 6.4 Retention & Privacy
- Configurable retention per data type (employee records, documents, leave history).
- Automated archival to cold storage and scheduled deletion post-retention.
- Right-to-access export (self-service portal) and right-to-forget workflow with legal hold checks.
- Audit logs remain immutable with anonymized identifiers after erasure.

### 6.5 Integration Extensibility (Roadmap)
- Pluggable Orchard features for payroll (Sage, Xero), background checks, national ID validation, Teams/Slack, calendar sync.
- Background processing and retry policies, rate limiting, and logging for external API calls.
- Secure configuration store for API credentials per tenant.

### 6.6 Testing & CI/CD
- Unit tests (xUnit/NUnit) with ≥80% coverage on business logic; FluentAssertions for readability.
- SpecFlow/BDD scenarios for compliance and leave workflows.
- Integration tests covering multi-tenant flows, EF migrations, and security boundaries.
- Security testing (authZ/authN, SQL injection, XSS) automated in pipeline.
- GitHub Actions or Azure DevOps pipeline: build → test → static analysis → security scan → deploy.
- Blue-green/slot deployments; gated migrations per tenant; automated smoke tests on synthetic tenants.

---

## 7. Operational Playbook

### 7.1 Migration & Onboarding
- CSV/Excel templates for employee, group, leave balance imports with validation feedback.
- Bulk document upload wizard with mapping assistance; self-service upload links for employees.
- Guided onboarding checklist for admins (company setup → employees → compliance → leave enforcement).
- Parallel/shadow mode for leave engine prior to full enforcement.
- Readiness dashboard measuring checklist coverage, compliance %, auto-approval accuracy, user engagement, ticket trend.

### 7.2 Escalation & Exception Handling
- Leave capacity conflicts → manager queue with capacity rationale, SLA reminders, HR escalation.
- Compliance gaps → alerts to employee/manager; Level-1 critical escalate to admin; temporary overrides require justification.
- System failures → user-safe messaging, auto-retry, ops alerting.
- All overrides tagged in reports for audit review.

### 7.3 Governance & Support
- Feature-flag framework for staged rollouts.
- Consultant/partner network support model; knowledge base, in-app tooltips, guided tours.
- Change log of policy updates; board-ready reporting packs.

---

## 8. KPIs & Monitoring
- Adoption metrics (active users, onboarding completion).
- Compliance metrics (Level-1 coverage, expiry response time, exception ratio).
- Operational metrics (auto-approval rate, escalation resolution time, data-quality gaps).
- System health metrics (rule latency, job backlog, error rates, tenant resource utilization).
- Satisfaction metrics (admin/manager surveys post-rollout).

---

## 9. Next Steps
1. Validate MVP scope and resourcing with engineering leads.
2. Produce UX wireframes for admin, manager, and employee dashboards.
3. Draft ERD for core modules (company, employee, compliance, leave, billing).
4. Finalize readiness KPI calculations and dashboard requirements.
5. Prioritize integration backlog for post-MVP roadmap.
