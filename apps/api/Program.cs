using api.src.Infrastructure.Persistence;
using api.src.Infrastructure;
using Microsoft.EntityFrameworkCore;
using api.src.Modules;
using api.src.Modules.Auth.Entities;
using api.src.Modules.Auth;
using api.src.Modules.Projects;
using api.src.Modules.Ingestion;
using api.src.Modules.Ingestion.Services;
using api.src.Modules.Ingestion.Repositories;
using api.src.Modules.Projects.Repositories;
using api.src.Modules.Projects.Services;

var builder = WebApplication.CreateBuilder(args);

// Add OpenAPI documentation
builder.Services.AddOpenApi();
builder.Services.AddValidation();

// Add CORS configuration
builder.Services.AddCors(options => options.AddPolicy("web", policy =>
    policy.WithOrigins("http://127.0.0.1:5173", "http://localhost:5173")
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials()));

// Add database context
builder.Services.AddDbContext<PulseDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add identity endpoints
builder.Services.AddIdentityApiEndpoints<UserModel>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.Password.RequiredLength = 12;
    options.Password.RequireDigit = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
})
    .AddEntityFrameworkStores<PulseDbContext>();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.SlidingExpiration = true;
    options.ExpireTimeSpan = TimeSpan.FromDays(3);
});

builder.Services.AddAuthorization();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<IProjectMetricsService, ProjectMetricsService>();
builder.Services.AddScoped<IExceptionService, ExceptionService>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<IRequestEventRepository, RequestEventRepository>();
builder.Services.AddScoped<IExceptionEventRepository, ExceptionEventRepository>();
builder.Services.AddSingleton<IIngestionKeyService, IngestionKeyService>();
builder.Services.AddScoped<IIngestionService, IngestionService>();
builder.Services.AddHttpClient();
builder.Services.Configure<AvailabilityProbeOptions>(
    builder.Configuration.GetSection("AvailabilityProbe"));
builder.Services.AddScoped<IAvailabilityProbeService, AvailabilityProbeService>();
builder.Services.AddHostedService<AvailabilityProbeWorker>();

var app = builder.Build();

app.UseDatabaseExceptionHandling();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("web");
app.UseAuthentication();
app.UseAuthorization();

// Map controllers
app.MapAuthController();
app.MapSystemEndpoints();
app.MapProjectEndpoints();
app.MapIngestionEndpoints();

app.Run();
