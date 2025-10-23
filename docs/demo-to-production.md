# Roadmap: From Demo to Production

This document outlines the steps required to evolve the Staff Sense demo into a production-ready HR compliance product. The work is grouped by concern so teams can plan implementation phases.

## 1. Data Persistence & Domain Model
- **Adopt a real database**: Provision Azure SQL or SQL Server. Define schemas for employees, leave requests, compliance documents, audit logs, integrations, and analytics.
- **Entity Framework Core integration**: Replace JSON/in-memory providers with EF Core DbContexts, migrations, and repositories.
- **Tenancy model**: Decide whether each customer operates on a dedicated database/schema or shares a database with tenant scoping and row-level security.
- **Audit trails**: Persist audit entries in dedicated tables with immutable history and query tools.

## 2. Authentication & Authorization
- **Identity provider**: Integrate Azure AD/Entra ID using OpenID Connect, enforce MFA and conditional access.
- **Role-based policies**: Map Admin/Manager/Employee to policy-based authorization; restrict menu/actions accordingly.
- **User management**: Add invitation flows, password reset (if non-AAD), and support for guest contractors.

## 3. Leave Rule Engine & APIs
- **Rule engine service**: Extract current evaluation logic into a dedicated service or class library with unit coverage and configuration support.
- **Workflow states**: Persist leave request states, approvals, escalations, and time tracking.
- **API surface**: Expose REST/GraphQL endpoints for front-end and integration partners, including authentication and throttling.
- **Testing**: Build automated rule regression tests with scenario fixtures.

## 4. Compliance Module
- **Compliance model persistence**: Store document metadata, upload references (blob URIs), expiry reminders, and overrides.
- **Document storage**: Move from fake URLs to Azure Blob Storage with SAS tokens, virus scanning, retention policies.
- **Evidence packs**: Generate downloadable packages (PDF/CSV) using real data, not simulated chains.
- **Reporting**: Implement filterable dashboards backed by SQL, consider Power BI embedding or exportable reports.

## 5. Employee Management
- **CRUD operations**: Add editable employee profiles, group assignments, roles, and emergency contacts.
- **Bulk import/export**: Support CSV/Excel upload with validation; integrate third-party HRIS connectors if needed.
- **Onboarding checklist**: Persist onboarding tasks with status updates.

## 6. Integrations & Notifications
- **Webhook infrastructure**: Replace simulator with Azure Service Bus/Event Grid or direct webhook deliveries with retry logic and resilience policies.
- **Email/Teams/Slack**: Integrate with Microsoft Graph/SMTP/Slack API for notifications.
- **Integration configuration UI**: Allow admins to manage endpoints, secrets (stored in Key Vault), and monitoring.
- **Circuit breakers & observability**: Implement Polly policies, record failures, plus dashboards/alerts for integration health.

## 7. Front-end & UX
- **Design system**: Adopt a consistent design library (Bootstrap custom theme, Fluent UI, or custom component library).
- **Client-side improvements**: Consider SPA/React or improved Razor components for richer interactivity.
- **Accessibility**: Ensure WCAG 2.1 AA compliance (semantic HTML, focus management, ARIA labels).

## 8. Operations & DevOps
- **Containerization**: Package the app with Docker; orchestrate via Kubernetes or Azure App Service with deployment slots.
- **CI/CD pipeline**: GitHub Actions or Azure DevOps to build, test, security scan, and deploy across environments (dev/test/staging/prod).
- **Secrets management**: Move credentials and connection strings to Azure Key Vault or similar secret store.
- **Monitoring**: Use Application Insights for distributed tracing, logging, metrics, and alerting; add synthetic tests and dashboards.
- **Backup & DR**: Set up automatic database backups, blob retention, geo-redundancy, and documented disaster recovery runbooks.

## 9. Testing & Quality
- **Automated tests**: Expand unit, integration, and UI tests; add load/performance tests for rule engine and reporting.
- **Security testing**: Static analysis, dependency scanning, penetration testing, and threat modeling.
- **QA gates**: Define acceptance criteria, run regression suites, and enforce code review standards.

## 10. Compliance, Legal, & Support
- **Data privacy**: Implement GDPR/POPIA workflows (subject access, erasure, retention policies).
- **Audit logging**: Ensure immutable audit logs with export capability for regulatory review.
- **Documentation**: Maintain architecture docs, API references, onboarding guides, and admin manuals.
- **Support processes**: Build RACI for incident response, SLA definitions, and support channels.
- **Billing & licensing**: Integrate subscription management, invoicing, and role for consultants/partners.

## Recommended Phases
1. **Foundation**: Database, authentication, persistence of leave/compliance, basic CRUD.
2. **Workflow depth**: Rule engine service, manager decisions, evidence packs, audit storage.
3. **Integrations & operations**: Notifications, webhooks, DevOps pipeline, observability.
4. **Commercial readiness**: Pricing, support, compliance certifications, customer onboarding.

## Next Steps
- Kick off architecture sessions to finalize data schema and tenancy model.
- Select identity provider and begin integration work.
- Stand up persistent storage and refactor the demo services to use EF Core.
- Build the CI/CD pipeline and container images before scaling new features.
- Coordinate across product, engineering, and operations to prioritize the phase roadmap above.

This roadmap transforms the current demo into a secure, scalable product ready for real customer data and operations.
