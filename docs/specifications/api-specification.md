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

## Not yet specified

Exact telemetry request/response JSON schemas, error code catalog, ingestion authentication header, key prefix/format, pagination, analytical endpoint contracts, management API contracts, idempotency lifetime, API compatibility policy, and OpenAPI versioning remain open. The M2 authentication paths documented above are established implementation routes. The per-key telemetry rate is 60 requests per minute and the batch limit is 500 events or 1 MB.
