using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using MineGuardAI.API.ExceptionHandlers;
using MineGuardAI.API.Extensions;
using MineGuardAI.API.Filters;
using MineGuardAI.Application;
using MineGuardAI.Infrastructure;
using MineGuardAI.Infrastructure.Database;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// --------------------------------------------------
// Configure Serilog
// --------------------------------------------------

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

// --------------------------------------------------
// Register services
// --------------------------------------------------

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidationFilter>();
});

builder.Services.AddApplication();

builder.Services.AddInfrastructure(
    builder.Configuration);

// JWT, authorization and rate limiting
builder.Services.AddMineGuardAuthentication(
    builder.Configuration);

builder.Services.AddSwaggerDocumentation();

// Exception handling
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

// Health checks
builder.Services.AddHealthChecks()
    .AddCheck<DatabaseHealthCheck>(
        "postgresql",
        tags: new[] { "ready" },
        timeout: TimeSpan.FromSeconds(10));

// --------------------------------------------------
// Build application
// --------------------------------------------------

var app = builder.Build();

// --------------------------------------------------
// Configure middleware
// --------------------------------------------------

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

// --------------------------------------------------
// Map endpoints
// --------------------------------------------------

app.MapControllers();

// Application liveness
app.MapHealthChecks(
    "/health/live",
    new HealthCheckOptions
    {
        Predicate = _ => false
    })
    .AllowAnonymous();

// Database readiness
app.MapHealthChecks(
    "/health",
    new HealthCheckOptions
    {
        Predicate = check =>
            check.Tags.Contains("ready")
    })
    .AllowAnonymous();

// --------------------------------------------------
// Initialize administrator when enabled
// --------------------------------------------------

await app.SeedAdminAsync();

// --------------------------------------------------
// Run application
// --------------------------------------------------

app.Run();