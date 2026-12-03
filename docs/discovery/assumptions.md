# Assumptions

| Assumption | Why it is being used | Validation needed |
| --- | --- | --- |
| An existing VPS is available and has enough capacity for Pulse and PostgreSQL. | The deployment target is $0/month using an existing VPS. | Verify capacity, network, disk, and whether domain/TLS incur additional costs. |
| Kinetiq can expose a lightweight public HTTPS health endpoint. | External probes are approved and must not rely on application telemetry delivery. | Confirm endpoint behavior and production reachability. |
| Kinetiq can adopt a TypeScript package in its NestJS service. | NestJS package was selected as the initial integration. | Confirm repository/package constraints during implementation planning. |
| Initial telemetry volume stays below 100,000 request events/month. | User-selected planning estimate. | Measure after integration and revisit retention/storage if volume changes. |
| The single owner account is provisioned through protected startup environment configuration, not self-registration. | Public registration is excluded; the M2 API provisions the account idempotently when both owner credentials are supplied. | Validate the first production provisioning run and remove both provisioning variables afterward. |
| Strict redaction can reliably prevent sensitive data from entering stored event fields. | User selected a privacy-first boundary while retaining detailed errors. | Design and test SDK and server-side sanitization, especially exception messages/stacks. |
| Keeping aggregates indefinitely is operationally affordable. | User selected indefinite aggregate/history retention. | Monitor disk growth and set a future review threshold. |
| Losing all Pulse data in a VPS/disk failure is acceptable for MVP. | Automated backups were explicitly declined. | Revisit before relying on Pulse history for important operations. |

Assumptions are not approved product requirements and should be updated when evidence becomes available.
