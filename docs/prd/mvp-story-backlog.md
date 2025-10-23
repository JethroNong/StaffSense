# MVP Story Backlog (Draft)

## Epic 1: Tenant & Company Setup

### Story 1.1 – Tenant Provisioning Recipe
**As** an admin onboarding a new tenant, **I want** a guided setup flow that provisions the Orchard tenant, seed data, and default policies **so that** the company can start configuring within minutes.
- Acceptance Criteria (Draft)
  - Tenant creation wizard captures company profile, region, timezone, billing tier.
  - System creates tenant shell, connection string, blob container, default roles.
  - Seed data populates default compliance categories, leave types, public holidays (per region).
  - Audit log entry records the provisioning action.

### Story 1.2 – Group & Manager Configuration
**As** an admin, **I want** to define groups, set minimum capacity, and assign managers **so that** capacity rules can be enforced.
- Acceptance Criteria (Draft)
  - Create/edit/delete groups; optional parent group.
  - Capture `MinCapacityPercent`, default working hours.
  - Assign multiple managers with primary designation.
  - Changes recorded in audit log.

### Story 1.3 – Public Holiday Management
**As** an admin, **I want** to review and override public holidays for my company **so that** leave calculations stay accurate.
- Acceptance Criteria
  - Pre-populate country/regional holidays.
  - Allow company-specific additions/removals.
  - Holiday calendar surfaced in leave request form.

## Epic 2: Employee Onboarding & Identity

### Story 2.1 – Employee Import & Validation
**As** an admin, **I want** to bulk import employees via CSV/Excel with validation **so that** I can onboard quickly.
- Acceptance Criteria
  - Provide template with mandatory fields marked.
  - Validate format, missing data, duplicates; show error report.
  - Successful import creates employees, assigns primary group, triggers checklist generation.

### Story 2.2 – Azure AD Invitation & Role Assignment
**As** an admin, **I want** to invite employees via Azure AD and assign roles **so that** users can sign in with least privilege.
- Acceptance Criteria
  - UI to search/select employees and send invite (Azure AD Graph).
  - Assign default role based on job function (Admin/Manager/Employee/Auditor).
  - Track invite status and last login.

### Story 2.3 – Employee Profile & Checklist View
**As** an employee, **I want** to view and update my profile & compliance checklist **so that** I stay compliant.
- Acceptance Criteria
  - Profile view includes personal info, employment data, emergency contacts.
  - Checklist shows document requirements with status icons and upload CTA.
  - Updates require validation; changes tracked in audit log.

## Epic 3: Compliance Management

### Story 3.1 – Document Type Administration
**As** an admin, **I want** to define document categories/types with importance & expiry **so that** compliance rules can be tailored per tenant.
- Acceptance Criteria
  - CRUD for categories and document types.
  - Fields: required flag, importance level, expiry settings, templates, region scope.
  - Allow association with groups/regions via document requirements.

### Story 3.2 – Document Upload & Review Workflow
**As** an employee/manager, **I want** to upload documents and have them reviewed **so that** compliance status stays current.
- Acceptance Criteria
  - Upload accepts multiple formats, triggers virus scan, stores metadata.
  - Review queue for admins/managers with ability to approve/reject and add notes.
  - Status transitions update dashboards and send notifications.

### Story 3.3 – Compliance Dashboard & Alerts
**As** an admin/manager, **I want** dashboard visibility and alerts **so that** I can act on compliance gaps promptly.
- Acceptance Criteria
  - Dashboard displays compliance status aggregated by group/employee with filter search.
  - Alerts generated for missing/expiring Level-1 docs with configurable lead time.
  - Notification center surfaces alerts; email/Teams optional.

## Epic 4: Leave Management

### Story 4.1 – Leave Type & Accrual Setup
**As** an admin, **I want** to configure leave types with accrual defaults **so that** balances accrue automatically.
- Acceptance Criteria
  - CRUD leave types with accrual rate, frequency, carry-over cap, proof requirement.
  - Background job accrues balances monthly/yearly.
  - Admin can adjust balances with reason logged.

### Story 4.2 – Leave Request & Auto-Approval Engine
**As** an employee, **I want** to request leave and have the system auto-assess rules **so that** approval is fast.
- Acceptance Criteria
  - Form shows live balance, excludes public holidays, collects supporting docs.
  - Rule engine checks balance, overlaps, group capacity.
  - If pass → auto-approve; else escalate to manager with rationale.
  - Timeline view tracks status changes.

### Story 4.3 – Manager Escalation Handling
**As** a manager, **I want** to review escalated requests with context **so that** I can make informed decisions.
- Acceptance Criteria
  - Escalation queue lists pending requests with SLA indicator.
  - Detail view shows capacity impact, team calendar, prior leave history.
  - Actions: approve (requires justification), deny (comment), suggest alternate dates.

### Story 4.4 – Capacity Dashboard & Shadow Mode
**As** an admin, **I want** to monitor capacity and run the engine in shadow mode **so that** I can validate before enforcement.
- Acceptance Criteria
  - Dashboard shows real-time capacity health per group and upcoming risks.
  - Shadow mode records hypothetical decisions and compares with actual manager approvals.
  - Readiness metrics indicate when to switch to enforcement.

## Epic 5: Notifications & Observability

### Story 5.1 – Notification Center & Channels
**As** any user, **I want** a consolidated notification center **so that** I can manage alerts and reminders.
- Acceptance Criteria
  - In-app center with filters (Compliance, Leave, System).
  - Channel preferences (email, Teams) per role.
  - Critical alerts pinned until acknowledged.

### Story 5.2 – Audit Logging & Export
**As** compliance/audit stakeholders, **I want** to export audit trails **so that** we can satisfy regulatory reviews.
- Acceptance Criteria
  - Immutable log entries for key actions (upload, approval, override).
  - Export filter by date range, user, action type.
  - Evidence pack bundles documents + logs per employee.

### Story 5.3 – Operations Monitoring Dashboard
**As** operations/devops, **I want** to monitor job health & rule latency **so that** the system stays reliable.
- Acceptance Criteria
  - Dashboard surfaces background job status, failures, retry queue.
  - Metrics: rule evaluation latency, notification backlog, integration errors.
  - Alerts triggered via Application Insights when thresholds breached.

## Epic 6: Reporting & Readiness

### Story 6.1 – Weekly Manager Digest
**As** a manager, **I want** an automated weekly summary **so that** I can plan ahead.
- Acceptance Criteria
  - Digest includes upcoming leave, compliance gaps, outstanding escalations.
  - Configurable schedule (default Friday afternoon).
  - Delivered via email/Teams with deep links to relevant screens.

### Story 6.2 – Readiness Dashboard
**As** an admin, **I want** to track rollout readiness metrics **so that** I know when to enforce rules.
- Acceptance Criteria
  - Metrics: checklist coverage, Level-1 compliance %, auto-approval accuracy, active usage, support ticket trend.
  - Visual progress indicators and gating suggestions ("Ready to enforce leave engine").

## Appendix A: Non-Functional Stories (MVP)
- **Security Hardening Task:** Implement RBAC, encryption, key vault integration, SonarQube pipeline.
- **Performance Task:** Index creation, caching strategy, load test plan.
- **Accessibility Task:** WCAG audit and remediation.

## Next Steps
1. Review stories with Product/Engineering to confirm scope and dependencies.
2. Split stories into subtasks (backend, UI, QA) during sprint planning.
3. Flesh out detailed acceptance criteria and test cases per story.
4. Track dependencies on data-model decisions and UX deliverables.
5. Backlog refinement session to sequence by sprint capacity.
