# Discovery progress

## Current state

Requirements discovery is in progress. Product vision, initial MVP boundary, first integration, main telemetry behavior, dashboard signals, initial architecture direction, and deployment constraints have been captured. Full technical specifications are not yet complete.

## Established stages

- **Stage 1 — Product vision and problem validation:** initial direction established. Pulse is a personal operational overview replacing reactive checks across tools; validate utility with Kinetiq production.
- **Stage 2 — Product scope and release strategy:** MVP boundary established at a high level; implementation schedule and detailed release milestones remain open.
- **Stage 3 — Users, authentication, and authorization:** single owner, provisioned local email/password account, no public sign-up; detailed session/security design remains open.
- **Stage 4 — Projects and integrations:** Kinetiq production is first; project registration, URL edit, archive, and credential lifecycle are established; detailed setup UI/API remains open.
- **Stage 5 — Telemetry:** event categories, retained fields, redaction boundaries, and retention are established; schema and numeric limits remain open.
- **Stage 6 — Integration protocols:** versioned JSON HTTP and NestJS TypeScript package selected; batching bounds and retry specifics remain open.
- **Stage 7 — Active monitoring:** health probe interval, timeout, threshold, recovery rule, and URL boundary established; scheduler/SSRF details remain open.
- **Stage 8 — Analytics and UX:** core metrics, ranges, refresh, bucket widths, and availability measure established; detailed screens and edge cases remain open.
- **Stages 9–17:** non-functional targets, data/security details, API contracts, AI plan, deployment operations, QA gates, and implementation milestones require further discovery.

## Next discovery topics

1. Resolve telemetry schema, payload/rate limits, client batching/retry behavior, and deduplication window.
2. Define authentication/session security and project/environment authorization rules.
3. Define dashboard states, exception fingerprinting, time boundaries, and p95 distribution storage.
4. Complete SSRF and privacy threat modeling; confirm applicable privacy obligations.
5. Verify .NET 10 and dependency compatibility, then specify deployment, migration, recovery, and testing details.
6. Complete requirement traceability, implementation milestones, and the definition of done.
