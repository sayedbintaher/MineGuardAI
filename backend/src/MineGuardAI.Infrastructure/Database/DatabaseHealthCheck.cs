using Dapper;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Npgsql;

namespace MineGuardAI.Infrastructure.Database;

public class DatabaseHealthCheck : IHealthCheck
{
    private readonly NpgsqlDataSource _dataSource;

    public DatabaseHealthCheck(
        NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection =
                await _dataSource.OpenConnectionAsync(
                    cancellationToken);

            var result = await connection.ExecuteScalarAsync<int>(
                new CommandDefinition(
                    "SELECT 1",
                    commandTimeout: 5,
                    cancellationToken: cancellationToken));

            return result == 1
                ? HealthCheckResult.Healthy(
                    "PostgreSQL is available.")
                : HealthCheckResult.Unhealthy(
                    "Unexpected database response.");
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            return HealthCheckResult.Unhealthy(
                "PostgreSQL is unavailable.",
                exception);
        }
    }
}