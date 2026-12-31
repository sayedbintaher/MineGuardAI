using Dapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MineGuardAI.Application.Interfaces.Repositories;
using MineGuardAI.Application.Interfaces.Services;
using MineGuardAI.Infrastructure.Database;
using MineGuardAI.Infrastructure.Repositories;
using MineGuardAI.Infrastructure.Services;
using Npgsql;

namespace MineGuardAI.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString(
                "DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Database connection string is missing.");
        }

        services.AddSingleton<NpgsqlDataSource>(_ =>
        {
            return NpgsqlDataSource.Create(connectionString);
        });

        services.AddDbContext<MineGuardDbContext>((serviceProvider, options) =>
        {
            var dataSource = serviceProvider.GetRequiredService<NpgsqlDataSource>();
            options.UseNpgsql(dataSource);
        });

        DefaultTypeMap.MatchNamesWithUnderscores = true;

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IEquipmentRepository, EquipmentRepository>();

        services.AddSingleton<IPasswordService, PasswordService>();
        services.AddSingleton<ITokenService, TokenService>();
        
        return services;
    }
}