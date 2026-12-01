# Open questions

These decisions remain necessary for complete implementation specifications. They are not implied by the approved direction.

## Product and UX

- What exact dashboard layout, navigation, empty/loading/error/stale states, and exception detail interaction are required?
- Should additional owned applications be supported in the MVP after Kinetiq proves the workflow?
- Which privacy obligations apply to the owner’s telemetry and deployment locations?

## Identity and projects

- Password policy, password hashing, session model/lifetime, recovery, sign-in rate limits, and whether MFA should follow MVP.
- Exact project/environment terminology and whether production key is the only key initially.
- Whether and how permanently deleting an archived project is supported.
- Exact authorization rules for owner APIs, project APIs, and ingestion credentials.

## Telemetry and ingestion

- Request/exception JSON schema, field types, route normalization, method/status validation, and schema evolution policy.
- Maximum batch count and bytes, request rate values, event size limits, and timestamp acceptance window.
- SDK flush thresholds, retry count/backoff, in-memory bounds, shutdown behavior, and how dropped telemetry is surfaced.
- Deduplication retention period and behavior for IDs reused after that period.
- Exception fingerprint algorithm and sanitization of messages and stack traces.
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

- Final endpoint paths, auth header, management/query endpoint contracts, pagination, filters, and OpenAPI conventions.
- API compatibility policy and deprecation behavior.
- Controllers versus Minimal APIs and compile-time module boundaries.
- Rate limiting implementation and behavior for 429 responses.

## Operations and quality

- VPS capacity, domain/DNS, reverse proxy choice, frontend hosting, secret management, firewall, container updates, rollback, and migration strategy.
- Whether the no-backup decision remains acceptable before production deployment.
- Pulse internal health checks and operational monitoring, given self-telemetry is excluded.
- Numeric performance, availability, resource, accessibility, and recovery targets.
- CI gates, specific test frameworks, load/security testing, and test data strategy.

## Future AI

- Which read-only operational workflows MCP should support after MVP, plus transport, authentication, authorization, evidence format, and evaluation approach.
