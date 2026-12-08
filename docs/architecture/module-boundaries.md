# Module boundaries

The backend is an ASP.NET Core modular monolith organized around product responsibilities. Each product module owns its domain behavior, application use cases, persistence mapping, and presentation boundary inside `apps/api/src/Modules`.

Candidate responsibilities derived from approved behavior:

- **Identity and access:** owner authentication and session handling; ingestion key lifecycle.
- **Projects:** monitored application registration, health URL editing, and archival.
- **Ingestion:** request/exception validation, deduplication, and accepted/duplicate results.
- **Availability:** probe scheduling/results and incident state transitions.
- **Analytics:** dashboard time ranges and request, exception, and availability summaries.
- **Retention:** deletion of raw events after seven days and long-term aggregate preservation.

## Module structure

Each module follows the same vertical structure:

```text
Modules/{ModuleName}/
  Domain/
    Entities/
    ValueObjects/
    Enums/
    Services/
  Application/
    Commands/
    Queries/
    Services/
    DTOs/
  Infrastructure/
    Persistence/
      Models/
      Configurations/
    {ModuleName}ModuleServiceCollectionExtensions.cs
  Presentation/
    {ModuleName}Controller.cs
```

Modules may depend inward on their own Domain and Application layers. Domain code must not depend on EF Core, ASP.NET Core, HTTP contracts, or database models. The shared `PulseDbContext` is a composition boundary in `Infrastructure/Persistence`; each module contributes its own EF configurations through module registration.

Keep boundaries proportionate to a single deployable backend and do not add generic abstractions without a demonstrated need.

## Domain and persistence naming

- Domain entities use the `{Name}Entity` suffix, such as `ProjectEntity` and `IngestionCredentialEntity`.
- Database row models use the `{Name}Model` suffix, such as `ProjectModel` and `IngestionCredentialModel`.
- EF mappings use `{Name}ModelConfiguration` and implement `IEntityTypeConfiguration<{Name}Model>`.
- Domain value objects use their business name without `Model` or `Entity`, such as `ProjectSlug` and `HealthUrl`.
- Application commands, queries, handlers, and API contracts use explicit suffixes such as `CreateProjectCommand`, `GetProjectQuery`, `CreateProjectCommandHandler`, and `CreateProjectRequest`.
- Domain entities own business behavior. Persistence models contain database shape and navigation properties. Mapping between them is explicit and module-owned.
- Projects currently uses `ProjectsModuleServiceCollectionExtensions.cs` and places `ProjectsController.cs` directly under its `Presentation` layer. Future modules should follow the same module-owned registration and presentation boundary unless a later decision establishes a different convention.
