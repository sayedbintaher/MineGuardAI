using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using MineGuardAI.API.Extensions;
using MineGuardAI.Application;
using MineGuardAI.Infrastructure;
using MineGuardAI.Infrastructure.Database;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddApplication();

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddSwaggerDocumentation();

builder.Services.AddHealthChecks().AddCheck<DatabaseHealthCheck>(
    "postgresql",
    tags: new[] { "ready" },
    timeout: TimeSpan.FromSeconds(10)
);

var app = builder.Build();

// Configure the HTTP request pipeline.

if (app.Environment.IsDevelopment())
{
    app.UserSwaggerDocumentation();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapHealthChecks("/health/live",
    new HealthCheckOptions
    {
        Predicate = _ => false
    }
);

app.MapHealthChecks("/health",
    new HealthCheckOptions
    {
        Predicate = check =>
            check.Tags.Contains("ready")
    }
);

app.Run();
