using api.src.Data;
using api.src.Health;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Add DbContext to the service container
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddPulseHealthChecks();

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

app.UseAuthorization();

app.MapPulseHealthChecks();

app.MapControllers();

app.Run();
