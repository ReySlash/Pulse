# Non-functional requirements

## Established constraints and targets

| ID | Requirement | Target / state |
| --- | --- | --- |
| NFR-001 | The first release should be usable within approximately 4–8 weeks of implementation. | Planning target; not a schedule commitment |
| NFR-002 | Initial expected request event volume is below 100,000 per month. | Planning estimate |
| NFR-003 | Incremental monthly infrastructure spending is targeted at $0 using an existing VPS. | Constraint; VPS resource capacity is unknown |
| NFR-004 | Kinetiq MUST continue operating when Pulse is unavailable. | Bounded asynchronous in-memory delivery; brief retry then drop |
| NFR-005 | Health probes MUST time out after two seconds and run every 60 seconds. | Approved functional target |
| NFR-006 | The dashboard MUST refresh every 60 seconds. | Approved functional target |
| NFR-007 | Raw telemetry MUST be deleted after seven days; aggregates and availability history are retained indefinitely. | Approved retention policy |
| NFR-008 | Pulse MUST provide TLS through a reverse proxy with automatic certificate renewal. | Deployment requirement |
| NFR-009 | Pulse MUST use UTC for storage and browser-local time for display. | Approved |

## Quality goals

The system should be maintainable by one developer, portable through containers, and observable enough to diagnose Pulse failures. Telemetry should be isolated from Kinetiq’s request path. Sensitive fields should be excluded by default.

Numeric throughput, latency, availability, resource, backup/recovery, accessibility, and dashboard query targets remain to be established. See [performance targets](../quality/performance-targets.md) and [open questions](../discovery/open-questions.md).
