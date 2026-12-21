# Backend API refactor plan

## Outcome

Pulse’s ASP.NET Core API will expose the MVP’s operational capabilities through clear resource endpoints, stable request and response contracts, consistent HTTP semantics, and predictable error responses. The plan preserves the existing minimal API style and adds only the contracts required by approved user stories.

This document records the backend refactor plan. It does not change the API.

## Current state

- The API targets .NET 10 and uses minimal APIs.
- Project endpoints, ingestion endpoints, auth endpoints, and system endpoints are grouped in static mapping classes.
- `Program.cs` registers OpenAPI, validation, PostgreSQL, Identity, authorization, and concrete services.
- Project list and registration endpoints return anonymous response objects.
- Some endpoints inject repositories directly and services are registered by concrete type.
- Endpoint metadata is sparse, so the OpenAPI document does not fully describe the contracts.
- Error handling returns Problem Details for database failures but falls back to an empty 500 response for other unhandled exceptions.
- Ingestion authentication loads all projects and verifies each stored key in memory.
- Current project data includes identity, environment, health URL, hashed ingestion key, and creation time.
- Current request data includes timestamp, route template, status code, duration, environment, and project ID.
- Exception, retention, project update, and archive behavior are not implemented.

## API conventions for the refactor

- Keep minimal APIs and organize endpoints by resource.
- Define dedicated sealed record request and response DTOs; do not expose persistence entities or anonymous response shapes.
- Add XML summaries to API DTOs.
- Use `DateTimeOffset` for API timestamps.
- Accept and forward `CancellationToken` through every asynchronous endpoint and service call.
- Prefer `TypedResults` with explicit result unions for endpoints with multiple outcomes.
- Return `201 Created` with a `Location` header for creation, `204 No Content` for deletion, and explicit `400`, `404`, `409`, and `401` responses where applicable.
- Add endpoint names, summaries, descriptions, and response metadata for OpenAPI.
- Use RFC 7807 Problem Details consistently for validation, domain, authentication, not-found, conflict, and unexpected failures.
- Put domain-to-HTTP exception mapping in centralized middleware or exception handlers rather than repeating try/catch blocks in endpoint lambdas.
- Define interfaces for application services and register the interfaces in dependency injection.
- Keep persistence and query optimization decisions separate from the HTTP contract work.

## Resource plan

### Projects

Refine the existing project list and registration contracts, then add the user-facing lifecycle operations already approved in the backlog:

- list production projects without exposing ingestion keys;
- register a project and return the one-time raw ingestion key;
- update a project’s HTTPS health URL;
- rotate the ingestion key and invalidate the previous key;
- archive a project while preserving historical reads.

The update and archive contracts must define whether archived projects remain selectable, how ingestion is rejected, and how historical dashboards are marked read-only before implementation begins.

### Request telemetry and metrics

Preserve the existing request event contract and metrics ranges while moving the HTTP surface to explicit DTOs and metadata. The metrics response should make the selected range and project identity unambiguous for the frontend.

Retention remains a separate product story. Raw request and exception events expire after seven days; aggregate metrics and availability history remain available indefinitely.

### Availability

Implemented for the current availability story:

- Health probes run against each registered HTTPS health URL every 60 seconds
  with a two-second timeout.
- Three consecutive failed or unhealthy probes open an active incident; one
  subsequent successful probe resolves it.
- `GET /api/v1/projects/{projectId}/availability` exposes current status and
  incident history.

The API contract represents the configured health URL, probe outcomes, current
availability state, and incident history. The approved incident rule is three
consecutive failed or unhealthy probes to open an incident and one successful
probe to resolve it.

The API contract must distinguish current status from historical incidents and must be safe to refresh from the project detail dashboard.

### Exceptions

Add exception ingestion, grouped exception reads, and detailed recent examples. The contract must expose the approved fields: type, message, stack trace, timestamp, route, status code, and environment. Raw details follow the seven-day retention boundary.

Grouping identity and ordering are still consequential product decisions and must be confirmed before implementation.

### Kinetiq telemetry delivery

Create a separate integration story for the Kinetiq sender package and non-blocking delivery. The sender must not synchronously block production requests when Pulse is unavailable, and delivery failures must remain useful to the application owner without changing the dashboard contracts.

## Delivery order

1. Stabilize project and metrics DTOs, service interfaces, OpenAPI metadata, and centralized Problem Details behavior without changing approved endpoint outcomes.
2. Add project health URL update and archive contracts.
3. Add health probes and incident history. Completed for the current story.
4. Add exception ingestion, grouping, and detail contracts.
5. Implement retention for raw telemetry while preserving aggregates and availability history.
6. Implement the non-blocking Kinetiq sender integration.

Each endpoint change requires focused API tests, OpenAPI verification, and a `.http` request example. The existing frontend can consume the new contracts incrementally through the approved vertical slices.

## Known risks and blockers

- The current integration suite cannot connect to PostgreSQL in this environment because the configured database requires a password that is not supplied. The API build succeeds with zero warnings and errors.
- The current API has no availability or exception persistence model, so those stories require data-model decisions in addition to endpoint work.
- The project update and archive semantics need confirmation before implementation.
- Exception grouping identity needs confirmation before the API contract is fixed.
