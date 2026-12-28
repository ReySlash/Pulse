# Frontend refactor plan

## Outcome

Pulse will become a routed private operations dashboard for one owner. The frontend will make the approved MVP capabilities easy to scan and investigate while keeping project management separate from operational monitoring.

This document records the agreed screen plan and implementation order. It is a plan only; it does not change the frontend.

## Current state

- The web app is a Vite SPA with React 19, Tailwind CSS v4, shadcn base-nova components, and TanStack Query.
- The app has explicit `/sign-in`, `/overview`, `/projects`, and project-detail routes with an authenticated layout.
- Authentication uses a session boundary and redirects unauthenticated users to `/sign-in`.
- Project registration lives on the Projects screen; Overview links to Projects when no project exists.
- The API base URL supports `VITE_API_BASE_URL` and defaults to the local API launch port during development.
- Metrics, availability, and exception sections use shadcn Select, Alert, Empty, and Skeleton components for their states.
- Existing frontend lint and production build checks pass.

## MVP screens and routes

| Route | Purpose |
| --- | --- |
| `/sign-in` | Sign in to the private owner account. |
| `/overview` | Show project-level status cards and link to a project’s operational view. |
| `/projects` | List monitored applications and start project registration. |
| `/projects/:projectId` | Show one project’s availability, incidents, request performance, and exception groups on one scannable dashboard. |
| `/projects/:projectId/settings` | Update the health URL, rotate the ingestion key, and archive the project. |
| `/projects/:projectId/exceptions/:groupId` | Show recent detailed examples for an exception group. |

Authenticated screens use a responsive sidebar with Overview, Projects, selected-project context, Settings, and the owner account action.

The project detail route is the operational dashboard. It shows one selected production project at a time and includes a project switcher, availability summary, incident history, request performance for 24-hour, 7-day, and 30-day ranges, and grouped exceptions. Exception details use a dedicated route.

## Vertical implementation slices

### 1. Application shell and routing

- Add explicit React Router routes and an authenticated layout.
- Replace optimistic sign-in state with a real session boundary and unauthorized redirects.
- Add the responsive sidebar and route-level loading/error boundaries.
- Verify direct navigation, reload behavior, sign-in, and sign-out behavior.

### 2. Projects management

- Move registration from the overview dialog to the dedicated Projects screen.
- Preserve one-time ingestion-key reveal after successful registration.
- Add loading, error, empty, validation, and success states.
- Verify registration, cancellation, duplicate slugs, and reload persistence.

### 3. Project detail and request performance

- Add the project switcher and project detail route.
- Move the existing request metrics experience to the project dashboard.
- Preserve the three approved time ranges and no-telemetry behavior.
- Verify populated, changed-range, empty, and service-error states.

### 4. Availability and incident history

- Confirm the availability API contract before UI implementation.
- Add current status and incident history to the project dashboard.
- Cover healthy, active incident, resolved incident, unavailable data, and loading states.

### 5. Exceptions

- Confirm exception ingestion, grouping, and detail API contracts.
- Add grouped exceptions to the project dashboard.
- Add exception detail navigation for recent examples.
- Cover empty, loading, unavailable, and detail states.

### 6. Project settings

- Confirm update and archive API contracts.
- Add health URL editing, ingestion-key rotation, and archive behavior.
- Preserve read-only access to historical dashboards for archived projects.
- Verify confirmation, error, success, and post-action navigation states.

Each slice is independently testable and stops for owner review before the next slice begins. The first slice provides the smallest useful shell for all later screens.

## Frontend standards

- Use shadcn components before custom markup, with semantic color tokens and accessible states.
- Use `FieldGroup` and `Field` for forms, `Select` or `ToggleGroup` for bounded choices, `Badge` for status, `Alert` for errors, `Empty` for no data, and `Skeleton` for loading.
- Use React Router for explicit routes and URL parameters.
- Keep server state in TanStack Query and derive display state during render.
- Avoid request waterfalls, broad barrel imports, inline component declarations, unnecessary effects, and duplicated global listeners.
- Keep project detail sections scannable; use routes or drawers only for deeper investigation.

## Dependencies and boundaries

The current API supports authentication, project registration/listing, ingestion-key rotation, request ingestion, request metrics, availability incident history, and grouped exception reads. Exception-detail navigation, health URL updates, and archive behavior require confirmed API contracts before their frontend slices can be completed.

The refactor does not add notifications, non-production monitoring, public registration, teams, billing, AI/MCP, or browser analytics.
