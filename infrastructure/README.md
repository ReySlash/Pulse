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

Production uses [`docker-compose.production.yaml`](../docker-compose.production.yaml) on the new VPS. Copy [`pulse-production.env.example`](pulse-production.env.example) to a protected environment file, replace the database password, add only approved Vercel preview origins, and run:

```sh
docker compose --env-file /etc/pulse/pulse.env -f docker-compose.production.yaml up -d --build
```

On the first startup, set `PULSE_OWNER_EMAIL` and `PULSE_OWNER_PASSWORD` in the protected environment file to provision the single owner account. Provisioning is idempotent: when an owner already exists, the supplied password is not applied or changed. The password is screened against the Have I Been Pwned password corpus using a k-anonymous hash-prefix request; the plaintext password and full hash are never sent. Remove or unset both provisioning variables after the first successful startup. Apply the Identity migration before enabling provisioning.

The production Compose file does not publish PostgreSQL and stores it in the Docker-managed `pulse-postgres-data` volume mounted at `/var/lib/postgresql`, matching the PostgreSQL 18 image layout. The API binds to the new VPS private address (`10.0.0.216:8080`), and the old VPS Nginx reverse proxy forwards `pulse-api.reyslash.com` to that address using [`nginx/pulse-api.conf`](nginx/pulse-api.conf). Because TLS terminates at Nginx, the production API disables its own HTTPS redirect; Nginx remains responsible for enforcing HTTPS and forwarding the request scheme. TLS certificates remain managed by the existing Nginx/Certbot setup on the old VPS.

Credentialed browser requests are allowed only for the production dashboard origin and the explicitly configured `PULSE_PREVIEW_ORIGIN_0` through `PULSE_PREVIEW_ORIGIN_2` values. Do not use a wildcard origin. Preview deployments use production data and remain subject to CSRF, authentication, and authorization checks.

## Owner password recovery

Use the one-shot recovery command from an authorized shell on the API VPS. It runs inside the API container, uses ASP.NET Core Identity’s password policy and validator, rotates the security stamp, clears lockout state, and never writes the password or hash to logs.

1. Confirm the deployment image and database migration status. Do not print the environment file or inspect the full container environment.
2. Run `docker compose --env-file /etc/pulse/pulse.env -f docker-compose.production.yaml exec api dotnet api.dll recover-owner --email owner@example.com`.
3. Enter the replacement password and confirmation at the hidden prompts. Do not put the password in the command, an environment variable, a file, or shell history.
4. Confirm the command reports only `Owner password recovery completed.` and remove any temporary operator notes containing sensitive input.
5. From the dashboard origin, bootstrap CSRF, sign in with the replacement password, and sign out. Confirm any pre-existing session is rejected after security-stamp rotation.
6. Record only the timestamp, image/migration identifiers, redacted owner identifier, status codes, and non-secret response headers. Never record passwords, hashes, session cookies, database credentials, or environment dumps.

If recovery fails, do not retry with a different mechanism or edit the Identity tables directly. Preserve the redacted error code, check the API and database health endpoints, and investigate through the same authorized server path.

Production deployment rules are branch-specific: only `main` deploys this API/database stack. The `preview` branch deploys the frontend only to Vercel preview and does not change either VPS.
