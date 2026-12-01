# Pulse MVP milestones

| Milestone | Status | Outcome | Depends on | Exit criteria |
| --- | --- | --- | --- | --- |
| M1 — Foundation | In progress | Local and deployed application skeleton | None | `preview` exists as the review/integration branch; `main` and `preview` use pull-request protection and required CI; backend, frontend, PostgreSQL, Docker Compose, Vercel preview, API domain, and TLS work in a repeatable environment. The local application foundation, health checks, Compose setup, and application CI are complete; external deployment verification remains. |
| M2 — Secure owner and projects | Not started | Owner can sign in and manage monitored projects | M1 | Owner authentication, CSRF, sessions, project registration, archive flow, health URL editing, and key lifecycle work. |
| M3 — Telemetry path | Not started | Kinetiq can deliver trusted request and exception events | M2 | Valid events are stored, invalid batches are rejected, duplicates are safe, redaction is verified, and Kinetiq remains unaffected by Pulse outages. |
| M4 — Monitoring and analytics | Not started | Pulse derives trusted availability and performance data | M3 | Probes, incidents, monitoring gaps, aggregates, p95, error rate, fingerprints, and retention work against test scenarios. |
| M5 — Dashboard workflow | Not started | Owner can perform the daily operational review | M4 | Global overview, project details, loading/error/stale states, ranges, refresh, exceptions, and archived history are usable. |
| M6 — Production readiness | Not started | MVP is safe to operate and demonstrate | M5 | Automated tests pass, E2E flow passes, deployment and recovery procedures are documented, and MVP acceptance criteria are met. |

Milestones are ordered vertical slices. Each milestone should leave the system buildable and verifiable; no AI/MCP, log search, browser analytics, database monitoring, notifications, or external customer onboarding is required for MVP completion.

## Current roadmap position

The M1 local foundation was merged into `preview` in PR #3. The repository now has API and frontend application validation in CI, a Dockerized API, PostgreSQL Compose integration, and liveness/readiness checks. The remaining M1 work is to deploy only `main` backend changes to the new VPS behind the old VPS Nginx ingress, deploy `main` frontend changes to production Vercel, verify frontend-only `preview` deployments, and complete the deployment/runbook checks. M2 should begin after those foundation checks are verified.
