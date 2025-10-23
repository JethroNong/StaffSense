# Staff Sense Workforce Operations

Staff Sense streamlines leave orchestration, compliance assurance, and manager decisioning for modern workforces. This repository contains the ASP.NET Core Razor Pages application, JSON data presets, and documentation used to showcase the end-to-end experience.

## Features
- **Personalised home control centre** with readiness KPIs, sparklines, role-aware quick actions, and priority alerts sourced from live demo data.
- **Leave automation workspace** showing rule engine outcomes, parallel scenarios, and downloadable audit evidence.
- **Manager escalation queue** capturing decisions, notes, and traceability for every request.
- **Compliance hub** with document uploads, replacements, removals, cloud-backed storage metadata, expiry guidance, and CSV exports for auditors.
- **Master document administration toolbox** covering quarantine uploads, automated conformance analysis, four-eyes approvals, version lineage, controlled copy distribution, bulk metadata updates, and REST APIs for promotion, archiving, and relevance linking.
- **Integration simulator** demonstrating downstream notifications (Teams/webhooks) and outage handling.
- **Job-role aligned compliance** where each role template defines required documents, automated gap detection, and dashboard summaries that highlight missing or expiring paperwork per position.
- **Account-based authentication** with seeded Admin/Manager/Employee users and self-service registration.\r\n- **Role-aware leave workflows** with dedicated Leave Request (employees) and Leave Management (managers) navigation.

## Getting Started
```
Get-Process dotnet -ErrorAction SilentlyContinue | Stop-Process -Force
dotnet restore
dotnet build
dotnet tool run dotnet-ef database update --project src/StaffSense.Web/StaffSense.Web.csproj --startup-project src/StaffSense.Web/StaffSense.Web.csproj
dotnet run --project src/StaffSense.Web/StaffSense.Web.csproj --urls "https://localhost:7056"
```

Sign in with one of the seeded accounts or create a new user from the registration page:

| Email                   | Password       | Role     | Notes                                   |
|-------------------------|----------------|----------|-----------------------------------------|
| admin@staffsense.demo   | Admin@123!     | Admin    | Full system access                      |
| manager@staffsense.demo | Manager@123!   | Manager  | Works escalation queue & compliance hub  |
| employee@staffsense.demo| Employee@123!  | Employee | Submits leave & reviews personal data    |

Additional accounts can be created via **Create an account** on the login screen. The dashboard adapts per role—quick actions, priority cards, trends, and secondary panels reflect the user’s responsibilities.

## Data Presets
Data lives under `src/StaffSense.Web/Data/`:
- `demo-data.json` – Standard SME baseline.
- `preset-high-automation.json` – Clean compliance, high auto-approval.
- `preset-high-risk.json` – Lapsed certifications, manual workload spikes.

Each preset now includes a `primaryRole` and `department` field so the job-role templates seed correctly. Use **Admin > Load preset** to swap datasets instantly, or **Refresh current dataset** after editing JSON.

## Testing & CI
- Run unit tests locally with `dotnet test staff-sense.sln` (covers compliance Razor Page flows, master document workflows, and dashboard helper logic).
- GitHub Actions (`.github/workflows/ci.yml`) restores, builds, and runs the suite on pushes and PRs.

## Documentation
- `docs/demo-guide.md` – Operations guide and walkthrough narrative.
- `docs/demo-testing.md` – Regression checklist.
- `docs/demo-to-production.md` – Hardening roadmap.
- `docs/prd/` – PRDs, architecture briefs, and user stories.

## Project Layout
```
src/
  StaffSense.Web/       # Razor Pages app, services, data, pages
  StaffSense.Tests/     # xUnit tests (Razor page + service coverage)
docs/                   # Guides, PRDs, rollout documentation
.github/workflows/      # CI configuration
```

## Hardening Path
To move from demo to production:
1. Persist data with SQL Server + EF Core migrations; retire JSON.
2. Integrate with Entra ID/SSO for authentication and role mapping.
3. Externalise the rule engine, persist audit logs, and expose APIs.
4. Expand test coverage (integration, UI, load) and add observability/alerting.
5. Containerise, configure CI/CD pipelines, and enforce security scanning.

## Support
Review the docs under `docs/`, raise an issue, or contact the maintainers listed in `docs/prd/` for questions.




