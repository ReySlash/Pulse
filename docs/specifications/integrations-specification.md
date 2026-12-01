# Integrations specification

## Kinetiq

Kinetiq is the first integration. The MVP instruments its NestJS backend only, through a small TypeScript package using NestJS middleware and interceptors. The package sends request and exception events using Pulse’s versioned JSON-over-HTTP ingestion API.

The integration uses asynchronous bounded in-memory batching capped at 2,000 events or 4 MB. It flushes at 500 events or 10 seconds, whichever comes first, retries failed ingestion requests up to five times over about two minutes, then drops telemetry. During shutdown it attempts a short graceful flush and then drops remaining events. Dropped telemetry is reported through an optional injected logger using rate-limited warnings. Pulse must not become a runtime dependency that can delay or fail Kinetiq requests.

Only Kinetiq production is monitored in Pulse. Pulse itself will have a staging deployment, but Pulse self-telemetry is excluded from the MVP.

## Credentials

Ingestion credentials are separate per monitored environment when those environments are integrated. For the MVP, only production application telemetry is in scope. Kinetiq sends the key in an `Authorization: Bearer <key>` header. Pulse generates keys with a `pulse_` prefix followed by 32 cryptographically random bytes encoded as URL-safe Base64. A key is shown once, stored by keyed hash, revocable, and replaceable.

## Availability monitoring

The owner enters a public HTTPS health URL during project registration and can edit it later without losing project history. Pulse rejects local/private network destinations. The health endpoint must be lightweight, return HTTP 2xx, use `application/json`, stay within a 4 KB response body limit, and return a JSON body containing `{ "status": "healthy" }` when the application is ready. Additional JSON fields are ignored. Responses that do not meet these conditions are unhealthy.

Pulse probes every 60 seconds with a two-second timeout, with at most 10 probes running concurrently. Three consecutive failures/unhealthy responses open an incident; one successful probe resolves it. Pulse follows up to three redirects, revalidating every destination as public HTTPS. A redirect to HTTP, private, local, loopback, link-local, or otherwise disallowed network space is unhealthy. For each probe, Pulse resolves the hostname, rejects private/reserved results, and connects only to the validated public IP while preserving TLS hostname verification.

If the worker misses a scheduled probe, Pulse records a `monitoring_gap` result. Monitoring gaps are excluded from the application availability calculation and are shown as monitoring gaps in history.

When the health URL is edited, Pulse switches immediately to the new URL and resets probe failure and recovery counters.

## Future integrations

OpenTelemetry compatibility, other SDKs, browser tracking, database/provider integrations, and non-production monitored environments are deferred. AI/MCP access is a later release after structured data is reliable.
