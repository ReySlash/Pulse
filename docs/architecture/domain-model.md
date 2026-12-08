# Domain model

## Established concepts

- **Owner account:** one provisioned account with email/password authentication; public registration is disabled.
- **Project:** a monitored application such as Kinetiq, with a display name, unique lowercase slug using letters, numbers, and hyphens, configurable production health URL, and lifecycle state (active or archived).
- **Environment credential:** a revocable ingestion key. Production and staging keys are separate when used; external application staging telemetry is outside MVP scope.
- **Request event:** detailed per-request operational telemetry.
- **Exception event:** detailed exception telemetry, summarized by fingerprint.
- **Probe result:** an outcome for a scheduled health check.
- **Availability incident:** a time interval opened after three consecutive failures and resolved by one successful probe.
- **Metric aggregate:** retained summary data for dashboard buckets, including duration distribution data for p95.

## Project and credential persistence

Events, credentials, probe results, incidents, and aggregates are associated with a project and the production environment. Generic project registration is in the MVP so additional applications can be added without a schema change. A slug is a changeable presentation identifier; the project’s internal identity remains stable.

- `Project` and `IngestionCredential` use PostgreSQL UUID primary keys.
- Project slugs are normalized to lowercase, validated as hyphenated identifiers, and uniquely indexed.
- Project health URLs are mutable public HTTPS configuration values. Changing a slug or health URL preserves the project UUID and all future history references.
- Projects use active and archived states. Archived projects remain queryable; ingestion and probe application paths must reject new work for them.
- Credential rows are immutable history. Replacement inserts a new row and revokes the previous row with a one-way `RevokedAt` timestamp and optional `ReplacedByCredentialId`.
- Credentials store an indexed non-secret key prefix and a 32-byte keyed hash. Raw secrets are generated and shown once; no raw secret column exists.
- The MVP creates production credentials. The environment field remains explicit for future staging support, and only one active production credential is allowed per project.

Aggregate schema, event storage, probe results, incident history, retention, and analytics remain future data-model work. See [data architecture](data-architecture.md).

## Code representation

The codebase separates business entities, domain value objects, and database row models. Project behavior belongs to `Modules/Projects/Domain/Entities/ProjectEntity.cs`, credential behavior belongs to `Modules/Projects/Domain/Entities/IngestionCredentialEntity.cs`, and project and credential invariants are represented by `ProjectDisplayName`, `ProjectSlug`, `ProductionHealthUrl`, `CredentialKeyPrefix`, and `CredentialKeyHash` in `Modules/Projects/Domain/ValueObjects`. EF Core persistence types remain primitive row shapes in `Modules/Projects/Infrastructure/Persistence/Models/ProjectModel.cs` and `IngestionCredentialModel.cs`, with explicit mapping in the module-owned repositories and `*ModelConfiguration` classes.

Domain entities do not reference EF Core, ASP.NET Core, database models, or HTTP contracts. Persistence models do not become the public API contract. Application handlers map between the domain and persistence representations at the module boundary.

Project and credential value objects normalize and validate their own values at construction. `CredentialKeyHash` also owns a defensive copy of the 32-byte hash and exposes read-only memory. Entities coordinate lifecycle behavior and timestamp changes, while application handlers convert string command values into normalized lookup values. Runtime probe concerns such as DNS resolution, redirects, and response validation remain outside the `ProductionHealthUrl` value object.
