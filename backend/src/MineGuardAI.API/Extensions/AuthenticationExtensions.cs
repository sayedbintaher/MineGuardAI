using System.IdentityModel.Tokens.Jwt;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using MineGuardAI.Application.Interfaces.Repositories;
using MineGuardAI.Domain.Common;
using MineGuardAI.Infrastructure.Configurations;

namespace MineGuardAI.API.Extensions;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddMineGuardAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // ==========================================
        // 1. JWT Configuration
        // ==========================================

        var jwtOptions = configuration
            .GetSection("Jwt")
            .Get<JwtOptions>()
            ?? throw new InvalidOperationException(
                "JWT configuration is missing.");

        if (string.IsNullOrWhiteSpace(jwtOptions.Issuer)
            || string.IsNullOrWhiteSpace(jwtOptions.Audience)
            || string.IsNullOrWhiteSpace(jwtOptions.Secret))
        {
            throw new InvalidOperationException(
                "JWT configuration is incomplete.");
        }

        var keyBytes = Convert.FromBase64String(
            jwtOptions.Secret);

        if (keyBytes.Length < 32)
        {
            throw new InvalidOperationException(
                "The JWT signing key must contain at least 32 bytes.");
        }

        // ==========================================
        // 2. Authentication Origin Validation
        // ==========================================

        var allowedOrigin = configuration["Auth:AllowedOrigin"];

        if (!Uri.TryCreate(
                allowedOrigin,
                UriKind.Absolute,
                out var origin)
            || origin.Scheme != Uri.UriSchemeHttps
            || origin.AbsolutePath != "/"
            || origin.Query.Length != 0
            || origin.Fragment.Length != 0
            || origin.UserInfo.Length != 0)
        {
            throw new InvalidOperationException(
                "A valid HTTPS authentication origin is required.");
        }

        services.AddSingleton(jwtOptions);

        // ==========================================
        // 3. JWT Authentication
        // ==========================================

        services
            .AddAuthentication(
                JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;

                options.IncludeErrorDetails = false;

                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,

                        ValidIssuer = jwtOptions.Issuer,

                        ValidateAudience = true,

                        ValidAudience = jwtOptions.Audience,

                        ValidateIssuerSigningKey = true,

                        IssuerSigningKey =
                            new SymmetricSecurityKey(keyBytes),

                        RequireSignedTokens = true,

                        ValidAlgorithms = new[]
                        {
                            SecurityAlgorithms.HmacSha256
                        },

                        ValidateLifetime = true,

                        RequireExpirationTime = true,

                        ClockSkew = TimeSpan.Zero,

                        NameClaimType = "name",

                        RoleClaimType = "role"
                    };

                // ==================================
                // 4. Database Session Validation
                // ==================================

                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async context =>
                    {
                        var principal = context.Principal;

                        var userIdClaim = principal?
                            .FindFirst(JwtRegisteredClaimNames.Sub)?
                            .Value;

                        var familyIdClaim = principal?
                            .FindFirst("sid")?
                            .Value;

                        var role = principal?
                            .FindFirst("role")?
                            .Value;

                        if (!Guid.TryParse(
                                userIdClaim,
                                out var userId)
                            || !Guid.TryParse(
                                familyIdClaim,
                                out var familyId)
                            || string.IsNullOrWhiteSpace(role))
                        {
                            context.Fail(
                                "Invalid access token claims.");

                            return;
                        }

                        var repository = context
                            .HttpContext
                            .RequestServices
                            .GetRequiredService<IRefreshTokenRepository>();

                        var isActive = await repository
                            .IsSessionActiveAsync(
                                userId,
                                familyId,
                                role,
                                context.HttpContext.RequestAborted
                            );

                        if (!isActive)
                        {
                            context.Fail(
                                "The session is no longer active.");
                        }
                    }
                };
            });

        // ==========================================
        // 5. Role-Based Authorization
        // ==========================================

        services.AddAuthorization(options =>
        {
            options.FallbackPolicy =
                new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .Build();

            options.AddPolicy(
                "AdminOnly",
                policy => policy.RequireRole(
                    RoleNames.Admin
                )
            );

            options.AddPolicy(
                "SupervisorOrAdmin",
                policy => policy.RequireRole(
                    RoleNames.Supervisor,
                    RoleNames.Admin
                )
            );
        });

        // ==========================================
        // 6. Rate Limiting
        // ==========================================

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode =
                StatusCodes.Status429TooManyRequests;

            // Login rate limiting
            options.AddPolicy(
                "auth-login",
                httpContext =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey:
                            httpContext.Connection
                                .RemoteIpAddress?
                                .ToString()
                            ?? "unknown",

                        factory: _ =>
                            new FixedWindowRateLimiterOptions
                            {
                                PermitLimit = 5,

                                Window = TimeSpan.FromMinutes(1),

                                QueueLimit = 0,

                                QueueProcessingOrder =
                                    QueueProcessingOrder.OldestFirst,

                                AutoReplenishment = true
                            }
                    )
            );

            // Refresh and logout rate limiting
            options.AddPolicy(
                "auth-session",
                httpContext =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey:
                            httpContext.Connection
                                .RemoteIpAddress?
                                .ToString()
                            ?? "unknown",

                        factory: _ =>
                            new FixedWindowRateLimiterOptions
                            {
                                PermitLimit = 30,

                                Window = TimeSpan.FromMinutes(1),

                                QueueLimit = 0,

                                QueueProcessingOrder =
                                    QueueProcessingOrder.OldestFirst,

                                AutoReplenishment = true
                            }
                    )
            );
        });

        return services;
    }
}