using api.src.Modules.Projects.Domain.Entities;
using api.src.Modules.Projects.Infrastructure;
using Xunit;

namespace api.tests;

public sealed class ProjectDomainTests
{
    [Fact]
    public void Create_normalizes_slug_and_preserves_identity_when_mutated()
    {
        var createdAt = new DateTimeOffset(2026, 12, 3, 12, 0, 0, TimeSpan.Zero);
        var project = ProjectEntity.Create(" Kinetiq ", " KINETIQ-API ", "https://kinetiq.example/health", createdAt);
        var id = project.Id;

        project.ChangeSlug("kinetiq-production", createdAt.AddMinutes(1));
        project.ChangeHealthUrl("https://api.example/health", createdAt.AddMinutes(2));

        Assert.Equal(id, project.Id);
        Assert.Equal("Kinetiq", project.DisplayName.Value);
        Assert.Equal("kinetiq-production", project.Slug.Value);
        Assert.Equal("https://api.example/health", project.ProductionHealthUrl.Value);
        Assert.Equal(createdAt, project.CreatedAt);
        Assert.Equal(createdAt.AddMinutes(2), project.UpdatedAt);
    }

    [Fact]
    public void Change_slug_updates_the_audit_timestamp()
    {
        // Failure modes: PRJ-C-002
        // Arrange
        var createdAt = new DateTimeOffset(2026, 12, 3, 12, 0, 0, TimeSpan.Zero);
        var project = ProjectEntity.Create("Kinetiq", "kinetiq", "https://kinetiq.example/health", createdAt);

        // Act
        project.ChangeSlug("kinetiq-production", createdAt.AddMinutes(1));

        // Assert
        Assert.Equal(createdAt.AddMinutes(1), project.UpdatedAt);
    }

    [Fact]
    public void Rename_updates_the_audit_timestamp()
    {
        // Failure mode: PRJ-C-002
        // Arrange
        var createdAt = new DateTimeOffset(2026, 12, 3, 12, 0, 0, TimeSpan.Zero);
        var project = ProjectEntity.Create("Kinetiq", "kinetiq", "https://kinetiq.example/health", createdAt);

        // Act
        project.Rename("Updated", createdAt.AddMinutes(1));

        // Assert
        Assert.Equal("Updated", project.DisplayName.Value);
        Assert.Equal(createdAt.AddMinutes(1), project.UpdatedAt);
    }

    [Fact]
    public void Archive_preserves_queryable_identity_and_changes_state()
    {
        var project = ProjectEntity.Create("Kinetiq", "kinetiq", "https://kinetiq.example/health", DateTimeOffset.UtcNow);

        project.Archive(DateTimeOffset.UtcNow.AddMinutes(1));

        Assert.Equal(ProjectStatus.Archived, project.Status);
    }

    [Fact]
    public void First_archive_updates_the_audit_timestamp()
    {
        // Failure mode: PRJ-E-002
        // Arrange
        var createdAt = new DateTimeOffset(2026, 12, 3, 12, 0, 0, TimeSpan.Zero);
        var project = ProjectEntity.Create("Kinetiq", "kinetiq", "https://kinetiq.example/health", createdAt);

        // Act
        project.Archive(createdAt.AddMinutes(1));

        // Assert
        Assert.Equal(createdAt.AddMinutes(1), project.UpdatedAt);
    }

    [Fact]
    public void Repeated_lifecycle_changes_are_idempotent_without_touching_audit_timestamp()
    {
        // Failure mode: PRJ-E-002
        // Arrange
        var createdAt = new DateTimeOffset(2026, 12, 3, 12, 0, 0, TimeSpan.Zero);
        var project = ProjectEntity.Create("Kinetiq", "kinetiq", "https://kinetiq.example/health", createdAt);

        // Act
        project.Archive(createdAt.AddMinutes(1));
        project.Archive(createdAt.AddMinutes(2));
        project.Restore(createdAt.AddMinutes(3));
        project.Restore(createdAt.AddMinutes(4));

        // Assert
        Assert.Equal(ProjectStatus.Active, project.Status);
        Assert.Equal(createdAt.AddMinutes(3), project.UpdatedAt);
    }

