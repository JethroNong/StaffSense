# Staff Sense UX Flow Notes

## 1. Admin Command Center Dashboard

### 1.1 Entry Flow
1. Admin signs in via Azure AD and lands on tenant-scoped dashboard.
2. Global header shows tenant switcher (if multiple), alert bell, profile, and quick actions (import wizard, invite users).
3. Main body uses three-column layout:
   - **Compliance Health** (left): heatmap by group, Level-1 coverage %, call-to-action badges ("3 employees missing ID").
   - **Capacity Monitor** (center): Today/Tomorrow staffing gauge, list of groups below threshold, quick link to leave calendar.
   - **Alerts & Jobs** (right): stacked cards for escalations, system health (background job status, integration errors), readiness progress bar.

### 1.2 Key Interactions
- Clicking a heatmap cell filters employee list drawer with status, document type, expiry date, and actions (remind, upload, override).
- Capacity tile opens modal showing capacity calculation rationale (leave overlaps, public holidays) with overrides only accessible via manager view.
- Alerts panel provides tabbed view (Compliance, Leave, System). Each card shows SLA timers and escalation path; actions trigger modal requiring justification.
- Secondary nav includes: Company Settings, Groups & Capacity, Compliance Rules, Leave Policies, Data Quality, Reports.

### 1.3 Empty/Error States
- If no compliance data yet, show onboarding checklist with steps completed/remaining.
- System health tile shows green check when all jobs succeeded; red banner if job failed with link to job logs.

## 2. Manager Team Console

### 2.1 Entry Flow
1. Manager lands on "My Teams" dashboard: two-panel layout (left = coverage calendar, right = compliance & alerts).
2. Coverage calendar defaults to week view with color-coded capacity bands; tooltip shows employees on leave and capacity threshold.
3. Compliance panel lists employees with status pills; filter by severity (Critical, Warning, OK).

### 2.2 Leave Workflow
- Notification badge highlights pending escalations. Clicking opens slide-out request detail including:
  - Request summary (dates, type, supporting docs).
  - Capacity impact meter and textual rationale ("Finance would drop to 62%, threshold 75%").
  - Employee balance info and prior leave history snippet.
  - Actions: Approve with override reason dropdown, Deny with comment, Suggest Alternate (opens date picker and sends note).
- Approvals trigger success toast and add audit entry; denial triggers optional template message to employee.

### 2.3 Compliance Workflow
- Compliance list includes quick filters (Missing, Expiring soon) and action buttons (Remind, Upload on behalf, Mark reviewed).
- Clicking employee opens side profile summary (contact info, compliance checklist, leave overview).

### 2.4 Weekly Digest Preview
- Managers can preview upcoming automated email/Teams message summarizing next week’s leave, outstanding compliance tasks, unresolved escalations.

### 2.5 Mobile Considerations
- Responsive breakpoints collapse calendar into list view and move alerts under tabbed navigation.

## 3. Employee Self-Service Portal

### 3.1 Home Dashboard
- Hero card shows compliance status (ring chart) and remaining leave balance by type.
- Checklist component lists required documents with status icons; each item expands to show instructions, acceptable formats, last upload, approver notes.
- Notifications feed (chronological) with filters (All, Compliance, Leave). Critical items pinned to top.

### 3.2 Document Upload Flow
1. User taps checklist item → sees requirements and upload CTA.
2. Upload modal supports drag-and-drop & camera capture; displays progress, virus-scan pending state, and success acknowledgement.
3. Post-upload status = "Pending review" with tooltip explaining next steps; audit trail link shows previous submissions.

### 3.3 Leave Request Flow
1. Begin request: select leave type → calendar control disables public holidays and highlights conflicting existing leave.
2. Summary card displays balance after request; warnings surface immediately (insufficient balance, capacity risks).
3. Confirmation screen includes review of supporting docs, coverage impact note, and estimated decision path ("Likely auto-approval" or "Requires manager review").
4. After submission, timeline component tracks status changes (Submitted → Auto-approved / Escalated → Manager decision).

### 3.4 Mobile Experience
- Native-feel interactions (bottom nav: Home, Leave, Compliance, Profile).
- Quick actions on top: "Request leave", "Upload document".

## 4. Auditor / Consultant View

### 4.1 Access Flow
- Auditor signs in via Azure AD guest account → sees tenant selector limited to assigned companies.
- Landing page shows compliance audit table (filters for group, document type, status) with export buttons.

### 4.2 Evidence Pack Generation
- Action bar allows selecting date range and generating PDF bundle (documents + audit log excerpts) with progress indicator and email notification on completion.

### 4.3 Permissions Messaging
- Banner clarifies read-only access; attempt to modify triggers tooltip explaining restrictions.

## 5. Global UX Patterns
- Breadcrumbs showing module context within Orchard admin.
- Status color palette: Green = compliant/approved, Yellow = warning/expiring, Red = critical/blocked, Blue = informational.
- Modals require explicit confirmation for destructive actions; reason dropdown with free-text note for overrides.
- Toast notifications for quick feedback; persistent notifications for critical items.
- Accessibility: WCAG 2.1 AA, keyboard navigation, screen-reader labels on all status indicators.

## 6. Pending Artifacts
- High-fidelity wireframes for Admin, Manager, Employee dashboards (Figma recommended).
- Interactive prototype for leave request escalation flow.
- Design tokens aligned with Microsoft Fluent UI for consistency with stack.
