# Acceptance criteria

These criteria reflect agreed behavior; numeric targets beyond those explicitly selected remain open.

- The owner can sign in to a provisioned account; public sign-up is unavailable.
- The owner account can be provisioned idempotently from protected startup configuration without overwriting an existing account.
- Sign-in rejects state-changing requests without a valid antiforgery cookie/header pair and returns generic failures for invalid credentials.
- Five failed sign-in attempts trigger a 15-minute account lockout and account/IP limiting returns HTTP 429 with `Retry-After` when the limit is reached.
- Successful sign-in uses a secure `HttpOnly`, `SameSite=Lax` cookie, expires after eight hours of inactivity, and cannot remain valid beyond seven days.
- Password provisioning rejects passwords found by breached-password screening and fails closed when the screening service is unavailable.
- An authorized operator can recover the owner password through the server-side Identity command using a hidden prompt; the command validates the replacement password, clears lockout state, rotates the security stamp, and emits no password or hash data.
- Credentialed requests from the production dashboard and configured Pulse preview origins receive exact CORS headers; unrelated origins are rejected.
- Kinetiq production can send request and exception events through the NestJS package without synchronously waiting on Pulse.
- A valid batch returns accepted and duplicate counts. Any invalid event rejects the whole batch with validation details.
- Duplicate event IDs do not inflate request counts or exception counts.
- Pulse probes the configured public HTTPS health URL every 60 seconds with a two-second timeout.
- Three consecutive failed/unhealthy probes open an incident; one successful probe resolves it.
- The dashboard shows request count, 5xx error rate, p95 duration by route template and method, exception groups, uptime percentage, and incident timelines.
- The dashboard supports 24-hour, 7-day, and 30-day ranges, refreshes every 60 seconds, and uses the agreed bucket widths.
- Request/exception raw events are deleted after seven days. Aggregated metrics and availability history remain.
- Archived projects receive no new events/probes and expose historical dashboards read-only.
- A unit/integration test suite and one sign-in-to-dashboard end-to-end flow pass before production release.

Exact UI behavior, ingestion limits, query latency, deployment checks, and resource budgets still need numeric acceptance criteria.
