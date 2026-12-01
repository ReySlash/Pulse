# ADR-0003: Use PostgreSQL with Entity Framework Core

Status: Accepted  
Date: 2026-11-30

## Context

Pulse needs configuration storage, raw telemetry, availability history, aggregates, and analytical queries at an expected initial volume below 100,000 request events per month.

## Decision

Use PostgreSQL with Entity Framework Core as the initial persistence solution.

## Alternatives considered

- PostgreSQL with SQL-first data access.
- A dedicated time-series database.

## Rationale

PostgreSQL is the user’s preferred database and can support the stated initial scale without an additional storage service. EF Core matches the selected .NET stack.

## Consequences

- Schema, indexing, event retention, deduplication, and percentile distribution design remain open.
- Indefinite aggregate retention requires storage growth monitoring.
- Automated backups are excluded from MVP, leaving data exposed to VPS/disk loss.

## Risks

Incorrect aggregation or unbounded data growth can degrade dashboard queries. The p95 storage approach needs validation before implementation.

## Related requirements

DB-001, DSH-005, NFR-003
