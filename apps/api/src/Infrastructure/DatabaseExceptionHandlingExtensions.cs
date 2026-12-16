using Microsoft.AspNetCore.Diagnostics;
using Npgsql;

namespace api.src.Infrastructure;

public static class DatabaseExceptionHandlingExtensions
{
    public static void UseDatabaseExceptionHandling(this WebApplication app)
    {
        app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
        {
            var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
            while (exception is not null && exception is not NpgsqlException)
            {
                exception = exception.InnerException;
            }

            if (exception is NpgsqlException)
            {
                await Results.Problem(
                    statusCode: StatusCodes.Status503ServiceUnavailable,
                    title: "Service unavailable")
                    .ExecuteAsync(context);
                return;
            }

            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        }));
    }
}
