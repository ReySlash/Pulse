# Data architecture

## Approved storage direction

PostgreSQL with Entity Framework Core is selected for application configuration, raw telemetry, probe/incident history, and dashboard data. Raw request and exception events are deleted automatically after seven days. Aggregated metrics and availability history are retained indefinitely.

The dashboard uses one-minute buckets for 24 hours and hourly buckets for 7- and 30-day views. p95 must be computed from individual request durations in each bucket. Duration distributions are retained in aggregates so p95 remains available after raw event deletion.

## Project and credential schema

The first non-identity schema uses PostgreSQL UUID keys for `Projects` and `IngestionCredentials`. Projects store a display name, lowercase unique slug, public HTTPS production health URL, active or archived status, and UTC creation/update timestamps. Project identity is independent of slug and health URL changes.

Credentials are immutable history rows associated with a project and explicit environment. They store a non-secret key prefix for indexed candidate lookup, a 32-byte keyed hash, UTC creation time, optional one-way revocation time, and an optional replacement credential reference. A partial unique index permits one active production credential per project. Project and replacement foreign keys restrict deletion so credential history is preserved.

The EF Core migration for this schema is additive to the Identity schema. Raw secrets are not represented in the entity or database model.

Persistence models are module-owned database row representations. They are separate from domain entities so EF Core navigation properties, column constraints, and database-specific types do not leak into domain behavior. The shared `PulseDbContext` composes configurations contributed by each module.

## Open design work

Telemetry and analytics schema, indexes, partitioning, aggregate representation, p95 distribution strategy, deduplication key retention, transaction boundaries, event ordering, late-event handling, retention job batching, and storage growth controls remain unresolved. Indefinite aggregate retention has an acknowledged growth risk.

Automated backups are explicitly excluded from the MVP, so VPS or disk failure may destroy Pulse data. This is an accepted product decision and an operational risk, not a claim that the system is recoverable.
