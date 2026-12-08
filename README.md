# Pulse documentation

This documentation records the product and technical discovery for Pulse. Decisions marked **Approved** were selected during discovery; **Proposed** items are recommendations not yet selected; unresolved details remain explicit. Empty files are placeholders for discovery work that has not been completed.

## Product

| Document | Purpose | State |
| --- | --- | --- |
| [Vision](docs/product/vision.md) | Product outcome and audience | Drafted |
| [Problem statement](docs/product/problem-statement.md) | Current pain and intended value | Drafted |
| [Product requirements](docs/product/product-requirements.md) | Product goals and outcome requirements | Drafted |
| [User workflows](docs/product/user-workflows.md) | Agreed primary operating workflow | Drafted |
| [Scope and releases](docs/product/scope-and-releases.md) | MVP boundaries and deferred work | Drafted |
| [Glossary](docs/product/glossary.md) | Shared domain terms | Drafted |

## Specifications

| Document | Purpose | State |
| --- | --- | --- |
| [Functional requirements](docs/specifications/functional-requirements.md) | Agreed product behavior | Drafted; open details noted |
| [Non-functional requirements](docs/specifications/non-functional-requirements.md) | Constraints and quality goals | Drafted; targets incomplete |
| [Telemetry specification](docs/specifications/telemetry-specification.md) | Event types, fields, retention, and privacy | Drafted; protocol details open |
| [Integrations specification](docs/specifications/integrations-specification.md) | Kinetiq integration and health probes | Drafted; package contract open |
| [Analytics specification](docs/specifications/analytics-specification.md) | Dashboard metrics and time windows | Drafted; query details open |
| [API specification](docs/specifications/api-specification.md) | Ingestion and management API contracts | Drafted; wire contracts open |
| [AI specification](docs/specifications/ai-specification.md) | AI/MCP direction | Drafted as a deferral |

## Architecture

| Document | Purpose | State |
| --- | --- | --- |
| [System architecture](docs/architecture/system-architecture.md) | Deployment and runtime shape | Drafted at high level |
| [Monorepo structure](docs/architecture/monorepo-structure.md) | Application and dependency boundaries | Foundation and Projects module implemented; remaining product modules pending |
| [Module boundaries](docs/architecture/module-boundaries.md) | Backend product areas | Drafted at high level |
| [Domain model](docs/architecture/domain-model.md) | Concepts and relationships | Drafted; persistence model open |
| [Data architecture](docs/architecture/data-architecture.md) | Storage and aggregation design | Drafted; detailed design open |
| [Ingestion pipeline](docs/architecture/ingestion-pipeline.md) | Event delivery and processing | Drafted; limits open |
| [Security architecture](docs/architecture/security-architecture.md) | Security requirements and boundaries | Drafted; threat review open |
| [Deployment architecture](docs/architecture/deployment-architecture.md) | VPS and Vercel deployment topology | Approved topology; execution details pending |
| [Technology stack](docs/architecture/technology-stack.md) | Selected and candidate technologies | Drafted; foundation compatibility verified |
| [Decision records](docs/architecture/decisions/README.md) | ADR index and decision status | Drafted |

## Quality and planning

| Document | Purpose | State |
| --- | --- | --- |
| [Testing strategy](docs/quality/testing-strategy.md) | Agreed minimum verification | Drafted; detailed suite open |
| [Mutation testing](docs/quality/mutation-testing.md) | Local contract-first mutation review workflow | Implemented for Projects; baseline-only |
| [Acceptance criteria](docs/quality/acceptance-criteria.md) | MVP outcome checks | Drafted; numeric criteria open |
| [Performance targets](docs/quality/performance-targets.md) | Measurable performance limits | Open; numeric targets pending |
| [Implementation plan](docs/planning/implementation-plan.md) | Ordered implementation work | M1 complete; M2 identity and Projects management implemented, M3 next |
| [Milestones](docs/planning/milestones.md) | Release checkpoints | M1 complete; M2 Projects slice implemented, remaining M2 work active |
| [Backlog](docs/planning/backlog.md) | Prioritized implementation items | M2 project management implemented; dashboard navigation and M3 telemetry remain |
| [Development workflow](docs/planning/development-workflow.md) | Branching, PR promotion, CI, and deployment flow | Approved; repository and application checks present |
| [Risks](docs/quality/risks.md) | Known product and operational risks | Drafted |

## Discovery state

| Document | Purpose | State |
| --- | --- | --- |
| [Discovery progress](docs/discovery/discovery-progress.md) | Completed and current discovery stages | Drafted |
| [Decision log](docs/discovery/decision-log.md) | Approved decisions captured so far | Drafted |
| [Open questions](docs/discovery/open-questions.md) | Remaining material decisions | Drafted |
| [Assumptions](docs/discovery/assumptions.md) | Working assumptions requiring validation | Drafted |

Update this index as discovery fills in the remaining specifications. Empty placeholders are intentional and should be populated only when enough information is established.
