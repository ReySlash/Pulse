# Open questions

These decisions remain necessary for complete implementation specifications. They are not implied by the approved direction.

## Product and UX

- What exact dashboard layout, navigation, empty/loading/error/stale states, and exception detail interaction are required?
- Should additional owned applications be supported in the MVP after Kinetiq proves the workflow?
- Which privacy obligations apply to the owner’s telemetry and deployment locations?

## Identity and projects

- Password length, breached-password screening, session lifetime, failed-sign-in protection, recovery, MVP password hashing, and browser session transport are resolved; MFA follow-up and any Argon2id migration remain deferred.
- Exact project/environment terminology is settled for the persistence slice: production is the only created MVP credential environment, while the environment field remains explicit for future staging support.
- Project and credential persistence keys, slug uniqueness, immutable credential replacement history, timestamp semantics, and raw-secret exclusion are resolved in the data architecture and domain model documents.
- Whether and how permanently deleting an archived project is supported.
- Exact authorization rules for owner APIs, project APIs, and ingestion credentials.

## Telemetry and ingestion

- Request/exception JSON schema, field types, route normalization, method/status validation, and schema evolution policy.
- Remaining payload constraints and the next specification area. Type-specific field validation, common required fields, allowed event types, unknown-event handling, queue bounds, flush/retry/shutdown behavior, event size, deduplication retention, batch limits, per-key request rate, timestamp acceptance window, dropped-telemetry logging, shared-envelope choice, duration units, status-code range, method set, environment value, successful response fields, error fields, HTTP status mapping, rate-limit retry timing, key transport, key format/entropy, compatibility policy, endpoint path, media type, top-level property, event ID format, and timestamp format are resolved.
- SDK flush thresholds, retry count/backoff, in-memory bounds, shutdown behavior, and how dropped telemetry is surfaced.
- Deduplication retention period and behavior for IDs reused after that period.
- Exact detector definitions, handling when a detector may have missed an unfamiliar secret format, and placeholder naming for every category. False-positive policy is resolved: redact suspected matches.
- Whether any linked request/trace identifier is needed; current exception contract does not include one.
- Exact accepted/duplicate response and standard error formats.

## Availability monitoring

- Definition of healthy status beyond HTTP 2xx (redirects, response body, TLS errors, and connection failures).
- Redirect policy, DNS resolution/rebinding defenses, allowed ports, egress controls, scheduler concurrency, and missed schedule behavior.
- Whether probe results count as scheduled time when a Pulse worker is unavailable.
- Incident boundary behavior during project archive or health URL edits.

## Analytics and data

- Bucket timezone alignment and inclusive/exclusive range boundaries; treatment of partial buckets and late events.
- Exact error-rate denominator and behavior when a bucket has no requests.
- p95 distribution representation, accuracy guarantees, and storage/query cost validation.
- Aggregation update strategy when duplicate or delayed events arrive.
- Indexes, partitioning, migrations, data growth limits, and aggregate rollup policy.
- How archived history is located and how long incident records remain under indefinite retention.

## API and application design

- Management/query endpoint contracts, pagination, filters, and OpenAPI conventions remain open. The M2 authentication paths are `GET /api/auth/csrf`, `POST /api/auth/sign-in`, and `POST /api/auth/sign-out`.
- API compatibility policy and deprecation behavior.
- Controllers versus Minimal APIs and compile-time module boundaries.
- Ingestion rate limiting implementation and behavior for 429 responses; sign-in account/IP limiting and 429 behavior are defined for M2, with the current limiter scoped to one API process.

## Operations and quality

- VPS capacity, domain/DNS, reverse proxy choice, frontend hosting, secret management, firewall, container updates, rollback, and migration strategy.
- The resolved preview origin values and deployed CORS behavior still need an operator check before public deployment. The repository uses an explicit allowlist of approved Pulse Vercel preview origins; production DNS records, trusted CORS origins, and the ASP.NET Core antiforgery approach are resolved.
- Availability incident timeline details. Exception-group detail behavior, exception-group table, request-performance sorting controls, table columns, route-list behavior, project-detail sections, default range, initial loading-state, stale threshold and display behavior, empty-state behavior, overview-card metric range, active/archived project navigation, project-card ordering, global overview behavior, API failure behavior, and manual refresh are resolved; additional health fields are ignored; response size/content type and semantics are resolved as `application/json`, max 4 KB, HTTP 2xx, plus `{ "status": "healthy" }`; recovery behavior after gaps, current status during gaps, dashboard behavior for periods with only monitoring gaps, worker-delay behavior, probe concurrency, DNS rebinding defenses, redirect behavior, final URL validation, health URL updates, slug format, slug mutability, and registration fields are resolved.
- Whether the no-backup decision remains acceptable before production deployment.
- Pulse internal health checks and operational monitoring, given self-telemetry is excluded.
- Numeric performance, availability, resource, accessibility, and recovery targets.
- CI gates, specific test frameworks, load/security testing, and test data strategy.

## Future AI

- Which read-only operational workflows MCP should support after MVP, plus transport, authentication, authorization, evidence format, and evaluation approach.
