# Monorepo structure

Pulse uses one repository with independently built and deployed application areas. Each application owns the files and dependency manager for its own ecosystem.

```text
apps/
  web/          React, TypeScript, Vite, Tailwind, and shadcn/ui
  api/          ASP.NET Core modular monolith
infrastructure/ Deployment and operational configuration
docs/           Product, architecture, quality, and planning documentation
```

## Change ownership

- Web-only changes run web validation and can trigger only the frontend deployment.
- API-only changes run API validation and can trigger only the API deployment.
- Infrastructure changes can require both application validations and deployments.
- Documentation-only changes run repository and documentation validation.

The web application owns its `package.json`, `pnpm-lock.yaml`, and Node.js dependencies under `apps/web`. The API will own its `.sln`, `.csproj`, and NuGet dependencies under `apps/api`.

## API module layout

```text
apps/api/src/
  Auth/
  Identity/
  Modules/
    Projects/
      Domain/
      Application/
      Infrastructure/
      Presentation/
    Ingestion/
    Availability/
    Analytics/
    Retention/
  Infrastructure/
    Persistence/
      PulseDbContext.cs
      PulseDbContextFactory.cs
```

Product modules own their domain entities and persistence models. Shared infrastructure owns only cross-module composition and technical concerns. The API must not use a global `Models` folder for domain entities or database models; each module places those types in its own layer.

The CI workflow must keep an always-running aggregate check for branch protection. Component-specific jobs may be conditional, but the required aggregate check must report a result for every pull request so a skipped path-specific job does not leave a required check pending.

Identity and authentication are currently shared API areas at `apps/api/src/Auth` and `apps/api/src/Identity`. Projects is the first product module under `Modules`; Ingestion, Availability, Analytics, and Retention remain planned modules.
