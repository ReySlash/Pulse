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
| DEC-032 | Redact common secrets and sensitive patterns from exception messages and stack traces before transmission and storage, using one fixed Pulse policy that projects cannot weaken or replace. | Approved; exact rules open |
| DEC-033 | Group matching exceptions by exception type and normalized message, removing changing values such as identifiers before fingerprinting. | Approved; normalization rules open |
| DEC-034 | Exception message normalization removes UUIDs, numeric IDs, email addresses, URLs, timestamps, and request-specific tokens. | Approved; exact pattern definitions open |
| DEC-035 | If normalization removes or trivializes the exception message, use the exception type plus the fixed `normalized-message` placeholder. | Approved |
| DEC-036 | The fixed redaction policy removes API keys, bearer tokens, JWTs, passwords, database connection strings, cloud credentials, private key material, and other common sensitive patterns from exception messages and stack traces. | Approved; exact detectors open |
| DEC-037 | Test every supported redaction category with unit tests and verify through integration tests that redacted values are absent from stored telemetry. | Approved |
| DEC-038 | Replace detected sensitive values with category-specific placeholders, such as `[REDACTED_API_KEY]`. | Approved |
| DEC-039 | Apply the fixed redaction policy in the Kinetiq package before transmission and again in Pulse before storage. | Approved |
| DEC-040 | Redact suspected secret matches even when they may be false positives. | Approved |
| DEC-041 | Limit each ingestion batch to 500 events or 1 MB, whichever is reached first. | Approved |
| DEC-042 | Limit each ingestion key to 60 requests per minute. | Approved |
| DEC-043 | Accept event timestamps from 10 minutes in the past through 2 minutes in the future relative to Pulse time. | Approved |
| DEC-044 | Retain event IDs for seven days for deduplication. | Approved |
| DEC-045 | Limit each serialized telemetry event to 64 KB. | Approved |
| DEC-046 | Retry failed ingestion requests up to five times over about two minutes, then drop the batch. | Approved |
| DEC-047 | Flush the client batch at 500 events or 10 seconds, whichever comes first. | Approved |
| DEC-048 | Cap the client’s in-memory queue at 2,000 events or 4 MB, whichever is reached first. | Approved |
| DEC-049 | During Kinetiq shutdown, attempt a short graceful flush, then drop remaining queued telemetry. | Approved |
| DEC-050 | Surface dropped telemetry through an optional injected logger with rate-limited warnings. | Approved |
| DEC-051 | Use one shared telemetry batch envelope with an explicit event type, common fields, and type-specific request or exception fields. | Approved |
| DEC-052 | Accept only `request` and `exception` event types in the MVP; reject unknown event types. | Approved |
| DEC-053 | Require `eventId`, `eventType`, `timestamp`, and `environment` on every event; use the ingestion key for project identity. | Approved |
| DEC-054 | Represent request duration as an integer number of milliseconds. | Approved |
| DEC-055 | Require request status codes to be integers from 100 through 599. | Approved |
| DEC-056 | Restrict request methods to `GET`, `POST`, `PUT`, `PATCH`, `DELETE`, `HEAD`, and `OPTIONS`. | Approved |
| DEC-057 | Accept only `production` as the external application environment value in the MVP. | Approved |
| DEC-058 | Require non-empty exception type, message, and stack trace fields, plus validated route template and 100–599 status code. | Approved |
| DEC-059 | Successful ingestion responses include accepted count, duplicate count, and a server-generated request ID. | Approved |
| DEC-060 | Rejected ingestion responses include request ID, machine-readable code, human-readable message, and field-level errors. | Approved |
| DEC-061 | Map ingestion failures to HTTP 400 for validation, 401 for invalid keys, 413 for oversized payloads, and 429 for rate limits. | Approved |
| DEC-062 | Include `Retry-After` seconds in HTTP 429 responses. | Approved |
| DEC-063 | Send ingestion keys in the `Authorization: Bearer <key>` header. | Approved |
| DEC-064 | Generate ingestion keys with a `pulse_` prefix followed by 32 cryptographically random bytes encoded as URL-safe Base64. | Approved |
| DEC-065 | Keep `/api/v1` backward-compatible and introduce `/api/v2` for breaking ingestion contract changes. | Approved |
| DEC-066 | Receive both request and exception batches at `POST /api/v1/telemetry/events`. | Approved |
| DEC-067 | Require UTF-8 `application/json` and exclude compressed request bodies from the MVP. | Approved |
| DEC-068 | Use an `events` array as the top-level JSON batch property. | Approved |
| DEC-069 | Use client-generated UUIDv4 values for event IDs. | Approved |
| DEC-070 | Serialize event timestamps as ISO 8601 UTC strings with a `Z` suffix. | Approved |
| DEC-071 | Require an owner password of at least 12 characters and reject known breached passwords without composition rules. | Approved |
| DEC-072 | Expire dashboard sessions after 8 hours of inactivity or 7 days absolute, whichever comes first. | Approved |
| DEC-073 | Protect sign-in with account and IP rate limits plus temporary lockouts after repeated failures. | Approved |
| DEC-074 | Use manual database or server-admin recovery for a forgotten owner password; exclude email reset from the MVP. | Approved |
| DEC-075 | Use ASP.NET Core Identity’s maintained `PasswordHasher` for MVP passwords; evaluate Argon2id after the MVP. | Approved |
| DEC-076 | Authenticate the dashboard with secure, HttpOnly, SameSite=Lax cookies and CSRF protection. | Approved |
| DEC-077 | Deploy the React/Vite dashboard on Vercel’s free tier and keep the API/PostgreSQL on the existing VPS for the MVP. | Approved target; plan limits and origin arrangement open |
| DEC-078 | Use separate custom subdomains under `reyslash.com` for the Vercel dashboard and VPS API. | Approved; exact names open |
| DEC-079 | Use `pulse.reyslash.com` for the dashboard and `pulse-api.reyslash.com` for the API. | Approved |
| DEC-083 | Use Vercel autogenerated preview URLs for frontend staging; do not deploy a separate staging API in the MVP. | Approved |
| DEC-084 | Allow only explicitly configured Pulse Vercel preview origins to call the production API, subject to normal authentication and CSRF controls. Wildcard origins are excluded. | Approved; deployment allowlist is the MVP control |
| DEC-085 | Limit preview API access to URLs generated for the Pulse Vercel project; unrelated Vercel deployments are rejected. | Approved |
| DEC-086 | Provide generic project registration in the MVP so any number of production applications can be added; Kinetiq remains first. | Approved |
| DEC-087 | Require each project to have a display name, unique slug, and public HTTPS production health URL. | Approved |
| DEC-088 | Project slugs use lowercase letters, numbers, and hyphens. | Approved |
| DEC-089 | Allow project slug changes while preserving internal identity and telemetry history. | Approved |
| DEC-090 | Switch immediately to an edited health URL and reset probe failure/recovery counters. | Approved |
| DEC-091 | Follow up to three health-probe redirects, requiring every destination to remain public HTTPS. | Approved |
| DEC-092 | Resolve health-probe hostnames per request, reject private/reserved addresses, connect to the validated public IP, and preserve TLS hostname verification. | Approved |
| DEC-093 | Limit health-probe concurrency to 10 simultaneous probes. | Approved |
| DEC-094 | Record missed scheduled probes as `monitoring_gap` and exclude them from application availability calculations. | Approved |
| DEC-095 | Show `Availability unavailable` with the monitoring-gap interval when a selected period has no eligible probe results. | Approved |
| DEC-096 | Show `Monitoring unavailable` as the current status during an active monitoring gap. | Approved |
| DEC-097 | After a monitoring gap, use the first eligible probe result to restore current status while preserving the three-failure incident threshold. | Approved |
| DEC-098 | Require health probes to return HTTP 2xx and a JSON body containing `{ "status": "healthy" }`. | Approved |
| DEC-099 | Require health probe responses to use `application/json` and remain within a 4 KB body limit. | Approved |
| DEC-100 | Ignore additional JSON fields in a valid health response and validate only the `status` field for MVP availability. | Approved |
| DEC-101 | Show one summary card per active project with current status, uptime, 5xx error rate, p95 duration, and recent exception count. | Approved |
| DEC-102 | Order active project cards with unhealthy/monitoring-unavailable projects first, then healthy projects alphabetically. | Approved |
| DEC-103 | Provide a separate archived-projects navigation section with read-only historical dashboards. | Approved |
| DEC-104 | Use a fixed last-24-hours range for overview-card metrics, independent of detailed dashboard range selection. | Approved |
| DEC-105 | Show `Awaiting telemetry` with setup instructions when a project has no telemetry. | Approved |
| DEC-106 | Show last-known metrics with a `Data stale` indicator and last-updated time when telemetry is stale. | Approved |
| DEC-107 | Mark telemetry stale after five minutes without a successfully ingested event; keep it separate from probe-based availability. | Approved |
| DEC-108 | On dashboard API failure, retain last successful data, show `Unable to refresh`, and retry at the next 60-second refresh. | Approved |
| DEC-109 | Provide a `Refresh now` control for immediate dashboard retry. | Approved |
| DEC-110 | Use skeleton placeholders for cards, charts, and lists during initial dashboard loading. | Approved |
| DEC-111 | Default project detail pages to the last 24 hours. | Approved |
| DEC-112 | Include Overview, Availability, Request Performance, and Exceptions sections on project detail pages. | Approved |
| DEC-113 | Show the top 10 route/method combinations by request count and paginate remaining combinations. | Approved |
| DEC-114 | Show method, route template, request count, 5xx error rate, and p95 duration in request-performance rows. | Approved |
| DEC-115 | Sort request-performance rows by request count descending by default and support sorting by request count, error rate, or p95 duration. | Approved |
| DEC-116 | Show the top 10 exception groups by count with type, normalized message, count, first seen, and last seen. | Approved |
| DEC-117 | Show five recent redacted examples when an exception group is opened. | Approved |
| DEC-118 | Use `preview` as the shared review/integration branch, promote reviewed and CI-passing changes to `main`, and delete short-lived feature branches after merge. | Approved |
| DEC-080 | Allow credentialed browser API requests only from `https://pulse.reyslash.com`; reject all other origins. | Approved |
| DEC-081 | Use ASP.NET Core’s antiforgery cookie/header flow for dashboard CSRF protection. | Approved |
| DEC-082 | Use a Vercel CNAME for `pulse.reyslash.com` and an A/AAAA record to the VPS for `pulse-api.reyslash.com`. | Approved |
| DEC-119 | Use PostgreSQL UUID primary keys for projects and ingestion credentials so internal identity remains stable across mutable slugs and future telemetry history. | Approved |
| DEC-120 | Preserve the approved `pulse_` credential format and store a non-secret key prefix plus a keyed hash for indexed lookup and verification; raw secrets are never persisted. | Approved |
| DEC-121 | Store credential replacement as immutable history: insert a new credential, revoke the previous row once, and retain an optional replacement reference. | Approved |
| DEC-122 | Update `Project.UpdatedAt` on every mutable project change; keep credential creation immutable and record one-way revocation timestamps. | Approved |
| DEC-123 | Allow one active production credential per project and retain revoked credentials for auditability and future history references. | Approved |
| DEC-124 | Initial project-domain milestone was scoped to persistence, domain validation, EF Core configuration, migration, and tests; authenticated management endpoints were initially deferred. | Superseded by DEC-129 |
| DEC-125 | Organize the ASP.NET Core backend as a modular monolith with product modules under `Modules/{ModuleName}` and Domain, Application, Infrastructure, and Presentation layers owned by each module. | Approved |
| DEC-126 | Keep domain entities separate from database row models. Use `{Name}Entity` for domain entities, `{Name}Model` for persistence models, and `{Name}ModelConfiguration` for EF Core mappings. | Approved |
| DEC-127 | Keep shared `PulseDbContext` composition in infrastructure persistence; modules contribute their own persistence configurations and do not depend on one global models folder. | Approved |
| DEC-128 | Keep Projects application use cases persistence-independent: commands, handlers, result DTOs, repository ports, and unit-of-work ports live under `Modules/Projects/Application`; EF adapters and HTTP presentation remain outside the application layer. | Approved |
| DEC-129 | Wire the Projects module through authenticated owner-only controllers that delegate to application handlers; generated ingestion secrets are returned only by create/replace responses and never by persistence reads. | Approved |
| DEC-130 | Perform credential replacement through one database transaction that revokes the current credential, inserts the replacement, and links the history rows while preserving the active-credential uniqueness invariant. | Approved |
| DEC-131 | Trim project display names and require 1–200 characters. | Approved |
| DEC-132 | Treat archive and restore as idempotent successful no-ops that do not change `UpdatedAt` when the requested state already applies. | Approved |
| DEC-133 | Keep staging credentials explicit in the model but defer staging issuance and replacement from the MVP. | Approved |
| DEC-134 | Reject null project and credential values and empty project PATCH requests with deterministic `400 Bad Request` validation responses. | Approved |
| DEC-135 | Validate `IngestionCredentials:HmacKeyBase64` at application startup and fail fast when it is missing or invalid. | Approved |
| DEC-136 | Allow credential revocation after project archival for security cleanup while blocking new issuance and replacement. | Approved |
| DEC-137 | Require credential replacement links to remain within the same project and environment. | Approved |
| DEC-138 | Treat invalid persisted project status or credential environment values as data-integrity failures; fail closed with controlled diagnostics and no fallback coercion. | Approved |
| DEC-139 | Preserve database uniqueness for slugs and active production credentials and expose concurrent uniqueness conflicts as HTTP 409 responses. | Approved |

See [open questions](open-questions.md) and the accepted [architecture decision records](../architecture/decisions/README.md).
