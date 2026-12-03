using api.src.Data;
using api.src.Health;
using api.src.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Headers;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllersWithViews();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Add DbContext to the service container
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddPulseHealthChecks();

var cookieSecurePolicy = builder.Environment.IsDevelopment()
    ? CookieSecurePolicy.SameAsRequest
    : CookieSecurePolicy.Always;
var authCookieName = builder.Environment.IsDevelopment()
    ? "PulseAuth"
    : "__Host-PulseAuth";
var antiforgeryCookieName = builder.Environment.IsDevelopment()
    ? "PulseAntiforgery"
    : "__Host-PulseAntiforgery";

builder.Services.AddHttpClient("PwnedPasswords", client =>
{
    client.BaseAddress = new Uri("https://api.pwnedpasswords.com/");
    client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("Pulse", "1.0"));
    client.Timeout = TimeSpan.FromSeconds(2);
});

builder.Services.AddScoped<IPasswordValidator<ApplicationUser>, PwnedPasswordValidator>();
builder.Services.AddSingleton<SignInRateLimiter>();
builder.Services.AddOptions<OwnerProvisioningOptions>()
    .BindConfiguration(OwnerProvisioningOptions.SectionName);
builder.Services.AddHostedService<OwnerProvisioningHostedService>();

builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    options.Password.RequiredLength = 12;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedAccount = false;
    options.Lockout.AllowedForNewUsers = true;
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
}).AddEntityFrameworkStores<AppDbContext>()
    .AddSignInManager();

builder.Services
    .AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddIdentityCookies();

builder.Services.AddAuthorization();

builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
    options.Cookie.Name = antiforgeryCookieName;
    options.Cookie.HttpOnly = false;
    options.Cookie.SecurePolicy = cookieSecurePolicy;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.Path = "/";
});

var dashboardOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>()
    ?? ["https://pulse.reyslash.com"];

builder.Services.AddCors(options =>
{
    options.AddPolicy("Dashboard", policy =>
    {
        policy.WithOrigins(dashboardOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = authCookieName;
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = cookieSecurePolicy;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.Path = "/";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
    options.Events.OnSigningIn = context =>
    {
        var identity = context.Principal?.Identities.FirstOrDefault();
        if (identity is not null && !identity.HasClaim(claim => claim.Type == "pulse_session_issued_at"))
        {
            identity.AddClaim(new System.Security.Claims.Claim(
                "pulse_session_issued_at",
                DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString()));
        }

        return Task.CompletedTask;
    };
    options.Events.OnValidatePrincipal = context =>
    {
        var issuedAt = context.Principal?.FindFirstValue("pulse_session_issued_at");
        if (!long.TryParse(issuedAt, out var issuedAtSeconds) ||
            DateTimeOffset.UtcNow - DateTimeOffset.FromUnixTimeSeconds(issuedAtSeconds) > TimeSpan.FromDays(7))
        {
            context.RejectPrincipal();
        }

        return Task.CompletedTask;
    };
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

var reverseProxyTerminatesTls = builder.Configuration.GetValue<bool>("ReverseProxy:TerminatesTls");

if (!app.Environment.IsDevelopment() && !reverseProxyTerminatesTls)
{
    app.UseHttpsRedirection();
}

app.UseCors("Dashboard");
app.UseAuthentication();
app.UseAuthorization();

app.MapPulseHealthChecks();

app.MapControllers();

app.Run();
