# Scope and releases

## MVP

- A private, single-user Pulse dashboard with a locally provisioned email/password owner account.
- Kinetiq production integration through a small TypeScript package using NestJS middleware/interceptors.
- Versioned JSON over HTTP for request and exception events; production ingestion credentials are revocable and stored as keyed hashes.
- External HTTPS health probes for each registered production application.
- Dashboard views for availability and incident history, request count, 5xx error rate, p95 duration, and grouped exceptions.
- Docker Compose deployment of the ASP.NET Core backend and PostgreSQL on the existing VPS, behind a reverse proxy with automatic TLS.
- Pulse staging deployment for testing Pulse changes. Pulse self-telemetry is excluded.
- Automated unit and integration tests plus one end-to-end sign-in-to-dashboard flow.

The initial delivery horizon is approximately 4–8 weeks; this is an aspiration, not a committed schedule. Expected request volume is under 100,000 events per month. Incremental infrastructure budget is $0/month.

## Deferred

- Monitoring non-production deployments of monitored applications.
- Browser analytics, business events, custom metrics, logs, database/provider monitoring, and infrastructure resource metrics.
- Notifications, multi-user support, public registration, and collaboration.
- AI, MCP, embedded assistants, and RAG.
- Pulse self-monitoring and automated backups.

## Release readiness

The detailed definition of done and measurable acceptance criteria remain open in [acceptance criteria](../quality/acceptance-criteria.md). Exact delivery milestones are not yet established.
