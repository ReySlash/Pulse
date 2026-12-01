# ADR-0001: Use an ASP.NET Core modular monolith

Status: Accepted  
Date: 2026-11-30

## Context

Pulse is a solo-developer product with a low expected initial event volume, a low operating budget, and several related capabilities that can ship together.

## Decision

Build one ASP.NET Core backend as a modular monolith, organized around product responsibilities. Run background probes and retention work as hosted services in the backend.

## Alternatives considered

- A simple unstructured single-project API.
- Independently deployed ingestion, monitoring, and dashboard services.

## Rationale

One deployment keeps operations manageable. Product-oriented boundaries preserve room for growth without introducing independent service deployments before scale requires them.

## Consequences

- Modules, dependency rules, and internal API boundaries still need design.
- The API and background services share a deployment and operational failure domain.
- Independent scaling is deferred until evidence justifies it.

## Risks

Poorly controlled dependencies could erode module boundaries; over-structuring could slow a solo developer.

## Related requirements

NFR-001, PRD-005, MON-001, DB-001
