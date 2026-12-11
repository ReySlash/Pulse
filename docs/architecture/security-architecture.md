# Security architecture

## Approved security requirements

- The dashboard is private and single-user. The owner account is provisioned during setup; public sign-up is disabled.
- Dashboard authentication uses local email/password over HTTPS; MFA is deferred.
- The owner password must be at least 12 characters and pass breached-password screening; composition rules are not required.
- Passwords use ASP.NET Core Identity’s maintained `PasswordHasher` for the MVP. Argon2id is a post-MVP learning and migration candidate; the low-level `KeyDerivation.Pbkdf2` API is not used directly for password storage.
- Dashboard sessions expire after 8 hours of inactivity and after an absolute maximum of 7 days.
- Failed sign-ins are rate-limited by account and IP, with temporary lockouts after repeated failures.
- Password recovery is performed manually through database or server administration in the MVP; no email reset flow is required.
- Manual recovery uses a one-shot server-side Identity command inside the API environment. The command reads the replacement password from a hidden prompt, applies the normal Identity validators, clears lockout state, rotates the security stamp, and emits only redacted status.
- Dashboard sessions use secure, HttpOnly, SameSite=Lax cookies with CSRF protection; session tokens are not exposed to browser JavaScript.
- The current implementation uses an `__Host-PulseAuth` cookie with an eight-hour sliding lifetime and a seven-day absolute lifetime. The absolute lifetime is carried in a server-issued session claim and is not extended by sliding renewal.
- Sign-in uses ASP.NET Core Identity account lockout after five failed attempts for 15 minutes, plus an in-memory five-failure/15-minute limiter keyed independently by normalized account email and remote IP. Expired in-memory limiter windows are swept every minute. The limiter is per API process and is not a substitute for a shared limiter in a multi-instance deployment.
- Breached-password screening uses the Have I Been Pwned Pwned Passwords k-anonymity range API. Pulse sends only the first five characters of a SHA-1 password hash and fails closed if screening is unavailable; plaintext passwords and complete hashes are never transmitted.
- The owner is provisioned idempotently at API startup only when both `OwnerProvisioning:Email` and `OwnerProvisioning:Password` are supplied through protected environment configuration. Existing accounts are never overwritten, and public registration is not exposed.
- Because the dashboard is hosted separately on Vercel, the implementation must define an explicit trusted origin, CORS policy, and cookie configuration for `pulse.reyslash.com` calling `pulse-api.reyslash.com`.
- The API MUST allow credentialed browser requests only from `https://pulse.reyslash.com`; all other origins are rejected.
- Only explicitly configured preview origins generated for the Pulse Vercel project are allowed to call the production API. Preview requests remain subject to authentication, CSRF protection, and all API authorization rules; wildcard origins are not allowed.
- CSRF protection uses ASP.NET Core’s antiforgery cookie/header flow, with the cross-origin bootstrap configured for the approved dashboard and API origins.
- HTTPS is terminated at a reverse proxy with automatic certificate renewal.
- Ingestion keys are shown once, stored as keyed hashes, and can be revoked/replaced.
- Production credentials are separate from any future non-production credentials.
- Health check URLs must use public HTTPS and local/private network destinations are rejected.
- Request telemetry excludes IP addresses and user identifiers; request bodies, query strings, and arbitrary headers are not collected.
- The Kinetiq package redacts exception messages and stack traces before transmission, and Pulse applies the same fixed policy again before storage. Categories include API keys, bearer tokens, JWTs, passwords, database connection strings, cloud credentials, private key material, and other common sensitive patterns. Detected values are replaced with category-specific placeholders such as `[REDACTED_API_KEY]`, including suspected matches that may be false positives. Projects cannot weaken or replace this policy.
- Raw request and exception events, including stack traces, are deleted after seven days.
- Invalid/oversized submissions are rejected; ingestion has per-key rate and payload limits.
- Kinetiq buffers telemetry and drops it after brief retries so Pulse failure does not disrupt the monitored application.

## Threats requiring design

The remaining implementation work must define secret generation and verification, URL parsing and DNS rebinding protections for probes, redirect policy, stack trace/message size limits, XSS-safe rendering, and access checks for all project data. Password hashing, session security, CSRF configuration, sign-in lockout/rate limiting, and owner provisioning are implemented for the current M2 slice. The current public-HTTPS-only URL rule still needs robust protection against resolving to private addresses.

The approved probe behavior is to resolve each hostname per probe, reject private or reserved results, connect only to the validated public IP, and retain TLS hostname verification.

AI prompt injection and AI tool authorization are deferred with AI/MCP. A fuller threat model and privacy obligations review remain open.
