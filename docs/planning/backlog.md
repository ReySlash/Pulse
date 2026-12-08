# Pulse MVP backlog

Priority levels: P0 is required for the MVP path, P1 supports the MVP, and P2 is deferred or optional.

## P0 — required

- M1: Verify protected `main`/`preview` pull-request flow and extend the initial CI workflow with backend/frontend builds and tests. Repository validation, frontend lint/build, and backend restore/build jobs are implemented; branch-protection settings remain an administrative follow-up.
- M1: Create .NET 10 backend, React/Vite frontend, PostgreSQL, EF Core, Docker Compose, configuration, migrations, health checks, and local run workflow. Completed.
- M1: Deploy the `main` API and PostgreSQL stack to the new VPS behind the old VPS Nginx reverse proxy, deploy the `main` frontend to Vercel at the approved production domain, and verify frontend-only Vercel previews from `preview`. Completed.
- M2: Implement owner provisioning, ASP.NET Core Identity password hashing, 12-character password policy, breached-password screening, sessions, lockout, CSRF, server-side password recovery, and API-level security tests. Implemented in `m2-identity-owner-provisioning` plus the identity operations work; deployed recovery validation remains an operator check.
- M2: Implement project registration with display name, lowercase mutable slug, public HTTPS health URL, archive lifecycle, and read-only archived history. Implemented through the Projects application and presentation layers; dashboard navigation remains pending.
- M2: Implement production ingestion key generation, one-time display, keyed hashing, revocation, and replacement. Implemented through the Projects application and presentation layers; ingestion authentication remains part of M3.
- M3: Implement `POST /api/v1/telemetry/events` and its shared JSON envelope, validation, authentication, errors, limits, deduplication, timestamps, and response counts/request ID.
- M3: Implement fixed redaction and normalization in the client and server, including tests for every approved category.
- M3: Implement the NestJS package, batching, retry, queue bounds, graceful shutdown, and drop warnings.
- M3: Integrate Kinetiq request and exception telemetry.
- M4: Implement health probes, public-HTTPS validation, redirects, DNS rebinding protection, timeout, concurrency, monitoring gaps, incidents, and recovery.
- M4: Implement raw retention, route/method aggregates, 5xx error rate, p95 distributions, exception fingerprints, and availability history.
- M5: Implement dashboard authentication, global project cards, project detail sections, time ranges, refresh, loading, stale, empty, and error states.
- M5: Implement archived-project navigation and read-only dashboards.
- M6: Implement unit, integration, security-boundary, retention, and end-to-end tests.
- M6: Deploy the production MVP and complete the operational runbook and acceptance review.

## P1 — useful during MVP implementation

- Add Testcontainers-based PostgreSQL integration test fixtures. Completed for M2 identity API tests.
- Add a lightweight load check for the ingestion endpoint and dashboard queries.
- Add structured Pulse application logs and operational diagnostics without sending Pulse self-telemetry.
- Add a documented manual data inspection and recovery procedure.

## P2 — deferred

- AI assistant, MCP tools, and RAG.
- Browser analytics, business events, custom/runtime metrics, and structured log search.
- Database and infrastructure provider integrations.
- Notifications, teams, public registration, and external customer onboarding.
- Automated backups and a separate staging API deployment.
