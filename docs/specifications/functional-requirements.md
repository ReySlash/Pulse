# Functional requirements

| ID | Requirement | Priority | Target | State |
| --- | --- | --- | --- | --- |
| AUTH-001 | Pulse MUST provide a local email/password sign-in for one owner account provisioned during setup; public sign-up is disabled. | MUST | MVP | Approved |
| PRJ-001 | Pulse MUST register Kinetiq as a monitored project and allow editing its production health URL without losing history. | MUST | MVP | Approved |
| PRJ-002 | Pulse MUST allow a project to be archived, stopping collection and probes while keeping its historical dashboard read-only. | MUST | MVP | Approved |
| AUTH-002 | Pulse MUST issue separate revocable ingestion keys for production and staging credentials where needed, but only production deployments of monitored apps are in MVP scope. | MUST | MVP | Approved with scope note |
| ING-001 | Pulse MUST accept versioned JSON request and exception telemetry over HTTP. | MUST | MVP | Approved |
| ING-002 | Ingestion MUST reject invalid batches as a whole and return standard validation errors without sensitive server details. | MUST | MVP | Approved |
| ING-003 | Ingestion MUST enforce a per-key rate limit and payload size limit. Numeric values remain open. | MUST | MVP | Partially specified |
| ING-004 | Each event MUST carry an identifier and duplicate submissions MUST be deduplicated. | MUST | MVP | Approved |
| ING-005 | Successful ingestion responses MUST report accepted and duplicate event counts. | MUST | MVP | Approved |
| ING-006 | Kinetiq’s integration MUST buffer a bounded in-memory batch, retry briefly, then drop telemetry if Pulse remains unavailable. | MUST | MVP | Approved; exact bounds open |
| ING-007 | Request telemetry MUST include route template, method, status code, duration, timestamp, and environment. | MUST | MVP | Approved |
| ING-008 | Exceptions MUST include type, message, stack trace, timestamp, route, status code, and environment. | MUST | MVP | Approved |
| ING-009 | Requests without a route template MUST use a fixed `unmatched route` label. | MUST | MVP | Approved |
| WEB-001 | Pulse MUST NOT collect browser analytics, client IP addresses, user identifiers, request bodies, or arbitrary request headers in the MVP. | MUST | MVP | Approved scope/privacy boundary |
| ERR-001 | The dashboard MUST group exceptions by fingerprint with counts and recent examples while retaining raw events for seven days. | MUST | MVP | Approved |
| MON-001 | Pulse MUST probe each configured public HTTPS production health URL every 60 seconds, with a two-second timeout. | MUST | MVP | Approved |
| MON-002 | Pulse MUST open an availability incident after three consecutive failed or unhealthy probes and resolve it after one successful probe. | MUST | MVP | Approved |
| MON-003 | Health URL changes MUST preserve project identity and telemetry history. | MUST | MVP | Approved |
| DSH-001 | Dashboard MUST offer 24-hour, 7-day, and 30-day ranges and refresh every 60 seconds. | MUST | MVP | Approved |
| DSH-002 | Request metrics MUST be grouped by route template and method and show count, 5xx error rate, and p95 duration. | MUST | MVP | Approved |
| DSH-003 | Availability views MUST show uptime percentage and incident timelines. | MUST | MVP | Approved |
| DSH-004 | The 24-hour view MUST use one-minute buckets; 7-day and 30-day views MUST use hourly buckets. | MUST | MVP | Approved |
| DSH-005 | p95 MUST be calculated from individual request durations within each bucket; duration distributions MUST be retained in aggregates. | MUST | MVP | Approved; storage representation open |
| DSH-006 | Timestamps MUST be stored in UTC and displayed in browser local time. | MUST | MVP | Approved |
| DSH-007 | Availability incidents MUST appear in the dashboard only; outbound notification and manual acknowledge/resolve functions are excluded. | MUST | MVP | Approved |
| SEC-001 | Pulse MUST accept only public HTTPS health URLs and reject local/private network destinations. | MUST | MVP | Approved; robust resolution/rebinding defenses to design |
| SEC-002 | Ingestion secrets MUST be shown once and stored as keyed hashes. Leaked keys MUST be revocable and replaceable. | MUST | MVP | Approved |
| SEC-003 | Pulse MUST automatically delete raw request and exception events after seven days. | MUST | MVP | Approved |
| DB-001 | Aggregated metrics and availability history MUST be retained indefinitely. | MUST | MVP | Approved; storage growth requires monitoring |

Precise acceptance criteria are tracked in [acceptance criteria](../quality/acceptance-criteria.md). API wire contracts and numeric limits remain open in [open questions](../discovery/open-questions.md).
