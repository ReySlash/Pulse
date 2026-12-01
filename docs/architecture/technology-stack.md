# Technology stack

## Selected

| Area | Choice | State / purpose |
| --- | --- | --- |
| Backend | .NET 10, C# 14, ASP.NET Core | Selected preference and backend target; package compatibility/support must be verified at implementation start. |
| Persistence | PostgreSQL, Entity Framework Core | Selected for configuration, telemetry, aggregates, and analytical queries at expected initial scale. |
| Frontend | React, TypeScript, Vite | Selected dashboard stack. |
| Frontend hosting | Vercel free tier | Selected MVP hosting target; applicable plan limits require verification. |
| Integration client | Small TypeScript package with NestJS middleware/interceptors | Selected first integration form. |
| Deployment | Docker Compose on existing VPS | Selected cost-conscious MVP deployment. |
| TLS | Reverse proxy with automatic TLS renewal | Selected deployment behavior; specific proxy is open. |
| Background work | .NET hosted services in backend | Selected for health probes and retention cleanup. |
| Testing | Unit/integration tests and one end-to-end dashboard flow | Minimum verification selected; specific libraries and coverage open. |
| Authentication | ASP.NET Core Identity password hasher | Selected for the MVP; Argon2id is a later learning/migration candidate. |

## Candidate preferences, not approved selections

Tailwind CSS, shadcn/ui, TanStack Query, TanStack Router, Recharts, Npgsql, OpenAPI, OpenTelemetry, xUnit, Testcontainers, Vitest, Playwright, and k6 were named as preferences. Their inclusion and versions are not yet decided. AI libraries and vector storage are deferred with AI/MCP.
