# Testing strategy

## Agreed minimum for MVP

- Automated unit tests.
- Automated integration tests.
- At least one end-to-end flow covering sign-in through viewing the Kinetiq dashboard.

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
- Owner provisioning is idempotent, rejects incomplete credentials, does not overwrite an existing account, and rejects breached passwords.
- Sign-in requires the antiforgery token, returns generic invalid-credential responses, enforces account lockout, and enforces account/IP rate limits with `Retry-After`.
- Session cookies have the required secure attributes, sliding inactivity expiry, and seven-day absolute expiry.
- Each supported exception redaction category has unit coverage, and integration tests verify that redacted values never reach stored telemetry.

Test frameworks, Testcontainers usage, SDK test strategy, browser automation tool, load/security tests, the exact CI implementation, and coverage targets remain open. Regardless of tooling, the required pull-request gates must build the backend and frontend and run the applicable unit and integration tests before promotion from `preview` to `main`.
