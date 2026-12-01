# Glossary

| Term | Meaning in Pulse |
| --- | --- |
| Project | A monitored application registered in Pulse, initially Kinetiq. The exact domain model is open. |
| Environment | A deployment context. The MVP monitors only production deployments of external projects. Pulse itself has a staging deployment. |
| Request event | A detailed record for one NestJS backend request, containing the agreed route and operational fields. |
| Route template | A framework-resolved route pattern such as `/orders/:id`; unmatched requests use a fixed `unmatched route` label. |
| Exception event | A detailed exception record with type, message, stack trace, timestamp, route, status code, and environment. |
| Health probe | A Pulse-originated HTTPS request to a configured public health endpoint. |
| Availability incident | A period marked unavailable after three consecutive failed/unhealthy probes; resolved by one successful probe. |
| Error rate | The share of request events whose HTTP status is 5xx. HTTP 4xx responses are not counted as request errors. |
| p95 duration | The 95th percentile of individual request durations in a selected aggregation bucket. |
| Raw telemetry | Individual request and exception events, retained for seven days. |
| Aggregate | Derived metric data retained indefinitely; duration distributions are retained to support p95 reporting. |
