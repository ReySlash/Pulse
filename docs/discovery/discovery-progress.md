# Discovery progress

## Current state

Requirements discovery is complete enough for MVP implementation planning. Product vision, MVP boundary, first integration, telemetry contract, dashboard behavior, architecture direction, security boundaries, and deployment constraints have been captured. Fine-grained implementation details remain intentionally open and are tracked for resolution during the relevant milestone.

## Established stages

- **Stage 1 — Product vision and problem validation:** initial direction established. Pulse is a personal operational overview replacing reactive checks across tools; validate utility with Kinetiq production.
- **Stage 2 — Product scope and release strategy:** MVP boundary established at a high level; implementation schedule and detailed release milestones remain open.
- **Stage 3 — Users, authentication, and authorization:** single owner, provisioned local email/password account, no public sign-up; the M2 identity slice now defines and implements password hashing, breached-password screening, sessions, lockout, CSRF, account/IP limiting, startup provisioning, server-side recovery, and API-level security tests. MFA and Argon2id remain deferred; deployed recovery validation remains an operator check.
- **Stage 4 — Projects and integrations:** Kinetiq production is first; project registration, URL edit, archive, and credential lifecycle are established; detailed setup UI/API remains open.
- **Stage 5 — Telemetry:** event categories, retained fields, redaction boundaries, and retention are established; schema and numeric limits remain open.
- **Stage 6 — Integration protocols:** versioned JSON HTTP and NestJS TypeScript package selected; batching bounds and retry specifics remain open.
- **Stage 7 — Active monitoring:** health probe interval, timeout, threshold, recovery rule, and URL boundary established; scheduler/SSRF details remain open.
- **Stage 8 — Analytics and UX:** core metrics, ranges, refresh, bucket widths, and availability measure established; detailed screens and edge cases remain open.
- **Stages 9–17:** the MVP direction is established; detailed performance targets, API wire schemas, operational procedures, QA gates, and future AI design remain implementation-time or post-MVP work.

## Implementation-time questions

1. Finalize exact wire schemas, detector expressions, database schema, and endpoint contracts.
2. Verify .NET 10 and dependency compatibility at implementation start.
3. Set numeric performance targets after the initial workload model and baseline measurements.
4. Complete deployment, migration, monitoring, and manual recovery procedures.
5. Revisit backup, MFA, and preview-origin exposure before broader use.
