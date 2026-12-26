using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace MineGuardAI.API.Extensions;

public static class SwaggerExtensions
{
    public static IServiceCollection
        AddSwaggerDocumentation(
            this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "MineGuard AI API",

                Version = "v1",

                Description =
                    "Intelligent Equipment Maintenance " +
                    "and AI-Assisted Management System"
            });

            options.AddSecurityDefinition(
                "Bearer",
                new OpenApiSecurityScheme
                {
                    Name = "Authorization",

                    Type = SecuritySchemeType.Http,

                    Scheme = "bearer",

                    BearerFormat = "JWT",

                    In = ParameterLocation.Header,

                    Description =
                        "Enter your JWT access token."
                });

            options.AddSecurityRequirement(
                document => new OpenApiSecurityRequirement
                {
                    [
                        new OpenApiSecuritySchemeReference(
                            "Bearer",
                            document)
                    ] = new List<string>()
                });

            options.OperationFilter<
                AllowAnonymousOperationFilter>();
        });

        return services;
    }

    public static WebApplication
        UseSwaggerDocumentation(
            this WebApplication app)
    {
        app.UseSwagger();

        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint(
                "/swagger/v1/swagger.json",
                "MineGuard AI API v1");

            options.DocumentTitle =
                "MineGuard AI - API Documentation";

            options.RoutePrefix = "swagger";
        });

        return app;
    }
}

public class AllowAnonymousOperationFilter
    : IOperationFilter
{
    public void Apply(
        OpenApiOperation operation,
        OperationFilterContext context)
    {
        var allowsAnonymous = context.ApiDescription
            .ActionDescriptor
            .EndpointMetadata
            .OfType<IAllowAnonymous>()
            .Any();

        if (allowsAnonymous)
        {
            operation.Security =
                new List<OpenApiSecurityRequirement>();
        }
    }
}

