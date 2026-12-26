using Dapper;
using MineGuardAI.Application.Interfaces.Repositories;
using MineGuardAI.Domain.Entities;
using Npgsql;

namespace MineGuardAI.Infrastructure.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly NpgsqlDataSource _dataSource;

    public RefreshTokenRepository(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }

    public async Task<RefreshToken?> CreateAsync(
    RefreshToken token,
    string expectedPasswordHash,
    CancellationToken cancellationToken = default)
    {
        const string sql = """
        WITH eligible_user AS
        (
            SELECT u.id
            FROM public.users u
            WHERE u.id = @UserId
                AND u.is_active = TRUE
                AND u.password_hash = @ExpectedPasswordHash
            FOR UPDATE
        )
        INSERT INTO public.refresh_tokens
        (
            id,
            user_id,
            token_hash,
            family_id,
            created_at,
            expires_at
        )
        SELECT
            @Id,
            eu.id,
            @TokenHash,
            @FamilyId,
            statement_timestamp(),
            statement_timestamp() + INTERVAL '168 hours'
        FROM eligible_user eu
        RETURNING
            id,
            user_id,
            token_hash,
            family_id,
            created_at,
            expires_at,
            revoked_at,
            replace_by_token_id AS "ReplacedByTokenId";
        """;

        await using var connection =
            await _dataSource.OpenConnectionAsync(cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<RefreshToken>(
            new CommandDefinition(
                sql,
                new
                {
                    token.Id,
                    token.UserId,
                    token.TokenHash,
                    token.FamilyId,
                    ExpectedPasswordHash = expectedPasswordHash
                },
                cancellationToken: cancellationToken
            )
        );
    }

    public async Task<bool> IsSessionActiveAsync(
        Guid userId,
        Guid familyId,
        string roleName,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT EXISTS
            (
                SELECT 1
                FROM public.refresh_tokens rt

                INNER JOIN public.users u
                    ON u.id = rt.user_id

                INNER JOIN public.roles r
                    ON r.id = u.role_id

                WHERE rt.user_id = @UserId
                    AND rt.family_id = @FamilyId
                    AND rt.revoked_at IS NULL
                    AND rt.expires_at > statement_timestamp()
                    AND u.is_active = TRUE
                    AND r.name = @RoleName
            );
            """;

        await using var connection =
            await _dataSource.OpenConnectionAsync(cancellationToken);

        return await connection.ExecuteScalarAsync<bool>(
            new CommandDefinition(
                sql,
                new
                {
                    UserId = userId,
                    FamilyId = familyId,
                    RoleName = roleName
                },
                cancellationToken: cancellationToken
            )
        );
    }

    public async Task RevokeSessionAsync(
        string tokenHash,
        CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT public.fn_revoke_refresh_session(
                @TokenHash
            );
            """;

        await using var connection =
            await _dataSource.OpenConnectionAsync(cancellationToken);

        await connection.ExecuteAsync(
            new CommandDefinition(
                sql,
                new
                {
                    TokenHash = tokenHash
                },
                cancellationToken: cancellationToken
            )
        );
    }

    public async Task<RefreshToken?> RotateAsync(
    string currentTokenHash,
    Guid newTokenId,
    string newTokenHash,
    CancellationToken cancellationToken = default)
    {
        const string sql = """
        SELECT
            rt.id,
            rt.user_id,
            rt.token_hash,
            rt.family_id,
            rt.created_at,
            rt.expires_at,
            rt.revoked_at,
            rt.replace_by_token_id AS "ReplacedByTokenId"
        FROM public.fn_rotate_refresh_token(
            @CurrentTokenHash,
            @NewTokenId,
            @NewTokenHash
        ) rt;
        """;

        await using var connection =
            await _dataSource.OpenConnectionAsync(cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<RefreshToken>(
            new CommandDefinition(
                sql,
                new
                {
                    CurrentTokenHash = currentTokenHash,
                    NewTokenId = newTokenId,
                    NewTokenHash = newTokenHash
                },
                cancellationToken: cancellationToken
            )
        );
    }
}