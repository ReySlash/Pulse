# Risks

| Risk | Effect | Current handling / decision | Remaining work |
| --- | --- | --- | --- |
| Pulse outage or restart loses buffered telemetry | Gaps in request/error history | Bounded in-memory queue, brief retry, then drop | Specify queue bounds, retry policy, and stale-data indication |
| Detailed exception messages and stack traces may contain secrets | Sensitive data exposure | Strict redaction; no request bodies, IPs, user IDs, query strings, or arbitrary headers; seven-day raw retention | Define sanitizer, field limits, access and rendering controls |
| Probe URL can be abused to reach internal services | SSRF and network exposure | Public HTTPS only; reject local/private addresses | Define DNS resolution/rebinding, redirects, ports, and egress controls |
| No automated backups | VPS/disk failure can erase all Pulse data | Explicitly accepted for MVP | Revisit before production if data durability expectations change |
| Indefinite aggregates grow over time | Disk exhaustion and query degradation | Aggregates contain compacted metrics; indefinite retention selected | Define rollups, quotas, storage alerts, and a deletion policy if needed |
| Accurate p95 needs distribution data | Storage and query complexity | Compute from individual durations per bucket and retain distributions | Choose and validate representation at expected load |
| $0/month hosting assumption may fail | Deployment may exceed budget or available capacity | Reuse existing VPS | Verify capacity, bandwidth, domain, and existing incremental costs |
| Local password-only account | Compromised password grants dashboard access | ASP.NET Core Identity password hashing, 12-character minimum, breached-password screening, secure sessions, CSRF, lockout, and account/IP limiting; MFA deferred | Validate manual server/database recovery and revisit MFA before broader use |
| Fixed interval probes can misclassify transient failures | False incidents or delayed recovery | Three failures to open, one success to resolve | Define unhealthy response rules and stale/missed scheduler behavior |
