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
  UI[React dashboard on Vercel] -->|Authenticated cross-origin queries| API
  Owner[Owner] --> UI
```

## Deployment shape

The MVP uses two small Oracle Cloud VPS instances. The old VPS hosts the public Nginx reverse proxy and TLS termination. The new VPS hosts the Pulse API and PostgreSQL alongside the existing Kinetiq API. Nginx routes `pulse-api.reyslash.com` from the old VPS to the Pulse API over the private network. PostgreSQL is private to the new VPS and is not publicly exposed.

The React/Vite dashboard is deployed separately on Vercel. `main` publishes the production frontend at `pulse.reyslash.com`; `preview` publishes frontend-only preview deployments that call the production API. There is no preview API or preview database deployment. Monitored projects contribute production data only. Pulse self-telemetry is excluded.

## Not approved or not yet designed

Internal module dependency enforcement, API style, transaction boundaries, queueing, scheduling implementation, hosting topology details, backup/recovery, and scaling strategy remain open. Microservices and additional infrastructure have no current requirement.
