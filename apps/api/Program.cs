using api.src.Health;
using api.src.Identity;
using api.src.Infrastructure.Persistence;
using api.src.Infrastructure.Errors;
using api.src.Modules.Projects;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Headers;
using System.Security.Claims;

// Check if the first argument is "recover-owner"
if (args.FirstOrDefault()?.Equals("recover-owner", StringComparison.OrdinalIgnoreCase) is true)
{
    // Run the owner recovery command and exit
    Environment.ExitCode = await OwnerRecoveryCommand.RunAsync(args);
    return;
}

// Create the web application builder
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ProjectsExceptionHandler>();
builder.Services.AddOpenApi();

// Add DbContext to the service container
builder.Services.AddDbContext<PulseDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add projects module
builder.Services.AddProjectsModule(builder.Configuration);

// Add health checks
builder.Services.AddPulseHealthChecks();

// Configure cookies
var cookieSecurePolicy = builder.Environment.IsDevelopment()
    // In development, allow HTTP cookies (SameSite=None + Secure=False)
    ? CookieSecurePolicy.SameAsRequest
    // In production, require HTTPS cookies (SameSite=None + Secure=True)
    : CookieSecurePolicy.Always;

// Cookie names
var authCookieName = builder.Environment.IsDevelopment()
    ? "PulseAuth"
    : "__Host-PulseAuth";

// Antiforgery cookie name
var antiforgeryCookieName = builder.Environment.IsDevelopment()
    ? "PulseAntiforgery"
    : "__Host-PulseAntiforgery";

// PwnedPasswords client
builder.Services.AddHttpClient("PwnedPasswords", client =>
{
    // Base address for the PwnedPasswords API
    client.BaseAddress = new Uri("https://api.pwnedpasswords.com/");
    // Set user agent header
    client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("Pulse", "1.0"));
    // Set timeout
    client.Timeout = TimeSpan.FromSeconds(2);
});


// Password validator
builder.Services.AddScoped<IPasswordValidator<ApplicationUser>, PwnedPasswordValidator>();

// Sign in rate limiter
builder.Services.AddSingleton<SignInRateLimiter>();

// Owner provisioning options
builder.Services.AddOptions<OwnerProvisioningOptions>()
    .BindConfiguration(OwnerProvisioningOptions.SectionName);

// Owner provisioning hosted service
builder.Services.AddHostedService<OwnerProvisioningHostedService>();

// Identity core
builder.Services.AddIdentityCore<ApplicationUser>(options =>
{
    options.Password.RequiredLength = 12; // Minimum length of 12 characters
    options.Password.RequireDigit = false; // Don't require digits
    options.Password.RequireLowercase = false; // Don't require lowercase
    options.Password.RequireUppercase = false; // Don't require uppercase
    options.Password.RequireNonAlphanumeric = false; // Don't require non-alphanumeric
    options.User.RequireUniqueEmail = true; // Require unique email
    options.SignIn.RequireConfirmedAccount = false; // Don't require confirmed account
    options.Lockout.AllowedForNewUsers = true; // Allow lockout for new users
    options.Lockout.MaxFailedAccessAttempts = 5; // Maximum failed access attempts
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15); // Default lockout time span
}).AddEntityFrameworkStores<PulseDbContext>() 
    .AddSignInManager(); 

// Authentication
builder.Services
    .AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddIdentityCookies();

// Authorization
builder.Services.AddAuthorization();

// Time provider
builder.Services.AddSingleton<TimeProvider>(TimeProvider.System);

// Antiforgery
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN"; // Header name for CSRF token
    options.Cookie.Name = antiforgeryCookieName; // Cookie name for CSRF token
    options.Cookie.HttpOnly = false; // Allow JavaScript to read the cookie
    options.Cookie.SecurePolicy = cookieSecurePolicy; // Secure policy for the cookie
    options.Cookie.SameSite = SameSiteMode.Lax; // Same site policy for the cookie
    options.Cookie.Path = "/"; // Path for the cookie
});


// Dashboard origins
var dashboardOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins") // Get the allowed origins from the configuration
    .Get<string[]>() // Get the string array from the configuration
    ?.Where(origin => !string.IsNullOrWhiteSpace(origin)) // Filter out empty origins
    .ToArray() // Convert to array
    ?? ["https://pulse.reyslash.com"]; // Default origin

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("Dashboard", policy =>
    {
        policy.WithOrigins(dashboardOrigins) // Allow the dashboard origins
            .AllowAnyHeader() // Allow any header
            .AllowAnyMethod() // Allow any method
            .AllowCredentials(); // Allow credentials
    });
});


// Application cookie
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = authCookieName; // Cookie name for authentication
    options.Cookie.HttpOnly = true; // Prevents JavaScript from accessing the auth cookie
    options.Cookie.SecurePolicy = cookieSecurePolicy; // Secure policy for the cookie
    options.Cookie.SameSite = SameSiteMode.Lax; // Same site policy for the cookie
    options.Cookie.Path = "/"; // Path for the cookie
    options.ExpireTimeSpan = TimeSpan.FromHours(8); // Expire time for the cookie
    options.SlidingExpiration = true; // Sliding expiration
    options.Events.OnSigningIn = context =>
    {
        var identity = context.Principal?.Identities.FirstOrDefault(); // Get the first identity
        if (identity is not null && !identity.HasClaim(claim => claim.Type == "pulse_session_issued_at")) // Check if the identity has the claim
        {
            identity.AddClaim(new System.Security.Claims.Claim(
                "pulse_session_issued_at", // Claim type
                context.HttpContext.RequestServices.GetRequiredService<TimeProvider>()
                    .GetUtcNow().ToUnixTimeSeconds().ToString())); // Claim value
        }

        return Task.CompletedTask;
    };
    // Validate the principal
    options.Events.OnValidatePrincipal = context =>
    {
        var issuedAt = context.Principal?.FindFirstValue("pulse_session_issued_at"); // Get the issued at value
        var now = context.HttpContext.RequestServices.GetRequiredService<TimeProvider>().GetUtcNow(); // Get the current time
        if (!long.TryParse(issuedAt, out var issuedAtSeconds) || // Parse the issued at value
            now - DateTimeOffset.FromUnixTimeSeconds(issuedAtSeconds) > TimeSpan.FromDays(7)) // Check if the session is older than 7 days
        {
            context.RejectPrincipal(); // Reject the principal if the session is older than 7 days
        }

        return Task.CompletedTask;
    };
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();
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