    [Fact]
    public void Repeated_archive_does_not_change_the_first_archive_timestamp()
    {
        // Failure mode: PRJ-E-002
        // Arrange
        var createdAt = new DateTimeOffset(2026, 12, 3, 12, 0, 0, TimeSpan.Zero);
        var project = ProjectEntity.Create("Kinetiq", "kinetiq", "https://kinetiq.example/health", createdAt);

        // Act
        project.Archive(createdAt.AddMinutes(1));
        project.Archive(createdAt.AddMinutes(2));

        // Assert
        Assert.Equal(ProjectStatus.Archived, project.Status);
        Assert.Equal(createdAt.AddMinutes(1), project.UpdatedAt);
    }

    [Theory]
    [InlineData("-bad")]
    [InlineData("bad-")]
    [InlineData("bad slug")]
    [InlineData("UPPER_CASE")]
    public void Create_rejects_invalid_slug(string slug)
    {
        Assert.Throws<ArgumentException>(() => ProjectEntity.Create("Kinetiq", slug, "https://kinetiq.example/health", DateTimeOffset.UtcNow));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_rejects_empty_or_whitespace_slug(string slug)
    {
        // Failure mode: PRJ-B-001
        // Arrange
        var action = () => ProjectEntity.Create("Kinetiq", slug, "https://kinetiq.example/health", DateTimeOffset.UtcNow);

        // Act and Assert
        Assert.Throws<ArgumentException>(action);
    }

    [Fact]
    public void Create_accepts_slug_length_boundaries()
    {
        // Failure mode: PRJ-B-001
        // Arrange
        var oneCharacterSlug = "a";
        var oneHundredCharacterSlug = new string('a', 100);

        // Act
        var shortest = ProjectEntity.Create("Kinetiq", oneCharacterSlug, "https://kinetiq.example/health", DateTimeOffset.UtcNow);
        var longest = ProjectEntity.Create("Kinetiq", oneHundredCharacterSlug, "https://kinetiq.example/health", DateTimeOffset.UtcNow);

        // Assert
        Assert.Equal(oneCharacterSlug, shortest.Slug.Value);
        Assert.Equal(oneHundredCharacterSlug, longest.Slug.Value);
    }

    [Fact]
    public void Create_trims_display_name_and_rejects_values_over_200_characters()
    {
        // Failure mode: PRJ-B-002
        // Arrange
        var valid = ProjectEntity.Create(" Kinetiq ", "kinetiq", "https://kinetiq.example/health", DateTimeOffset.UtcNow);
        var tooLong = new string('x', 201);

        // Act
        var action = () => ProjectEntity.Create(tooLong, "kinetiq-long", "https://kinetiq.example/health", DateTimeOffset.UtcNow);

        // Assert
        Assert.Equal("Kinetiq", valid.DisplayName.Value);
        Assert.Throws<ArgumentException>(action);
    }

    [Fact]
    public void Create_accepts_display_name_length_boundaries()
    {
        // Failure mode: PRJ-B-002
        // Arrange
        var oneCharacterName = "K";
        var twoHundredCharacterName = new string('K', 200);

        // Act
        var shortest = ProjectEntity.Create(oneCharacterName, "kinetiq-short", "https://kinetiq.example/health", DateTimeOffset.UtcNow);
        var longest = ProjectEntity.Create(twoHundredCharacterName, "kinetiq-long", "https://kinetiq.example/health", DateTimeOffset.UtcNow);

        // Assert
        Assert.Equal(oneCharacterName, shortest.DisplayName.Value);
        Assert.Equal(twoHundredCharacterName, longest.DisplayName.Value);
    }

    [Fact]
    public void Credential_rejects_wrong_hash_size_and_revocation_before_creation()
    {
        var createdAt = DateTimeOffset.UtcNow;
        var credential = IngestionCredentialEntity.Create(Guid.NewGuid(), IngestionEnvironment.Production, "pulse_abc", new byte[32], createdAt);

        Assert.Throws<ArgumentException>(() => IngestionCredentialEntity.Create(Guid.NewGuid(), IngestionEnvironment.Production, "pulse_abc", new byte[31], createdAt));
        Assert.Throws<ArgumentException>(() => credential.Revoke(createdAt.AddTicks(-1)));
    }

    [Fact]
    public void Credential_rejects_null_key_material()
    {
        // Failure mode: PRJ-N-002
        // Arrange
        var nullPrefix = () => IngestionCredentialEntity.Create(Guid.NewGuid(), IngestionEnvironment.Production, null!, new byte[32], DateTimeOffset.UtcNow);
        var nullHash = () => IngestionCredentialEntity.Create(Guid.NewGuid(), IngestionEnvironment.Production, "pulse_abc", null!, DateTimeOffset.UtcNow);

        // Act and Assert
        Assert.Throws<ArgumentNullException>(nullPrefix);
        Assert.Throws<ArgumentNullException>(nullHash);
    }

    [Fact]
    public void Credential_accepts_trimmed_key_prefix_length_boundaries()
    {
        // Failure mode: PRJ-B-006
        // Arrange
        var shortestPrefix = "a";
        var longestPrefix = new string('a', 64);

        // Act
        var shortest = IngestionCredentialEntity.Create(Guid.NewGuid(), IngestionEnvironment.Production, $" {shortestPrefix} ", new byte[32], DateTimeOffset.UtcNow);
        var longest = IngestionCredentialEntity.Create(Guid.NewGuid(), IngestionEnvironment.Production, $" {longestPrefix} ", new byte[32], DateTimeOffset.UtcNow);

        // Assert
        Assert.Equal(shortestPrefix, shortest.KeyPrefix.Value);
        Assert.Equal(longestPrefix, longest.KeyPrefix.Value);
    }

    [Fact]
    public void Credential_key_hash_is_defensively_copied()
    {
        // Failure mode: PRJ-C-006
        // Arrange
        var sourceHash = new byte[32];
        sourceHash[0] = 1;
        var credential = IngestionCredentialEntity.Create(Guid.NewGuid(), IngestionEnvironment.Production, "pulse_hash", sourceHash, DateTimeOffset.UtcNow);

        // Act
        sourceHash[0] = 2;
        var persistedView = credential.KeyHash.Bytes.ToArray();
        persistedView[0] = 3;

        // Assert
        Assert.Equal(1, credential.KeyHash.Bytes.Span[0]);
    }

    [Fact]
    public void Credential_rejects_a_null_replacement()
    {
        // Failure mode: PRJ-N-004
        // Arrange
        var credential = IngestionCredentialEntity.Create(Guid.NewGuid(), IngestionEnvironment.Production, "pulse_abc", new byte[32], DateTimeOffset.UtcNow);

        // Act
        var action = () => credential.ReplaceWith(null!, DateTimeOffset.UtcNow.AddMinutes(1));

        // Assert
        Assert.Throws<ArgumentNullException>(action);
    }

    [Fact]
    public void Credential_rejects_replacement_from_another_project_or_environment()
    {
        // Failure mode: PRJ-C-009
        // Arrange
        var projectId = Guid.NewGuid();
        var current = IngestionCredentialEntity.Create(projectId, IngestionEnvironment.Production, "pulse_old", new byte[32], DateTimeOffset.UtcNow);
        var replacement = IngestionCredentialEntity.Create(Guid.NewGuid(), IngestionEnvironment.Production, "pulse_new", new byte[32], DateTimeOffset.UtcNow);

        // Act
        var action = () => current.ReplaceWith(replacement, DateTimeOffset.UtcNow.AddMinutes(1));

        // Assert
        Assert.Throws<InvalidOperationException>(action);
    }

    [Fact]
    public void Credential_rejects_replacement_with_the_same_project_but_different_environment()
    {
        // Failure mode: PRJ-C-009
        // Arrange
        var projectId = Guid.NewGuid();
        var current = IngestionCredentialEntity.Create(projectId, IngestionEnvironment.Production, "pulse_old", new byte[32], DateTimeOffset.UtcNow);
        var replacement = IngestionCredentialEntity.Create(projectId, IngestionEnvironment.Staging, "pulse_new", new byte[32], DateTimeOffset.UtcNow);

        // Act
        var replaceAction = () => current.ReplaceWith(replacement, DateTimeOffset.UtcNow.AddMinutes(1));
        var revokeAction = () => current.Revoke(DateTimeOffset.UtcNow.AddMinutes(1), replacement);

        // Assert
        Assert.Throws<InvalidOperationException>(replaceAction);
        Assert.Throws<InvalidOperationException>(revokeAction);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Project_rejects_null_or_empty_display_names(string? displayName)
    {
        // Failure mode: PRJ-N-001
        // Arrange
        var action = () => ProjectEntity.Create(displayName!, "kinetiq", "https://kinetiq.example/health", DateTimeOffset.UtcNow);

        // Act and Assert
        Assert.ThrowsAny<ArgumentException>(action);
    }

    [Fact]
    public void Project_rejects_null_slug_and_health_url()
    {
        // Failure mode: PRJ-N-001
        // Arrange
        var nullSlug = () => ProjectEntity.Create("Kinetiq", null!, "https://kinetiq.example/health", DateTimeOffset.UtcNow);
        var nullHealthUrl = () => ProjectEntity.Create("Kinetiq", "kinetiq", null!, DateTimeOffset.UtcNow);

        // Act and Assert
        Assert.ThrowsAny<ArgumentException>(nullSlug);
        Assert.ThrowsAny<ArgumentException>(nullHealthUrl);
    }

    [Theory]
    [InlineData("https://localhost/health")]
    [InlineData("https://10.0.0.1/health")]
    [InlineData("https://192.168.1.10/health")]
    public void Project_rejects_private_or_local_health_urls(string healthUrl)
    {
        // Failure mode: PRJ-B-003
        // Arrange
        var action = () => ProjectEntity.Create("Kinetiq", "kinetiq", healthUrl, DateTimeOffset.UtcNow);

        // Act and Assert
        Assert.Throws<ArgumentException>(action);
    }

    [Theory]
    [InlineData("http://example.com/health")]
    [InlineData("https://user@example.com/health")]
    [InlineData("https://127.0.0.1/health")]
    [InlineData("https://[::1]/health")]
    [InlineData("https://[fd00::1]/health")]
    [InlineData("https://[fe80::1]/health")]
    [InlineData("https://172.16.0.1/health")]
    [InlineData("https://192.168.1.1/health")]
    [InlineData("https://172.31.0.1/health")]
    [InlineData("https://169.254.1.1/health")]
    public void Project_rejects_non_public_health_url_variants(string healthUrl)
    {
        // Failure mode: PRJ-B-003
        // Arrange
        var action = () => ProjectEntity.Create("Kinetiq", "kinetiq", healthUrl, DateTimeOffset.UtcNow);

        // Act and Assert
        Assert.Throws<ArgumentException>(action);
    }

    [Theory]
    [InlineData("https://8.8.8.8/health")]
    [InlineData("https://172.0.0.1/health")]
    [InlineData("https://8.16.0.1/health")]
    [InlineData("https://8.168.0.1/health")]
    [InlineData("https://8.254.1.1/health")]
    public void Project_accepts_public_health_url_variants(string healthUrl)
    {
        // Failure mode: PRJ-B-003
        // Arrange and Act
        var project = ProjectEntity.Create("Kinetiq", "kinetiq", healthUrl, DateTimeOffset.UtcNow);

        // Assert
        Assert.Equal(healthUrl, project.ProductionHealthUrl.Value);
    }

    [Fact]
    public void Credential_hashing_options_reject_missing_or_invalid_keys()
    {
        // Failure mode: PRJ-N-005
        // Arrange
        var empty = string.Empty;
        var invalid = "not-base64";
        var valid = Convert.ToBase64String(new byte[32]);

        // Act and Assert
        Assert.False(CredentialHashingOptions.IsValid(empty));
        Assert.False(CredentialHashingOptions.IsValid(invalid));
        Assert.True(CredentialHashingOptions.IsValid(valid));
    }
}
