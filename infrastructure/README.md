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

## Production topology

Production uses [`docker-compose.production.yaml`](../docker-compose.production.yaml) on the new VPS. Copy [`pulse-production.env.example`](pulse-production.env.example) to a protected environment file, replace the database password, and run:

```sh
docker compose --env-file /etc/pulse/pulse.env -f docker-compose.production.yaml up -d --build
```

The production Compose file does not publish PostgreSQL and stores it in the Docker-managed `pulse-postgres-data` volume mounted at `/var/lib/postgresql`, matching the PostgreSQL 18 image layout. The API binds to the new VPS private address (`10.0.0.216:8080`), and the old VPS Nginx reverse proxy forwards `pulse-api.reyslash.com` to that address using [`nginx/pulse-api.conf`](nginx/pulse-api.conf). Because TLS terminates at Nginx, the production API disables its own HTTPS redirect; Nginx remains responsible for enforcing HTTPS and forwarding the request scheme. TLS certificates remain managed by the existing Nginx/Certbot setup on the old VPS.

Production deployment rules are branch-specific: only `main` deploys this API/database stack. The `preview` branch deploys the frontend only to Vercel preview and does not change either VPS.
