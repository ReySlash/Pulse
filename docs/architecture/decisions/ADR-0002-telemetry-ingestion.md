# ADR-0002: Use versioned JSON HTTP ingestion with failure-isolated delivery

Status: Accepted  
Date: 2026-11-30

## Context

The first client is Kinetiq’s NestJS backend. The MVP needs detailed request and exception events, must tolerate Pulse outages, and targets modest traffic and low operating cost.

## Decision

Use a versioned JSON-over-HTTP ingestion API with the version in the URL. Deliver from a small TypeScript NestJS package using a bounded in-memory batch, brief retries, then drop. Require event IDs and deduplicate. Reject an entire batch if any event is invalid.

## Alternatives considered

- OTLP as the only initial protocol.
- Supporting both OTLP and a custom event protocol.
- Synchronous delivery or a durable local disk queue.

## Rationale

The selected contract maps directly to MVP events and is straightforward for Kinetiq. Asynchronous bounded delivery limits the impact of Pulse outages on the monitored application.

## Consequences

- Some telemetry can be lost during long outages or client restarts.
- Schema, batch, payload, rate, retry, and deduplication windows must be specified before implementation.
- Future OTLP support remains possible but is not part of MVP.

## Risks

Custom protocol maintenance and version compatibility become Pulse’s responsibility. Data loss must be acceptable and visible enough for a personal monitoring tool.

## Related requirements

ING-001 through ING-009, NFR-004
