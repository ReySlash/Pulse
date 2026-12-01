# Pulse MVP milestones

| Milestone | Outcome | Depends on | Exit criteria |
| --- | --- | --- | --- |
| M1 — Foundation | Local and deployed application skeleton | None | `preview` exists as the review/integration branch; `main` and `preview` use pull-request protection and required CI; backend, frontend, PostgreSQL, Docker Compose, Vercel preview, API domain, and TLS work in a repeatable environment. |
| M2 — Secure owner and projects | Owner can sign in and manage monitored projects | M1 | Owner authentication, CSRF, sessions, project registration, archive flow, health URL editing, and key lifecycle work. |
| M3 — Telemetry path | Kinetiq can deliver trusted request and exception events | M2 | Valid events are stored, invalid batches are rejected, duplicates are safe, redaction is verified, and Kinetiq remains unaffected by Pulse outages. |
| M4 — Monitoring and analytics | Pulse derives trusted availability and performance data | M3 | Probes, incidents, monitoring gaps, aggregates, p95, error rate, fingerprints, and retention work against test scenarios. |
| M5 — Dashboard workflow | Owner can perform the daily operational review | M4 | Global overview, project details, loading/error/stale states, ranges, refresh, exceptions, and archived history are usable. |
| M6 — Production readiness | MVP is safe to operate and demonstrate | M5 | Automated tests pass, E2E flow passes, deployment and recovery procedures are documented, and MVP acceptance criteria are met. |

Milestones are ordered vertical slices. Each milestone should leave the system buildable and verifiable; no AI/MCP, log search, browser analytics, database monitoring, notifications, or external customer onboarding is required for MVP completion.
