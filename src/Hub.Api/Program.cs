using System.Text.Json.Serialization;
using Hub.Api.Auth;
using Hub.Api.Infrastructure;
using Hub.Application;
using Hub.Infrastructure;
using Hub.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using Serilog;

Log.Logger = new LoggerConfiguration().WriteTo.Console().CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((ctx, services, cfg) => cfg
        .ReadFrom.Configuration(ctx.Configuration)
        .ReadFrom.Services(services),
        // Keep the bootstrap logger untouched: it can only be frozen once per process, which breaks
        // multiple hosts in one process (WebApplicationFactory tests).
        preserveStaticLogger: true);

    builder.Services.AddControllers(o =>
            // Secure by default: every controller action needs a signed-in user unless marked [AllowAnonymous].
            o.Filters.Add(new AuthorizeFilter()))
        .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
    builder.Services.AddProblemDetails();
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.AddOpenApi();
    builder.Services.AddHealthChecks().AddCheck<DatabaseHealthCheck>("database");
    builder.Services.AddInfrastructure(builder.Configuration);
    builder.Services.AddApplication();
    builder.Services.AddHubAuth(builder.Configuration, builder.Environment);

    var app = builder.Build();

    using (var scope = app.Services.CreateScope())
    {
        // Single-instance SQLite: apply pending migrations at startup, then seed the first admin.
        scope.ServiceProvider.GetRequiredService<HubDbContext>().Database.Migrate();
        await AdminSeeder.SeedAsync(scope.ServiceProvider);
    }

    app.UseExceptionHandler();
    app.UseStatusCodePages();
    app.UseSerilogRequestLogging();
    app.UseAuthentication();
    app.UseAuthorization();

    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi().AllowAnonymous();
    }

    app.MapHealthChecks("/health", HealthResponseWriter.Options).AllowAnonymous();
    app.MapControllers();

    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "Hub.Api terminated unexpectedly");
    throw;
}
finally
{
    Log.CloseAndFlush();
}

public partial class Program;
