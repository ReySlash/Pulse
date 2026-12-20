namespace api.src.Modules.Projects.DTOs;

/// <summary>Represents the current availability state and incident history for a project.</summary>
public sealed record ProjectAvailabilityResponse(
    string Status,
    IReadOnlyList<ProjectAvailabilityIncidentResponse> Incidents);

/// <summary>Represents an active availability incident for a project.</summary>
public sealed record ProjectAvailabilityIncidentResponse(
    DateTimeOffset StartedAt,
    DateTimeOffset? ResolvedAt);
