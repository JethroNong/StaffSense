# Staff Sense Demo Guide

The Staff Sense demo illustrates how modern leave automation, compliance governance, and integration readiness fit together for operations, manager, and employee personas. Use this guide as a walkthrough while the application runs locally.

## Personas & Login
Sign in with one of the default accounts below (seeded automatically after running the migrations) or create a new account from the registration page. Role-specific dashboards, quick actions, and priorities adjust as soon as you authenticate.

| Email                   | Password       | Role     | Highlights |
|-------------------------|----------------|----------|------------|
| admin@staffsense.demo   | Admin@123!     | Admin    | Full system access, data refresh, integration controls |
| manager@staffsense.demo | Manager@123!   | Manager  | Pending leave escalations, compliance gaps for direct reports |
| employee@staffsense.demo| Employee@123!  | Employee | Personal leave usage, outstanding compliance tasks |

You can use **Create an account** on the login screen to add more demo users—pick a role during registration to experience the tailored navigation.

## Home Dashboard
- Readiness score, KPIs, and sparklines summarise overall automation health.
- Quick actions are role-aware (e.g., Admin: run compliance export; Manager: approve leave; Employee: book time off).
- Priority cards highlight expiring compliance documents or escalations needing intervention.
- Integration history now supports filtering by channel, outcome, lookback window, and actor role. Trigger sample events under "Integration simulator".

## Employee Directory
1. **Create** a new employee (Admin persona)
   - Choose an employee ID and fill in identity/contact info.
   - Select a *Job role template* (e.g., Operations Manager, Driver). Choosing a template auto-populates job title/primary role/department when left blank and associates the required compliance documents for that role.
2. **Edit** an existing employee
   - Update employment status, manager, or switch to another job role template.
   - When the job role is changed, the backend re-evaluates required documents so compliance summaries show accurate gaps.
3. **Deactivate/Delete**
   - Deactivation preserves history (preferred when compliance/leaves exist).
   - Delete is only available if there is no compliance or leave history to maintain integrity.

## Compliance Hub
- Upload new compliance documents, including cloud storage metadata (local or Azure Blob via SAS).
- Track expirations automatically: the expiry monitor background service raises notifications within the configured lead time.
- Job-role requirement summary highlights missing or expiring documents per employee, combining seeded requirements with actual uploads.
- Export CSV from the compliance dashboard for auditors.

## Master Document Administration
- Navigate to **Reports -> Master Documents** to access the dashboard with readiness KPIs, status badges, and relevance summaries across all controlled copies.
- Use the **Upload / Quarantine** tab for zero-friction uploads: drop any file type, capture minimal metadata, and let the automated conformance engine score structure, formatting, and regulatory alignment.
- The **Drafts** and **Reviews & Approvals** tabs show tasks, mandatory checklist completion, and enforce the four-eyes rule (reviewer + approver) before promotion.
- Detail pages surface version history, diff highlights, conformance findings, relevance links, controlled copy distribution, and immutable audit hashes.
- REST endpoints (under `/api/master-documents/...`) allow programmatic upload, analysis, promotion, archiving, bulk metadata updates, and relevance linking.

## Integrations
- Use the simulator to send events for Teams, Webhook, or Email channels.
- Events persist to SQL with status, latency, actor, and payload fields.
- Filtering in the dashboard lets stakeholders review specific channel health or actor-driven automation.

## Refreshing Data
- Admin > **Load Preset** to switch between:
  - `Standard SME` (balanced automation/compliance)
  - `High Automation` (fully compliant, mostly auto-approved)
  - `High Risk` (missing docs, lots of manual escalations)
- Each preset now seeds `primaryRole` and `department` fields so employees align with job-role templates.
- After editing JSON presets, use **Refresh current dataset** to re-seed the SQL database.

## Suggested Demo Flow
1. Sign in as Admin, highlight the readiness KPIs.
2. Show integration filters, trigger a webhook event, and observe history updating.
3. Switch to Manager persona, review a pending leave escalation and compliance gap.
4. Create a new employee with the "Driver" job role; demonstrate how required documents appear on the details page.
5. Upload a compliance document; show expiry tracking and storage metadata.
6. Export the compliance CSV and mention how teams can use it for audits.

## Troubleshooting
- **Database locked**: close lingering `dotnet` processes (`Get-Process dotnet | Stop-Process -Force`).
- **Missing migrations**: run `dotnet tool run dotnet-ef database update --project src/StaffSense.Web/StaffSense.Web.csproj --startup-project src/StaffSense.Web/StaffSense.Web.csproj`.
- **Demo data stale**: use Admin > Refresh current dataset after editing JSON.

Enjoy showcasing Staff Sense as a cohesive workforce operations platform.


