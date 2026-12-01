# Data architecture

## Approved storage direction

PostgreSQL with Entity Framework Core is selected for application configuration, raw telemetry, probe/incident history, and dashboard data. Raw request and exception events are deleted automatically after seven days. Aggregated metrics and availability history are retained indefinitely.

The dashboard uses one-minute buckets for 24 hours and hourly buckets for 7- and 30-day views. p95 must be computed from individual request durations in each bucket. Duration distributions are retained in aggregates so p95 remains available after raw event deletion.

## Open design work

The schema, indexes, partitioning, aggregate representation, p95 distribution strategy, deduplication key retention, transaction boundaries, event ordering, late-event handling, retention job batching, migrations, and storage growth controls remain unresolved. Indefinite aggregate retention has an acknowledged growth risk.

Automated backups are explicitly excluded from the MVP, so VPS or disk failure may destroy Pulse data. This is an accepted product decision and an operational risk, not a claim that the system is recoverable.
