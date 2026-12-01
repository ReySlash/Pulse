# API specification

## Established API decisions

- Telemetry ingestion uses versioned JSON over HTTP, with version in the URL (example: `/api/v1/telemetry`).
- Ingestion uses revocable project/environment keys, shown once and stored as keyed hashes.
- Each event carries an ID for deduplication.
- A batch is atomic for validation: any invalid event rejects the entire batch.
- Successful responses report accepted and duplicate counts.
- Rejections use a standard error response with validation details while excluding sensitive server internals.
- Ingestion enforces a per-key rate limit and payload-size limit.

## Not yet specified

Exact route names, request/response JSON schemas, error code catalog, authentication header, key prefix/format, pagination, analytical endpoint contracts, management API contracts, rate and size values, batch limits, idempotency lifetime, API compatibility policy, and OpenAPI versioning remain open. Do not treat the example path as a final endpoint decision.
