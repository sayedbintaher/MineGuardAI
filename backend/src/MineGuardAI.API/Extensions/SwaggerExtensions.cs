using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.OpenApi;

namespace MineGuardAI.API.Extensions
{
    public static class SwaggerExtensions
    {
        public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();

            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "MineGuard AI API",
                    Version = "v1",
                    Description = "Intelligent Equipment Maintenance" +
                    "and AI-Assisted Management System"
                });
            });
            return services;
        }

        public static WebApplication UserSwaggerDocumentation(this WebApplication app)
        {
            app.UseSwagger();

            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "MineGuard AI API v1");

                options.DocumentTitle = "MineGuard AI - API Documentation";

                options.RoutePrefix = "swagger";
            });
            return app;
        }
    }
}