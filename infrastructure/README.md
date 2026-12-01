# Infrastructure

This directory contains deployment and operational configuration shared by the applications, including Docker Compose, reverse proxy, and deployment scripts.

Keep application source under `apps/` and environment-specific secrets outside the repository.

## Local foundation

Copy `.env.example` to `.env`, replace the local database password, and start the API and PostgreSQL services:

```sh
docker compose up --build
```

The API is available at `http://localhost:8080`. Use `/health/live` for process liveness and `/health/ready` for database readiness. The liveness check does not contact dependencies; the readiness check uses the registered PostgreSQL health check and returns HTTP 503 when PostgreSQL is unavailable. The frontend remains a Vercel-hosted application and can be run separately with `pnpm --dir apps/web dev`.

Compose injects the PostgreSQL connection string through `ConnectionStrings__DefaultConnection`, using the service name `postgres` inside the Compose network. Keep deployment credentials in environment configuration rather than committing them to the repository.
