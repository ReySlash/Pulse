using api.src.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using api.src.Modules.Auth.Entities;
using api.src.Modules.Auth;

var builder = WebApplication.CreateBuilder(args);

// Add OpenAPI documentation
builder.Services.AddOpenApi();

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

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("web");
app.UseAuthentication();
app.UseAuthorization();

// Map controllers
app.MapAuthController();

// Health checks
app.MapGet("/api/v1/health/live", () => Results.Ok(new { status = "ok" }));

// Root endpoint
app.MapGet("/api/v1/", () => Results.Ok(new { name = "Pulse", status = "ready" }));

app.Run();
