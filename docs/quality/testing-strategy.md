# Testing strategy

## Agreed minimum for MVP

- Automated unit tests.
- Automated integration tests.
- At least one end-to-end flow covering sign-in through viewing the Kinetiq dashboard.
- On-demand mutation testing may be used during AI-assisted code review; it is not a CI gate or replacement for the required test layers.

## Critical scenarios to cover

- Ingestion accepts valid request and exception events and reports accepted/duplicate counts.
- An invalid event rejects the whole batch with useful validation details and no sensitive server data.
- Retries with the same event ID do not double-count.
- Telemetry delivery failure does not block Kinetiq requests; bounded buffering and eventual drop behave as specified.
- Probe failure threshold opens an incident after three consecutive failures; a successful probe resolves it.
- Raw events expire after seven days while aggregates and availability history remain.
- 5xx error rate, per-route/method grouping, and p95 bucket calculations are correct.
- Archived projects stop ingestion/probing and retain read-only history.
- Authentication and project/credential boundaries prevent unauthorized access.
- Project reads return sanitized `503 Service Unavailable` responses when the database is unreachable.
- Owner provisioning is idempotent, rejects incomplete credentials, does not overwrite an existing account, and rejects breached passwords.
- Sign-in requires the antiforgery token, returns generic invalid-credential responses, enforces account lockout, and enforces account/IP rate limits with `Retry-After`.
- Sign-in rate-limit windows expire after 15 minutes and periodic cleanup removes expired in-memory account/IP entries.
- Session cookies have the required secure attributes, sliding inactivity expiry, and seven-day absolute expiry.
- Each supported exception redaction category has unit coverage, and integration tests verify that redacted values never reach stored telemetry.

The M2 HTTP identity suite uses `Testcontainers.PostgreSql` 4.16.0 so the Identity store and migrations run against the production database engine. Its transitive `SSH.NET` dependency resolves to 2026.0.0, avoiding the previously reported vulnerable 2024.2.0 package. Browser automation, load/security tests, the exact CI implementation, and coverage targets remain open. Regardless of tooling, the required pull-request gates must build the backend and frontend and run the applicable unit and integration tests before promotion from `preview` to `main`.
