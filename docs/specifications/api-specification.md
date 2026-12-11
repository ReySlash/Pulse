# API specification

## Established API decisions

- Telemetry ingestion uses versioned JSON over HTTP, with version in the URL (example: `/api/v1/telemetry`).
- Telemetry batches use one shared envelope with an explicit `eventType`, common fields, and type-specific request or exception fields.
- The MVP accepts only `request` and `exception` event types; unknown event types are invalid.
- Every event includes `eventId`, `eventType`, `timestamp`, and `environment`; the ingestion key identifies the project.
- Ingestion uses revocable project/environment keys, shown once and stored as keyed hashes.
- Each event carries an ID for deduplication.
- A batch is atomic for validation: any invalid event rejects the entire batch.
- A batch is limited to 500 events or 1 MB, whichever is reached first.
- Each ingestion key is limited to 60 requests per minute.
- Event timestamps must be within 10 minutes in the past through 2 minutes in the future relative to Pulse time.
- Event IDs are retained for seven days for deduplication.
- Individual events are limited to 64 KB after serialization.
- Successful responses report accepted and duplicate counts.
- Successful responses include `acceptedCount`, `duplicateCount`, and a server-generated `requestId`.
- Rejections use a standard error response with validation details while excluding sensitive server internals.
- Rejected responses include `requestId`, machine-readable `code`, human-readable `message`, and field-level errors.
- Ingestion uses HTTP 400 for validation errors, 401 for invalid keys, 413 for oversized payloads, and 429 for rate limits.
- HTTP 429 responses include a `Retry-After` value in seconds until the next request is allowed.
- Kinetiq sends the ingestion credential in `Authorization: Bearer <key>`.
- Credentialed dashboard API requests are allowed only from `https://pulse.reyslash.com`.
- Pulse-generated ingestion keys use a `pulse_` prefix followed by 32 cryptographically random bytes encoded as URL-safe Base64.
- The `/api/v1` ingestion contract remains backward-compatible; breaking changes use `/api/v2`.
- The MVP ingestion endpoint is `POST /api/v1/telemetry/events`.
- The endpoint requires `application/json` with UTF-8 encoding; compressed request bodies are not supported in the MVP.
- The request body contains an `events` array of event objects.
- Each event uses a client-generated UUIDv4 `eventId`.
- Event timestamps use ISO 8601 UTC strings with a `Z` suffix.
- Ingestion enforces a per-key rate limit and payload-size limit.

## M2 authentication endpoints

- `GET /api/auth/csrf` issues an antiforgery cookie and returns the request token. Browser clients send that token in the `X-CSRF-TOKEN` header for state-changing requests.
- `POST /api/auth/sign-in` accepts an email and password, creates the secure owner session cookie on success, and returns a generic authentication failure for invalid credentials.
- `POST /api/auth/sign-out` clears the owner session and requires both authentication and a valid antiforgery token.
- Credentialed browser requests use the exact configured dashboard and approved preview CORS origins. The application cookie is `HttpOnly`, `Secure`, `SameSite=Lax`, expires after eight hours of inactivity, and is rejected after seven days maximum age.
- Sign-in failures use Identity account lockout plus an in-memory account/IP limiter. The limiter is scoped to one API process; a shared limiter would be required before running multiple API instances.

## Projects management endpoints

Project management endpoints require the authenticated owner session and the normal antiforgery header for state-changing requests. They are implemented in the Projects module presentation layer and delegate to application commands and queries.

- `GET /api/projects?includeArchived=true|false` lists projects for the owner.
- `GET /api/projects/{projectId}` returns one project or `404`.
- `POST /api/projects` creates a project from `displayName`, an optional `slug`, and `productionHealthUrl`; when `slug` is omitted or blank, Pulse generates it from the display name. Duplicate slugs return `409` from the database-backed uniqueness constraint.
- `PATCH /api/projects/{projectId}` updates any supplied project fields and preserves the UUID; invalid fields return `400`.
- Database connectivity failures on project endpoints return sanitized `503 Service Unavailable` ProblemDetails and are logged server-side.
- Project updates reject explicit null values and PATCH requests with no effective mutable fields with `400`.
- `PATCH /api/projects/{projectId}/archive` archives a project while preserving history.
- `PATCH /api/projects/{projectId}/restore` restores an archived project.
- Repeated archive and restore requests are idempotent successful no-ops and do not change `UpdatedAt`.
- `POST /api/projects/{projectId}/credentials` creates a production credential and returns the generated secret once in the response. The secret is never returned by read or revoke operations.
- `PATCH /api/projects/{projectId}/credentials/{credentialId}/revoke` revokes a credential.
- `POST /api/projects/{projectId}/credentials/{credentialId}/replace` creates a replacement, revokes the old credential, and returns the new secret once.
- Existing credentials may be revoked after project archival; new issuance and replacement are rejected for archived projects.
- Concurrent duplicate slug and active-production-credential writes return `409 Conflict` while database uniqueness remains authoritative.
- Projects management errors use RFC 9457-style `ProblemDetails` responses with `type`, `title`, `status`, `detail`, `instance`, and a correlation `traceId`. Known not-found, validation, and conflict exceptions are mapped centrally by the API exception handler; unexpected exceptions return a generic `500` response without internal details.

Credential generation requires the protected `IngestionCredentials:HmacKeyBase64` configuration value. The generated key uses the approved `pulse_` format; only its key prefix and keyed hash are persisted.

## Not yet specified

Exact telemetry request/response JSON schemas, error code catalog, pagination, analytical endpoint contracts, idempotency lifetime, API compatibility policy, and OpenAPI versioning remain open. The M2 authentication and Projects management paths documented above are established implementation routes. The per-key telemetry rate is 60 requests per minute and the batch limit is 500 events or 1 MB. Ingestion authentication uses the approved `Authorization: Bearer <key>` header, and generated credentials use the approved `pulse_` format with the documented key-prefix and keyed-hash storage rules.
