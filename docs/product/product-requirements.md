# Product requirements

Status terms: **Approved** means selected in discovery. **Open** means the behavior still needs a decision.

| ID | Requirement | Priority | State |
| --- | --- | --- | --- |
| PRD-001 | Pulse MUST provide one authenticated overview of the monitored production application’s availability, request performance, and exceptions. | MVP | Approved |
| PRD-002 | Pulse MUST support Kinetiq as the first monitored application through its NestJS backend integration. | MVP | Approved |
| PRD-003 | Pulse MUST remain useful when unavailable telemetry delivery is dropped; monitoring MUST NOT synchronously block Kinetiq requests. | MVP | Approved |
| PRD-004 | Pulse MUST be a private, single-owner product with no public registration. | MVP | Approved |
| PRD-005 | Pulse MUST run within the owner’s existing VPS at a $0/month incremental hosting target. | MVP | Approved constraint |
| PRD-006 | Pulse MUST keep raw request and exception events for seven days, then delete them; metric aggregates and availability history are retained indefinitely. | MVP | Approved |
| PRD-007 | Pulse MUST support monitoring only the production deployments of monitored applications in the MVP. Pulse itself will have a staging deployment for testing. | MVP | Approved |
| PRD-008 | Pulse SHOULD provide useful AI/MCP access to operational information after the core data and dashboard are established. | Later | Approved deferral; design open |

## Product goals

- Reduce the need to reactively inspect multiple dashboards to understand application status.
- Establish a reliable central history of availability, server errors, and endpoint performance.
- Demonstrate sound C# and ASP.NET Core engineering through a maintainable product.
- Keep recurring costs and operational complexity low.

## Non-goals for the MVP

- Public registration, teams, organizations, billing, or external-customer onboarding.
- Browser analytics, visitor identity, business events, and conversion funnels.
- General structured log ingestion or search.
- Database and infrastructure provider monitoring.
- Notifications outside the dashboard.
- Pulse self-telemetry.
- AI assistant, MCP server, or RAG.
