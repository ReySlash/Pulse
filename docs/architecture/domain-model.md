# Domain model

## Established concepts

- **Owner account:** one provisioned account with email/password authentication; public registration is disabled.
- **Project:** a monitored application such as Kinetiq, with a display name, unique lowercase slug using letters, numbers, and hyphens, configurable production health URL, and lifecycle state (active or archived).
- **Environment credential:** a revocable ingestion key. Production and staging keys are separate when used; external application staging telemetry is outside MVP scope.
- **Request event:** detailed per-request operational telemetry.
- **Exception event:** detailed exception telemetry, summarized by fingerprint.
- **Probe result:** an outcome for a scheduled health check.
- **Availability incident:** a time interval opened after three consecutive failures and resolved by one successful probe.
- **Metric aggregate:** retained summary data for dashboard buckets, including duration distribution data for p95.

## Relationships and unresolved model details

Events, credentials, probe results, incidents, and aggregates are associated with a project and the production environment. Generic project registration is in the MVP so additional applications can be added without a schema change. A slug is a changeable presentation identifier; the project’s internal identity remains stable. Exact entity cardinality, database keys, soft-delete behavior, archived project identity rules, and aggregate schema are not yet approved. See [data architecture](data-architecture.md).
