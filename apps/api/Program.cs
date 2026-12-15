using api.src.modules.auth;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Add OpenAPI documentation
builder.Services.AddOpenApi();

// Add CORS configuration
builder.Services.AddCors(options => options.AddPolicy("web", policy =>
    policy.WithOrigins("http://127.0.0.1:5173")
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials()));

// Add authentication services
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options => // Configure cookie authentication
    {
        options.Cookie.Name = "pulse_session";
        options.Events.OnRedirectToLogin = context => // Handle unauthorized access
        {
            // Return 401 for unauthorized access instead of redirecting
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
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

app.MapAuthEndpoints();

app.MapGet("/health/live", () => Results.Ok(new { status = "ok" }));
app.MapGet("/", () => Results.Ok(new { name = "Pulse", status = "ready" }));

app.Run();
