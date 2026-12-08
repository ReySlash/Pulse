# Pulse MVP milestones

| Milestone | Status | Outcome | Depends on | Exit criteria |
| --- | --- | --- | --- | --- |
| M1 — Foundation | Complete with administrative follow-up | Local and deployed application skeleton | None | The local application foundation, health checks, Compose setup, application CI, production API/PostgreSQL deployment, centralized Nginx/TLS route, production Vercel frontend, and frontend-only Vercel preview are verified. Confirm GitHub branch-protection settings as a repository-administration follow-up. |
| M2 — Secure owner and projects | Projects slice complete; remaining M2 work active | Owner can sign in, recover access, and manage projects securely | M1 | Owner authentication, CSRF, sessions, password recovery, API security tests, project-domain persistence, project registration, archive flow, health URL editing, and key lifecycle work are complete; dashboard navigation and remaining operational verification remain. |
| M3 — Telemetry path | Not started | Kinetiq can deliver trusted request and exception events | M2 | Valid events are stored, invalid batches are rejected, duplicates are safe, redaction is verified, and Kinetiq remains unaffected by Pulse outages. |
| M4 — Monitoring and analytics | Not started | Pulse derives trusted availability and performance data | M3 | Probes, incidents, monitoring gaps, aggregates, p95, error rate, fingerprints, and retention work against test scenarios. |
| M5 — Dashboard workflow | Not started | Owner can perform the daily operational review | M4 | Global overview, project details, loading/error/stale states, ranges, refresh, exceptions, and archived history are usable. |
| M6 — Production readiness | Not started | MVP is safe to operate and demonstrate | M5 | Automated tests pass, E2E flow passes, deployment and recovery procedures are documented, and MVP acceptance criteria are met. |

Milestones are ordered vertical slices. Each milestone should leave the system buildable and verifiable; no AI/MCP, log search, browser analytics, database monitoring, notifications, or external customer onboarding is required for MVP completion.

## Current roadmap position

M1 is complete operationally. The API and PostgreSQL are running on the new VPS, the old VPS Nginx terminates TLS and routes `pulse-api.reyslash.com`, the production frontend is served by Vercel, and the `preview` branch produces frontend-only Vercel deployments against the production API. The identity and Projects management slice of M2 is implemented; dashboard navigation, remaining operational verification, and then M3 telemetry are next. Branch-protection verification and the fuller deployment runbook remain administrative follow-ups.
