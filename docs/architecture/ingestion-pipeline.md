# Ingestion pipeline

```mermaid
sequenceDiagram
  participant App as Kinetiq NestJS
  participant SDK as Pulse TypeScript package
  participant API as Pulse ingestion API
  participant DB as PostgreSQL
  App->>SDK: Request/exception event
  SDK->>SDK: Add to bounded in-memory batch
  SDK->>API: Versioned JSON batch; brief retry on failure
  API->>API: Authenticate key, enforce limits, validate all events
  API->>DB: Deduplicate and persist accepted events
  API-->>SDK: Accepted and duplicate counts
  Note over SDK: If Pulse remains unavailable, drop telemetry
```

## Established behavior

The client is asynchronous and failure-isolated from Kinetiq’s request path. The API validates a batch atomically, rejects invalid batches with validation detail, deduplicates by event ID, and reports accepted and duplicate counts. Per-key rate and payload limits are required.

## Open pipeline details

Authentication header format, event and batch schemas, bounds, retry count/backoff, batch flush conditions, deduplication retention, database write strategy, and overload response behavior remain open.
