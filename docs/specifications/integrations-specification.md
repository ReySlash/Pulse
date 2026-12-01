# Integrations specification

## Kinetiq

Kinetiq is the first integration. The MVP instruments its NestJS backend only, through a small TypeScript package using NestJS middleware and interceptors. The package sends request and exception events using Pulse’s versioned JSON-over-HTTP ingestion API.

The integration uses asynchronous bounded in-memory batching. It retries briefly when Pulse is unavailable and then drops telemetry. Pulse must not become a runtime dependency that can delay or fail Kinetiq requests.

Only Kinetiq production is monitored in Pulse. Pulse itself will have a staging deployment, but Pulse self-telemetry is excluded from the MVP.

## Credentials

Ingestion credentials are separate per monitored environment when those environments are integrated. For the MVP, only production application telemetry is in scope. A key is shown once, stored by keyed hash, revocable, and replaceable.

## Availability monitoring

The owner enters a public HTTPS health URL during project registration and can edit it later without losing project history. Pulse rejects local/private network destinations. The health endpoint should be lightweight and return HTTP 2xx when the application is ready; detailed readiness semantics remain to be finalized.

Pulse probes every 60 seconds with a two-second timeout. Three consecutive failures/unhealthy responses open an incident; one successful probe resolves it. Endpoint scheduling, redirect behavior, DNS rebinding defenses, and probe concurrency limits remain open.

## Future integrations

OpenTelemetry compatibility, other SDKs, browser tracking, database/provider integrations, and non-production monitored environments are deferred. AI/MCP access is a later release after structured data is reliable.
