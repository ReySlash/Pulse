# Security architecture

## Approved security requirements

- The dashboard is private and single-user. The owner account is provisioned during setup; public sign-up is disabled.
- Dashboard authentication uses local email/password over HTTPS; MFA is deferred.
- HTTPS is terminated at a reverse proxy with automatic certificate renewal.
- Ingestion keys are shown once, stored as keyed hashes, and can be revoked/replaced.
- Production credentials are separate from any future non-production credentials.
- Health check URLs must use public HTTPS and local/private network destinations are rejected.
- Request telemetry excludes IP addresses and user identifiers; request bodies, query strings, and arbitrary headers are not collected.
- Raw request and exception events, including stack traces, are deleted after seven days.
- Invalid/oversized submissions are rejected; ingestion has per-key rate and payload limits.
- Kinetiq buffers telemetry and drops it after brief retries so Pulse failure does not disrupt the monitored application.

## Threats requiring design

The implementation must define password hashing/session security, CSRF protections if cookie sessions are used, rate-limit enforcement, secret generation and verification, URL parsing and DNS rebinding protections for probes, redirect policy, stack trace/message size limits, XSS-safe rendering, and access checks for all project data. The current public-HTTPS-only URL rule needs robust protection against resolving to private addresses.

AI prompt injection and AI tool authorization are deferred with AI/MCP. A fuller threat model and privacy obligations review remain open.
