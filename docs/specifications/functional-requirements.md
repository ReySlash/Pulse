# Functional requirements

| ID | Requirement | Priority | Target | State |
| --- | --- | --- | --- | --- |
| AUTH-001 | Pulse MUST provide a local email/password sign-in for one owner account provisioned during setup; public sign-up is disabled. | MUST | MVP | Approved |
| AUTH-004 | Pulse MUST issue an antiforgery token through `GET /api/auth/csrf` and require the token in the `X-CSRF-TOKEN` header for state-changing dashboard authentication requests. | MUST | MVP | Implemented |
| AUTH-005 | Pulse MUST protect sign-in with account lockout after five failed attempts for 15 minutes and an additional five-failure/15-minute in-memory limiter keyed by account and remote IP. | MUST | MVP | Implemented; single-process scope |
| AUTH-006 | Pulse MUST issue an `HttpOnly`, `Secure`, `SameSite=Lax` owner session cookie with eight hours of sliding inactivity expiry and a seven-day absolute expiry. | MUST | MVP | Implemented |
| AUTH-007 | Pulse MUST provision the owner idempotently from protected startup configuration, must not overwrite an existing owner, and must fail if provisioning credentials are incomplete or invalid. | MUST | MVP | Implemented |
| AUTH-003 | The owner password MUST contain at least 12 characters and MUST be checked against a breached-password policy; composition rules are not required. | MUST | MVP | Approved |
| PRJ-001 | Pulse MUST provide generic project registration requiring a display name, unique lowercase slug, and public HTTPS production health URL; Kinetiq is registered first, and each health URL can be edited without losing history. | MUST | MVP | Approved |
| PRJ-002 | Pulse MUST allow a project slug to change while preserving the project’s internal identity and telemetry history. | MUST | MVP | Approved |
| MON-004 | When a health URL changes, Pulse MUST switch immediately to the new URL and reset probe failure/recovery counters. | MUST | MVP | Approved |
| MON-005 | Health probes MUST follow at most three redirects and revalidate every destination as public HTTPS. | MUST | MVP | Approved |
| SEC-004 | Health probes MUST validate DNS results per request, reject private/reserved addresses, connect to the validated public IP, and preserve TLS hostname verification. | MUST | MVP | Approved |
| MON-006 | Pulse MUST run no more than 10 health probes concurrently. | MUST | MVP | Approved |
| MON-007 | A missed scheduled probe MUST be recorded as `monitoring_gap` and excluded from application availability calculations. | MUST | MVP | Approved |
| DSH-008 | When a selected period has no eligible probe results, the dashboard MUST show `Availability unavailable` and the monitoring-gap interval. | MUST | MVP | Approved |
| DSH-009 | During an active monitoring gap, the dashboard MUST show the current status `Monitoring unavailable`. | MUST | MVP | Approved |
| MON-008 | After a monitoring gap, Pulse MUST use the first eligible probe result to restore current status while preserving the three-failure incident threshold. | MUST | MVP | Approved |
| MON-009 | A successful health probe MUST return HTTP 2xx and a JSON body containing `{ "status": "healthy" }`. | MUST | MVP | Approved |
| MON-010 | Health probe responses MUST use `application/json` and be no larger than 4 KB. | MUST | MVP | Approved |
| MON-011 | Pulse MUST ignore additional fields in an otherwise valid health response. | MUST | MVP | Approved |
| DSH-010 | The global overview MUST show one summary card per active project with current status, uptime, 5xx error rate, p95 duration, and recent exception count. | MUST | MVP | Approved |
| DSH-011 | Active project cards MUST show unhealthy or monitoring-unavailable projects first, followed by healthy projects alphabetically. | MUST | MVP | Approved |
| DSH-012 | Archived projects MUST be accessible through a separate navigation section with read-only historical dashboards. | MUST | MVP | Approved |
| DSH-013 | Overview-card uptime, 5xx error rate, p95 duration, and exception count MUST use a fixed last-24-hours range. | MUST | MVP | Approved |
| DSH-014 | A project detail page without telemetry MUST show `Awaiting telemetry` and integration setup instructions. | MUST | MVP | Approved |
| DSH-015 | Stale telemetry MUST retain last-known metrics while showing `Data stale` and the last-updated time. | MUST | MVP | Approved |
| DSH-016 | Pulse MUST mark telemetry stale after five minutes without a successfully ingested event and keep that state separate from probe-based availability. | MUST | MVP | Approved |
| DSH-017 | When a dashboard API request fails, Pulse MUST retain the last successful data, show `Unable to refresh`, and retry at the next 60-second refresh. | MUST | MVP | Approved |
| DSH-018 | The dashboard MUST provide a `Refresh now` control for immediate retry. | MUST | MVP | Approved |
| DSH-019 | The dashboard MUST show skeleton placeholders during the initial load. | MUST | MVP | Approved |
| DSH-020 | Project detail pages MUST default to the last 24 hours. | MUST | MVP | Approved |
| DSH-021 | Project detail pages MUST include Overview, Availability, Request Performance, and Exceptions sections. | MUST | MVP | Approved |
| DSH-022 | Request Performance MUST show the top 10 route/method combinations by request count and provide pagination for remaining combinations. | MUST | MVP | Approved |
| DSH-023 | Request Performance rows MUST show method, route template, request count, 5xx error rate, and p95 duration. | MUST | MVP | Approved |
| DSH-024 | Request Performance MUST default to request count descending and support sorting by request count, 5xx error rate, or p95 duration. | MUST | MVP | Approved |
| ERR-002 | Exceptions MUST show the top 10 groups by count with type, normalized message, count, first-seen time, and last-seen time. | MUST | MVP | Approved |
| ERR-003 | Opening an exception group MUST show five recent examples with timestamp, route, status code, redacted message, and redacted stack trace. | MUST | MVP | Approved |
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
