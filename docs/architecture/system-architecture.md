# System architecture

## Approved direction

Pulse is one independently deployable product composed of a React/TypeScript/Vite dashboard and an ASP.NET Core modular monolith. The backend uses PostgreSQL for configuration, telemetry, and derived data. Background probes and raw-event retention cleanup run as hosted services in the backend.

The Kinetiq NestJS package sends versioned JSON telemetry asynchronously. Pulse separately probes the configured public HTTPS health endpoint. The dashboard queries Pulse and refreshes every 60 seconds.

```mermaid
flowchart LR
  K[Kinetiq NestJS backend] -->|Versioned JSON; bounded async batches| API[Pulse ASP.NET Core API]
  API --> DB[(PostgreSQL)]
  Worker[Hosted services: probes and retention] -->|HTTPS health checks| K
  Worker --> DB
  UI[React dashboard] -->|Authenticated queries| API
  Owner[Owner] --> UI
```

## Deployment shape

The MVP runs Pulse and PostgreSQL on the owner’s existing VPS through Docker Compose, behind a reverse proxy with automatic TLS. Pulse has a staging deployment for testing Pulse releases; monitored projects contribute production data only. Pulse self-telemetry is excluded.

## Not approved or not yet designed

Internal module dependency enforcement, API style, transaction boundaries, queueing, scheduling implementation, hosting topology details, backup/recovery, and scaling strategy remain open. Microservices and additional infrastructure have no current requirement.
