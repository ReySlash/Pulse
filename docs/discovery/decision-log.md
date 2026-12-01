# Decision log

Decisions below were selected by the user during discovery. Recommendations not selected are not recorded as decisions.

| ID | Decision | Status |
| --- | --- | --- |
| DEC-001 | Initial audience is the owner only; no public product onboarding in MVP. | Approved |
| DEC-002 | First integration is Kinetiq; first useful outcome is a daily operational dashboard within an aspirational 4–8 weeks. | Approved |
| DEC-003 | MVP focuses on availability, errors, and request performance; application telemetry only plus external health probes. | Approved |
| DEC-004 | Monitor production deployments of external projects only; Pulse has its own staging deployment. | Approved |
| DEC-005 | Instrument Kinetiq NestJS backend only through a small TypeScript package with middleware/interceptors. | Approved |
| DEC-006 | Use versioned JSON over HTTP, with version in URL. | Approved |
| DEC-007 | Request events contain route template, method, status, duration, timestamp, and environment. Do not collect IP or user ID. | Approved |
| DEC-008 | Exception events contain type, message, stack trace, timestamp, route, status, and environment; group by fingerprint with counts/recent examples. | Approved |
| DEC-009 | Strict redaction; no request body, query string, or arbitrary headers. | Approved |
| DEC-010 | Bounded in-memory client batch, brief retry, then drop; telemetry must not block application requests. | Approved |
| DEC-011 | Event IDs and deduplication; atomic batch validation; return accepted and duplicate counts; standard validation errors. | Approved |
| DEC-012 | Per-key rate and payload limits are required; numeric limits remain open. | Approved |
| DEC-013 | Use separate ingestion credentials per environment where applicable; production key shown once, keyed hash stored, revocable/reissuable. | Approved |
| DEC-014 | Health URL is entered at registration and editable without losing history; only public HTTPS URLs allowed. | Approved |
| DEC-015 | Probe every 60 seconds, two-second timeout; open after three consecutive failures; resolve after one successful probe. | Approved |
| DEC-016 | Availability percentage is successful probe time divided by scheduled probe time; show incident timeline. | Approved |
| DEC-017 | Request error means HTTP 5xx; group request metrics by route template and method; unmatched requests use a fixed label. | Approved |
| DEC-018 | Dashboard ranges: 24 hours, 7 days, 30 days; refresh every 60 seconds; UTC storage and browser-local display. | Approved |
| DEC-019 | Use one-minute buckets for 24 hours and hourly buckets for 7/30 days; compute p95 from individual durations and retain duration distributions. | Approved |
| DEC-020 | Raw request and exception events expire after seven days; aggregates and availability history retained indefinitely; archived projects use same policy. | Approved |
| DEC-021 | Archive stops collection/probing but leaves historical dashboards read-only. | Approved |
| DEC-022 | No log search, browser analytics, custom/runtime metrics, database or infrastructure monitoring, outbound alerts, or manual incident controls in MVP. | Approved |
| DEC-023 | Dashboard uses local email/password, owner account provisioned at setup, no public registration, MFA deferred. | Approved |
| DEC-024 | Run ASP.NET Core modular monolith with PostgreSQL and EF Core; background probes/cleanup run in hosted services. | Approved |
| DEC-025 | Target .NET 10/C# 14; verify support and package compatibility before implementation. | Approved target; verification pending |
| DEC-026 | React, TypeScript, and Vite dashboard. | Approved |
| DEC-027 | Deploy Pulse and PostgreSQL via Docker Compose on existing VPS, behind reverse proxy with automatic TLS; $0/month target. | Approved target; feasibility unverified |
| DEC-028 | No automated backups in MVP; VPS/disk failure can erase data. | Approved with explicit risk |
| DEC-029 | No Pulse self-telemetry in MVP; AI/MCP deferred until after MVP. | Approved |
| DEC-030 | Minimum verification: unit and integration tests plus one sign-in-to-dashboard end-to-end flow. | Approved |
| DEC-031 | Documentation is written in stages; create the requested file tree, leaving documents empty when discovery has not supplied content. | Approved |

See [open questions](open-questions.md) and the accepted [architecture decision records](../architecture/decisions/README.md).
