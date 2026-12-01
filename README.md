# Pulse documentation

This documentation records the product and technical discovery for Pulse. Decisions marked **Approved** were selected during discovery; **Proposed** items are recommendations not yet selected; unresolved details remain explicit. Empty files are placeholders for discovery work that has not been completed.

## Product

| Document | Purpose | State |
| --- | --- | --- |
| [Vision](product/vision.md) | Product outcome and audience | Drafted |
| [Problem statement](product/problem-statement.md) | Current pain and intended value | Drafted |
| [Product requirements](product/product-requirements.md) | Product goals and outcome requirements | Drafted |
| [User workflows](product/user-workflows.md) | Agreed primary operating workflow | Drafted |
| [Scope and releases](product/scope-and-releases.md) | MVP boundaries and deferred work | Drafted |
| [Glossary](product/glossary.md) | Shared domain terms | Drafted |

## Specifications

| Document | Purpose | State |
| --- | --- | --- |
| [Functional requirements](specifications/functional-requirements.md) | Agreed product behavior | Drafted; open details noted |
| [Non-functional requirements](specifications/non-functional-requirements.md) | Constraints and quality goals | Drafted; targets incomplete |
| [Telemetry specification](specifications/telemetry-specification.md) | Event types, fields, retention, and privacy | Drafted; protocol details open |
| [Integrations specification](specifications/integrations-specification.md) | Kinetiq integration and health probes | Drafted; package contract open |
| [Analytics specification](specifications/analytics-specification.md) | Dashboard metrics and time windows | Drafted; query details open |
| [API specification](specifications/api-specification.md) | Ingestion and management API contracts | Drafted; wire contracts open |
| [AI specification](specifications/ai-specification.md) | AI/MCP direction | Drafted as a deferral |

## Architecture

| Document | Purpose | State |
| --- | --- | --- |
| [System architecture](architecture/system-architecture.md) | Deployment and runtime shape | Drafted at high level |
| [Module boundaries](architecture/module-boundaries.md) | Backend product areas | Drafted at high level |
| [Domain model](architecture/domain-model.md) | Concepts and relationships | Drafted; persistence model open |
| [Data architecture](architecture/data-architecture.md) | Storage and aggregation design | Drafted; detailed design open |
| [Ingestion pipeline](architecture/ingestion-pipeline.md) | Event delivery and processing | Drafted; limits open |
| [Security architecture](architecture/security-architecture.md) | Security requirements and boundaries | Drafted; threat review open |
| [Deployment architecture](architecture/deployment-architecture.md) | VPS deployment approach | Drafted; operations details open |
| [Technology stack](architecture/technology-stack.md) | Selected and candidate technologies | Drafted; compatibility verification pending |
| [Decision records](architecture/decisions/README.md) | ADR index and decision status | Drafted |

## Quality and planning

| Document | Purpose | State |
| --- | --- | --- |
| [Testing strategy](quality/testing-strategy.md) | Agreed minimum verification | Drafted; detailed suite open |
| [Acceptance criteria](quality/acceptance-criteria.md) | MVP outcome checks | Drafted; numeric criteria open |
| [Performance targets](quality/performance-targets.md) | Measurable performance limits | Awaiting discovery |
| [Implementation plan](planning/implementation-plan.md) | Ordered implementation work | Awaiting discovery completion |
| [Milestones](planning/milestones.md) | Release checkpoints | Awaiting discovery completion |
| [Backlog](planning/backlog.md) | Prioritized implementation items | Awaiting discovery completion |
| [Development workflow](planning/development-workflow.md) | Branching, PR promotion, CI, and deployment flow | Approved workflow; implementation pending |
| [Risks](planning/risks.md) | Known product and operational risks | Drafted |

## Discovery state

| Document | Purpose | State |
| --- | --- | --- |
| [Discovery progress](discovery/discovery-progress.md) | Completed and current discovery stages | Drafted |
| [Decision log](discovery/decision-log.md) | Approved decisions captured so far | Drafted |
| [Open questions](discovery/open-questions.md) | Remaining material decisions | Drafted |
| [Assumptions](discovery/assumptions.md) | Working assumptions requiring validation | Drafted |

Update this index as discovery fills in the remaining specifications. Empty placeholders are intentional and should be populated only when enough information is established.
