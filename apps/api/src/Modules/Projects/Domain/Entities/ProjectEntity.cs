using api.src.Modules.Projects.Domain.ValueObjects;

namespace api.src.Modules.Projects.Domain.Entities;

public sealed class ProjectEntity
{
    private ProjectEntity(ProjectDisplayName displayName, ProjectSlug slug, ProductionHealthUrl productionHealthUrl, DateTimeOffset now)
    {
        Id = Guid.NewGuid();
        DisplayName = displayName;
        Slug = slug;
        ProductionHealthUrl = productionHealthUrl;
        Status = ProjectStatus.Active;
        CreatedAt = now.ToUniversalTime();
        UpdatedAt = CreatedAt;
    }

    public Guid Id { get; private set; }
    public ProjectDisplayName DisplayName { get; private set; } = null!;
    public ProjectSlug Slug { get; private set; } = null!;
    public ProductionHealthUrl ProductionHealthUrl { get; private set; } = null!;
    public ProjectStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public static ProjectEntity Create(string displayName, string? slug, string productionHealthUrl, DateTimeOffset now)
    {
        var normalizedDisplayName = ProjectDisplayName.Create(displayName);
        var normalizedSlug = string.IsNullOrWhiteSpace(slug)
            ? ProjectSlug.CreateFromDisplayName(normalizedDisplayName.Value)
            : ProjectSlug.Create(slug);

        return new(
            normalizedDisplayName,
            normalizedSlug,
            ProductionHealthUrl.Create(productionHealthUrl),
            now
        );
    }

    internal static ProjectEntity Rehydrate(Guid id, string displayName, string slug, string productionHealthUrl, ProjectStatus status, DateTimeOffset createdAt, DateTimeOffset updatedAt)
    {
        var project = new ProjectEntity(
            ProjectDisplayName.Create(displayName),
            ProjectSlug.Create(slug),
            ProductionHealthUrl.Create(productionHealthUrl),
            createdAt)
        {
            Id = id,
            Status = status,
            UpdatedAt = updatedAt.ToUniversalTime()
        };
        return project;
    }

    public void Rename(string displayName, DateTimeOffset now)
    {
        DisplayName = ProjectDisplayName.Create(displayName);
        Touch(now);
    }

    public void ChangeSlug(string slug, DateTimeOffset now)
    {
        Slug = ProjectSlug.Create(slug);
        Touch(now);
    }

    public void ChangeHealthUrl(string productionHealthUrl, DateTimeOffset now)
    {
        ProductionHealthUrl = ProductionHealthUrl.Create(productionHealthUrl);
        Touch(now);
    }

    public void Archive(DateTimeOffset now)
    {
        if (Status == ProjectStatus.Archived) return;
        Status = ProjectStatus.Archived;
        Touch(now);
    }

    public void Restore(DateTimeOffset now)
    {
        if (Status == ProjectStatus.Active) return;
        Status = ProjectStatus.Active;
        Touch(now);
    }

    private void Touch(DateTimeOffset now) => UpdatedAt = now.ToUniversalTime();
}

public enum ProjectStatus
{
    Active = 1,
    Archived = 2
}
