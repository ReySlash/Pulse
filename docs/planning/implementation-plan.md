# Pulse MVP implementation plan

## Goal

Deliver a production-usable private Pulse instance that monitors production applications through request and exception ingestion plus external health probes. Kinetiq is the first integration, but the product supports generic project registration.

## Current position

M1 is operationally complete. The production API and PostgreSQL run on the new VPS, the old VPS provides Nginx ingress and TLS, `main` serves the production Vercel frontend, and `preview` produces frontend-only Vercel deployments. The next implementation work is M2: secure owner identity, sessions, and project management.

## Implementation order

### 1. Repository and deployment foundation

- Create the .NET 10 ASP.NET Core modular monolith and React/Vite frontend.
- Configure PostgreSQL, EF Core, Docker Compose, environment configuration, and migrations.
- Establish the VPS API deployment, reverse proxy, TLS, and Vercel frontend deployment.
- Configure `pulse.reyslash.com`, `pulse-api.reyslash.com`, and the Pulse Vercel preview origin policy.
- Add health checks for Pulse itself and a repeatable local development workflow.

### 2. Identity, sessions, and project management

- [x] Provision the single owner account with ASP.NET Core Identity through protected startup configuration.
- [x] Implement password policy, breached-password screening, cookie sessions, CSRF, sign-in lockout, and account/IP limiting.
- [x] Document the server-side Identity password recovery command and its redacted validation procedure; deployed validation remains an operator check.
- Implement generic project registration, editable name/slug/health URL, archive lifecycle, and read-only archived access.
- Generate, display once, hash, revoke, and replace production ingestion keys.

### 3. Telemetry ingestion and TypeScript integration

- Implement `POST /api/v1/telemetry/events` with the shared `{ events: [...] }` JSON contract.
- Implement authentication, validation, redaction, normalization, UUIDv4 deduplication, atomic batches, limits, response contracts, and retention metadata.
- Implement the NestJS package with middleware/interceptors, asynchronous batching, bounded memory, retry/backoff, graceful shutdown, and rate-limited drop warnings.
- Add Kinetiq integration and verify real request and exception events.

### 4. Availability monitoring and derived metrics

- Implement the hosted probe service with 60-second scheduling, two-second timeout, 10-probe concurrency, redirects, DNS rebinding protections, and health response validation.
- Implement probe results, monitoring gaps, incidents, recovery, availability calculations, and historical timelines.
- Implement hourly and one-minute aggregation, request error rate, route/method grouping, exception fingerprints, and p95 duration distributions.
- Implement seven-day raw-event cleanup and indefinite aggregate retention.

### 5. Dashboard workflows

- Implement authentication and project navigation in React.
- Implement global active-project cards using the fixed 24-hour metrics and required ordering.
- Implement project detail sections: Overview, Availability, Request Performance, and Exceptions.
- Implement time ranges, loading skeletons, empty states, stale-data states, API failure handling, automatic refresh, and manual refresh.
- Implement archived-project navigation and read-only historical dashboards.

### 6. Verification and MVP release

- Add unit tests for validation, redaction, normalization, fingerprints, aggregation, availability, retention, and authorization.
- Add PostgreSQL integration tests for ingestion, deduplication, queries, and retention.
- Add integration tests for probes, SSRF protections, incidents, and project lifecycle.
- Add the end-to-end sign-in-to-dashboard flow.
- Add the Kinetiq integration test path and a small production-like load check.
- Complete deployment runbook, manual recovery procedure, known-risk review, and MVP acceptance review.

## Implementation rule

Resolve remaining open questions only when the relevant milestone reaches that decision. Any choice that changes the approved product boundary or data/privacy behavior must update the decision log and affected specifications before implementation continues.
