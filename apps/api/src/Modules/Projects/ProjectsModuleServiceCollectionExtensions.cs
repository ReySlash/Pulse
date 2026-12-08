using api.src.Modules.Projects.Application.Handlers;
using api.src.Modules.Projects.Application.Ports;
using api.src.Modules.Projects.Infrastructure;
using api.src.Modules.Projects.Infrastructure.Persistence;
// using Microsoft.Extensions.Configuration;
// using Microsoft.Extensions.DependencyInjection;

namespace api.src.Modules.Projects;

public static class ProjectsModuleServiceCollectionExtensions
{
    public static IServiceCollection AddProjectsModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<CredentialHashingOptions>()
            .Bind(configuration.GetSection(CredentialHashingOptions.SectionName))
            .Validate(options => CredentialHashingOptions.IsValid(options.HmacKeyBase64),
                $"{CredentialHashingOptions.SectionName}:HmacKeyBase64 must be non-empty valid Base64.")
            .ValidateOnStart();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IIngestionCredentialRepository, IngestionCredentialRepository>();
        services.AddScoped<IProjectsUnitOfWork, ProjectsUnitOfWork>();
        services.AddSingleton<ICredentialMaterialGenerator, CredentialMaterialGenerator>();
        services.AddScoped<CreateProjectCommandHandler>();
        services.AddScoped<UpdateProjectCommandHandler>();
        services.AddScoped<ArchiveProjectCommandHandler>();
        services.AddScoped<RestoreProjectCommandHandler>();
        services.AddScoped<CreateProductionCredentialCommandHandler>();
        services.AddScoped<RevokeCredentialCommandHandler>();
        services.AddScoped<ReplaceProductionCredentialCommandHandler>();
        services.AddScoped<GetProjectQueryHandler>();
        services.AddScoped<ListProjectsQueryHandler>();
        return services;
    }
}
