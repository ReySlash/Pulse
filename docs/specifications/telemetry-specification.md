# Telemetry specification

## Included signals

The MVP accepts detailed request and exception events from Kinetiq’s NestJS backend. Availability is measured separately by Pulse-originated health probes. Browser analytics, custom business events, logs, database statistics, infrastructure metrics, and runtime metrics are excluded.

## Request event

Required retained fields: route template, HTTP method, status code, duration, event timestamp, environment, and unique event identifier. Requests without a resolved route template use the fixed label `unmatched route`. Metrics are grouped by route template and method. A request error is an HTTP 5xx response; 4xx is not an error for the dashboard rate.

Do not collect client IP addresses, user identifiers, request bodies, query strings, or arbitrary headers. The user selected strict redaction by default; the exact SDK redaction mechanism remains to be specified.

## Exception event

Required retained fields: exception type, message, stack trace, timestamp, route, status code, environment, and unique event identifier. The dashboard groups events by fingerprint and shows counts and recent examples. Fingerprint rules remain open.

## Delivery and validation

- Events use a versioned JSON-over-HTTP protocol; the URL carries the API version (for example, `/api/v1/telemetry`).
- A batch with any invalid event is rejected as a whole.
- The response reports accepted and duplicate event counts. Rejected batches use a standard error response with validation details and no sensitive server internals.
- Each event has an identifier and duplicate submissions are deduplicated.
- Per-key request-rate and payload-size limits are required; numeric limits remain open.
- The NestJS client buffers a bounded amount in memory, retries briefly, then drops telemetry. It does not block application requests waiting for Pulse.

## Retention and analytics

Raw request and exception events are automatically deleted after seven days. Aggregated metrics and availability history are retained indefinitely. The 24-hour dashboard uses one-minute buckets; 7-day and 30-day views use hourly buckets. p95 is calculated from individual request durations in each bucket, with duration distributions retained in aggregates. The storage representation and accuracy/space trade-off require design.

All timestamps are stored in UTC and displayed in browser local time.

## Open contract details

Payload schema, maximum batch count/bytes, rate limits, timestamp acceptance window, idempotency retention, event validation bounds, stack trace/message size limits, fingerprint algorithm, and SDK batch flush/retry parameters remain unresolved.
