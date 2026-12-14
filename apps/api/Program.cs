var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/health/live", () => Results.Ok(new { status = "ok" }));
app.MapGet("/", () => Results.Ok(new { name = "Pulse", status = "ready" }));

app.Run();
