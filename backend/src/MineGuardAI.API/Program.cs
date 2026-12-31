using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using MineGuardAI.API.ExceptionHandlers;
using MineGuardAI.API.Extensions;
using MineGuardAI.API.Filters;
using MineGuardAI.Application;
using MineGuardAI.Infrastructure;
using MineGuardAI.Infrastructure.Database;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog(
    (context, services, configuration) =>
    {
        configuration
            .ReadFrom.Configuration(context.Configuration)
            .ReadFrom.Services(services);

        if (context.HostingEnvironment.IsDevelopment())
        {
            configuration.WriteTo.File(
                path: "logs/mineguard-.log",
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 7,
                fileSizeLimitBytes: 10 * 1024 * 1024,
                rollOnFileSizeLimit: true);
        }
    });

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidationFilter>();
});

builder.Services.AddApplication();

builder.Services.AddInfrastructure(
    builder.Configuration);


builder.Services.AddMineGuardAuthentication(
    builder.Configuration);

builder.Services.AddSwaggerDocumentation();

builder.Services.AddExceptionHandler<
    GlobalExceptionHandler>();

builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        context.ProblemDetails.Extensions["traceId"] =
            context.HttpContext.TraceIdentifier;

        context.ProblemDetails.Instance ??=
            context.HttpContext.Request.Path.Value;
    };
});

builder.Services.AddHealthChecks()
    .AddCheck<DatabaseHealthCheck>(
        "postgresql",
        tags: new[] { "ready" },
        timeout: TimeSpan.FromSeconds(10));


var app = builder.Build();

app.UseSerilogRequestLogging(options =>
{
    options.EnrichDiagnosticContext =
        (diagnosticContext, httpContext) =>
        {
            diagnosticContext.Set(
                "TraceId",
                httpContext.TraceIdentifier);
        };
});

app.UseExceptionHandler();

app.UseStatusCodePages();

app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.UseSwaggerDocumentation();
}

app.UseRouting();

app.UseRateLimiter();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.MapHealthChecks(
    "/health/live",
    new HealthCheckOptions
    {
        Predicate = _ => false
    })
    .AllowAnonymous();

app.MapHealthChecks(
    "/health",
    new HealthCheckOptions
    {
        Predicate = check =>
            check.Tags.Contains("ready")
    })
    .AllowAnonymous();

await app.SeedAdminAsync();

app.Run();