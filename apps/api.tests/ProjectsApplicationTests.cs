using api.src.Modules.Projects.Application.Commands;
using api.src.Modules.Projects.Application.Exceptions;
using api.src.Modules.Projects.Application.Handlers;
using api.src.Modules.Projects.Application.Ports;
using api.src.Modules.Projects.Application.Queries;
using api.src.Modules.Projects.Domain.Entities;
using Xunit;

namespace api.tests;

public sealed class ProjectsApplicationTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 3, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Create_project_normalizes_slug_and_persists_through_ports()
    {
        var projects = new InMemoryProjectRepository();
        var unitOfWork = new InMemoryUnitOfWork();
        var handler = new CreateProjectCommandHandler(projects, unitOfWork, new FixedTimeProvider(Now));

        var result = await handler.HandleAsync(new CreateProjectCommand("Kinetiq", " KINETIQ-API ", "https://kinetiq.example/health"));

        Assert.Equal("kinetiq-api", result.Slug);
        Assert.Single(projects.Items);
        Assert.Equal(1, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Create_project_rejects_duplicate_slug()
    {
        var projects = new InMemoryProjectRepository();
        projects.Items.Add(ProjectEntity.Create("Existing", "kinetiq", "https://kinetiq.example/health", Now));
        var handler = new CreateProjectCommandHandler(projects, new InMemoryUnitOfWork(), new FixedTimeProvider(Now));

        await Assert.ThrowsAsync<DuplicateProjectSlugException>(() => handler.HandleAsync(
            new CreateProjectCommand("New", "KINETIQ", "https://new.example/health")));
    }

    [Fact]
    public async Task List_projects_keeps_archived_projects_when_requested()
    {
        // Failure mode: PRJ-E-004
        // Arrange
        var archived = ProjectEntity.Create("Archived", "archived", "https://archived.example/health", Now);
        archived.Archive(Now.AddMinutes(1));
        var projects = new InMemoryProjectRepository();
        projects.Items.Add(archived);
        var handler = new ListProjectsQueryHandler(projects);

        // Act
        var included = await handler.HandleAsync(new ListProjectsQuery(IncludeArchived: true));
        var activeOnly = await handler.HandleAsync(new ListProjectsQuery(IncludeArchived: false));

        // Assert
        Assert.Single(included);
        Assert.Empty(activeOnly);
    }

    [Fact]
    public async Task Archived_project_cannot_create_a_production_credential()
    {
        var project = ProjectEntity.Create("Kinetiq", "kinetiq", "https://kinetiq.example/health", Now);
        project.Archive(Now.AddMinutes(1));
        var projects = new InMemoryProjectRepository();
        projects.Items.Add(project);
        var handler = new CreateProductionCredentialCommandHandler(
            projects, new InMemoryCredentialRepository(), new InMemoryUnitOfWork(), new FixedTimeProvider(Now), new FixedCredentialMaterialGenerator());

        await Assert.ThrowsAsync<ArchivedProjectException>(() => handler.HandleAsync(
            new CreateProductionCredentialCommand(project.Id)));
    }

    [Fact]
    public async Task Create_production_credential_rejects_an_existing_active_credential()
    {
        // Failure mode: PRJ-C-008
        // Arrange
        var project = ProjectEntity.Create("Kinetiq", "kinetiq", "https://kinetiq.example/health", Now);
        var credentials = new InMemoryCredentialRepository();
        credentials.Items.Add(IngestionCredentialEntity.Create(project.Id, IngestionEnvironment.Production, "pulse_old", new byte[32], Now));
        var projects = new InMemoryProjectRepository();
        projects.Items.Add(project);
        var handler = new CreateProductionCredentialCommandHandler(
            projects, credentials, new InMemoryUnitOfWork(), new FixedTimeProvider(Now), new FixedCredentialMaterialGenerator());

        // Act
        var action = () => handler.HandleAsync(new CreateProductionCredentialCommand(project.Id));

        // Assert
        await Assert.ThrowsAsync<ActiveProductionCredentialExistsException>(action);
    }

    [Fact]
    public async Task Replace_credential_revokes_current_and_adds_replacement()
    {
        var project = ProjectEntity.Create("Kinetiq", "kinetiq", "https://kinetiq.example/health", Now);
        var current = IngestionCredentialEntity.Create(project.Id, IngestionEnvironment.Production, "pulse_old", new byte[32], Now);
        var projects = new InMemoryProjectRepository();
        var credentials = new InMemoryCredentialRepository();
        projects.Items.Add(project);
        credentials.Items.Add(current);
        var handler = new ReplaceProductionCredentialCommandHandler(
            projects, credentials, new FixedTimeProvider(Now.AddMinutes(1)), new FixedCredentialMaterialGenerator());

        var replacement = await handler.HandleAsync(new ReplaceProductionCredentialCommand(project.Id, current.Id));

        Assert.Equal("pulse_test", replacement.Credential.KeyPrefix);
        Assert.NotNull(current.RevokedAt);
        Assert.Equal(replacement.Credential.Id, current.ReplacedByCredentialId);
        Assert.Equal(2, credentials.Items.Count);
    }

    [Fact]
    public async Task Revocation_remains_allowed_after_project_archival()
    {
        // Failure mode: PRJ-C-010
        // Arrange
        var project = ProjectEntity.Create("Kinetiq", "kinetiq", "https://kinetiq.example/health", Now);
        project.Archive(Now.AddMinutes(1));
        var credential = IngestionCredentialEntity.Create(project.Id, IngestionEnvironment.Production, "pulse_old", new byte[32], Now);
        var projects = new InMemoryProjectRepository();
        projects.Items.Add(project);
        var credentials = new InMemoryCredentialRepository();
        credentials.Items.Add(credential);
        var unitOfWork = new InMemoryUnitOfWork();
        var handler = new RevokeCredentialCommandHandler(
            projects, credentials, unitOfWork, new FixedTimeProvider(Now.AddMinutes(2)));

        // Act
        var result = await handler.HandleAsync(new RevokeCredentialCommand(project.Id, credential.Id));

        // Assert
        Assert.NotNull(result.RevokedAt);
        Assert.Equal(1, credentials.UpdateCount);
        Assert.Equal(1, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Credential_operation_hides_credentials_from_another_project()
    {
        // Failure mode: PRJ-C-007
        // Arrange
        var requestedProject = ProjectEntity.Create("Requested", "requested", "https://requested.example/health", Now);
        var credentialProject = ProjectEntity.Create("Credential", "credential", "https://credential.example/health", Now);
        var credential = IngestionCredentialEntity.Create(credentialProject.Id, IngestionEnvironment.Production, "pulse_old", new byte[32], Now);
        var projects = new InMemoryProjectRepository();
        projects.Items.Add(requestedProject);
        var credentials = new InMemoryCredentialRepository();
        credentials.Items.Add(credential);
        var handler = new RevokeCredentialCommandHandler(
            projects, credentials, new InMemoryUnitOfWork(), new FixedTimeProvider(Now));

        // Act
        var action = () => handler.HandleAsync(new RevokeCredentialCommand(requestedProject.Id, credential.Id));

        // Assert
        await Assert.ThrowsAsync<CredentialNotFoundException>(action);
    }

    [Fact]
    public async Task Update_project_rejects_an_empty_patch()
    {
        // Failure mode: PRJ-N-003
        // Arrange
        var projects = new InMemoryProjectRepository();
        var project = ProjectEntity.Create("Kinetiq", "kinetiq", "https://kinetiq.example/health", Now);
        projects.Items.Add(project);
        var handler = new UpdateProjectCommandHandler(projects, new InMemoryUnitOfWork(), new FixedTimeProvider(Now));

        // Act
        var action = () => handler.HandleAsync(new UpdateProjectCommand(project.Id));

        // Assert
        await Assert.ThrowsAsync<ArgumentException>(action);
    }

    [Fact]
    public async Task Update_project_accepts_each_individual_mutable_field()
    {
        // Failure mode: PRJ-C-002
        // Arrange
        var projects = new InMemoryProjectRepository();
        var unitOfWork = new InMemoryUnitOfWork();
        var project = ProjectEntity.Create("Kinetiq", "kinetiq", "https://kinetiq.example/health", Now);
        projects.Items.Add(project);
        var handler = new UpdateProjectCommandHandler(projects, unitOfWork, new FixedTimeProvider(Now.AddMinutes(1)));

        // Act
        await handler.HandleAsync(new UpdateProjectCommand(project.Id, DisplayName: "Updated"));
        await handler.HandleAsync(new UpdateProjectCommand(project.Id, Slug: "updated"));
        await handler.HandleAsync(new UpdateProjectCommand(project.Id, ProductionHealthUrl: "https://updated.example/health"));

        // Assert
        Assert.Equal("Updated", project.DisplayName.Value);
        Assert.Equal("updated", project.Slug.Value);
        Assert.Equal("https://updated.example/health", project.ProductionHealthUrl.Value);
        Assert.Equal(3, projects.UpdateCount);
        Assert.Equal(3, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Update_project_rejects_a_duplicate_slug()
    {
        // Failure mode: PRJ-C-001
        // Arrange
        var projects = new InMemoryProjectRepository();
        var project = ProjectEntity.Create("Kinetiq", "kinetiq", "https://kinetiq.example/health", Now);
        projects.Items.Add(project);
        projects.Items.Add(ProjectEntity.Create("Other", "other", "https://other.example/health", Now));
        var handler = new UpdateProjectCommandHandler(projects, new InMemoryUnitOfWork(), new FixedTimeProvider(Now));

        // Act
        var action = () => handler.HandleAsync(new UpdateProjectCommand(project.Id, Slug: "other"));

        // Assert
        await Assert.ThrowsAsync<DuplicateProjectSlugException>(action);
    }

    [Fact]
    public async Task Archive_project_changes_state_and_persists_the_update()
    {
        // Failure modes: PRJ-E-002 and project lifecycle persistence
        // Arrange
        var projects = new InMemoryProjectRepository();
        var unitOfWork = new InMemoryUnitOfWork();
        var project = ProjectEntity.Create("Kinetiq", "kinetiq", "https://kinetiq.example/health", Now);
        projects.Items.Add(project);
        var handler = new ArchiveProjectCommandHandler(projects, unitOfWork, new FixedTimeProvider(Now.AddMinutes(1)));

        // Act
        await handler.HandleAsync(new ArchiveProjectCommand(project.Id));

        // Assert
        Assert.Equal(ProjectStatus.Archived, project.Status);
        Assert.Equal(1, projects.UpdateCount);
        Assert.Equal(1, unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Replace_production_credential_hides_staging_credentials()
    {
        // Failure mode: PRJ-E-003
        // Arrange
        var project = ProjectEntity.Create("Kinetiq", "kinetiq", "https://kinetiq.example/health", Now);
        var current = IngestionCredentialEntity.Create(project.Id, IngestionEnvironment.Staging, "pulse_stage", new byte[32], Now);
        var projects = new InMemoryProjectRepository();
        projects.Items.Add(project);
        var credentials = new InMemoryCredentialRepository();
        credentials.Items.Add(current);
        var handler = new ReplaceProductionCredentialCommandHandler(
            projects, credentials, new FixedTimeProvider(Now.AddMinutes(1)), new FixedCredentialMaterialGenerator());

        // Act
        var action = () => handler.HandleAsync(new ReplaceProductionCredentialCommand(project.Id, current.Id));

        // Assert
        await Assert.ThrowsAsync<CredentialNotFoundException>(action);
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    private sealed class InMemoryUnitOfWork : IProjectsUnitOfWork
    {
        public int SaveCount { get; private set; }
        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SaveCount++;
            return Task.CompletedTask;
        }
    }

    private sealed class InMemoryProjectRepository : IProjectRepository
    {
        public List<ProjectEntity> Items { get; } = [];
        public int UpdateCount { get; private set; }

        public Task<ProjectEntity?> GetByIdAsync(Guid projectId, CancellationToken cancellationToken = default) =>
            Task.FromResult(Items.SingleOrDefault(item => item.Id == projectId));

        public Task<IReadOnlyList<ProjectEntity>> ListAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<ProjectEntity>>(Items);

        public Task<bool> SlugExistsAsync(string slug, Guid? excludedProjectId = null, CancellationToken cancellationToken = default) =>
            Task.FromResult(Items.Any(item => item.Slug.Value == slug && item.Id != excludedProjectId));

        public void Update(ProjectEntity project) => UpdateCount++;

        public Task AddAsync(ProjectEntity project, CancellationToken cancellationToken = default)
        {
            Items.Add(project);
            return Task.CompletedTask;
        }
    }

    private sealed class InMemoryCredentialRepository : IIngestionCredentialRepository
    {
        public List<IngestionCredentialEntity> Items { get; } = [];
        public int UpdateCount { get; private set; }

        public Task<IngestionCredentialEntity?> GetByIdAsync(Guid credentialId, CancellationToken cancellationToken = default) =>
            Task.FromResult(Items.SingleOrDefault(item => item.Id == credentialId));

        public Task<bool> HasActiveProductionCredentialAsync(Guid projectId, CancellationToken cancellationToken = default) =>
            Task.FromResult(Items.Any(item => item.ProjectId == projectId && item.Environment == IngestionEnvironment.Production && item.RevokedAt is null));

        public Task AddAsync(IngestionCredentialEntity credential, CancellationToken cancellationToken = default)
        {
            Items.Add(credential);
            return Task.CompletedTask;
        }

        public void Update(IngestionCredentialEntity credential) => UpdateCount++;

        public Task ReplaceAsync(IngestionCredentialEntity current, IngestionCredentialEntity replacement, CancellationToken cancellationToken = default)
        {
            Items.Remove(current);
            Items.Add(current);
            Items.Add(replacement);
            return Task.CompletedTask;
        }
    }

    private sealed class FixedCredentialMaterialGenerator : ICredentialMaterialGenerator
    {
        public GeneratedCredentialMaterial Generate() => new("pulse_test_secret", "pulse_test", new byte[32]);
    }
}
