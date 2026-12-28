using System.Data;
using Dapper;
using Microsoft.EntityFrameworkCore;
using MineGuardAI.Application.Common;
using MineGuardAI.Application.DTOs.Users;
using MineGuardAI.Application.Exceptions;
using MineGuardAI.Application.Interfaces.Repositories;
using MineGuardAI.Domain.Common;
using MineGuardAI.Domain.Entities;
using MineGuardAI.Infrastructure.Database;
using Npgsql;

namespace MineGuardAI.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly MineGuardDbContext _context;
    private readonly NpgsqlDataSource _dataSource;

    public UserRepository(
        MineGuardDbContext context,
        NpgsqlDataSource dataSource)
    {
        _context = context;
        _dataSource = dataSource;
    }

    public async Task CreateAsync(
        User user,
        CancellationToken cancellationToken = default)
    {
        _context.Users.Add(user);

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<User?> GetByEmailAsync(
        string Email,
        CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .AsNoTracking()
            .Include(x => x.Role)
            .FirstOrDefaultAsync(
                x => x.Email == Email,
                cancellationToken
            );
    }

    public async Task<User?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .AsNoTracking()
            .Include(x => x.Role)
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken
            );
    }

    public async Task<PagedResult<UserResponse>> GetPagedAsync(
        UserFilterRequest request,
        CancellationToken cancellationToken = default)
    {
        var sortColumn = request.SortBy?.ToLowerInvariant() switch
        {
            "fullname" => "u.full_name",
            "email" => "u.email",
            "role" => "r.name",
            "isactive" => "u.is_active",
            "createdat" => "u.created_at",
            _ => "u.created_at"
        };

        var sortDirection = string.Equals(
            request.SortDirection,
            "asc",
            StringComparison.OrdinalIgnoreCase)
            ? "ASC"
            : "DESC";

        const string fromAndWhere = """
            FROM public.users u

            INNER JOIN public.roles r
                ON r.id = u.role_id

            WHERE
            (
                CAST(@Search AS TEXT) IS NULL

                OR strpos(
                    lower(u.full_name),
                    lower(CAST(@Search AS TEXT))
                ) > 0

                OR strpos(
                    lower(u.email),
                    lower(CAST(@Search AS TEXT))
                ) > 0
            )

            AND
            (
                CAST(@Role AS TEXT) IS NULL
                OR r.name = @Role
            )

            AND
            (
                CAST(@IsActive AS BOOLEAN) IS NULL
                OR u.is_active = @IsActive
            )
            """;

        var sql = $"""
            SELECT COUNT(*)
            {fromAndWhere};

            SELECT
                u.id,
                u.full_name,
                u.email,
                r.name AS role,
                u.is_active,
                u.created_at,
                u.updated_at
            {fromAndWhere}

            ORDER BY
                {sortColumn} {sortDirection},
                u.id ASC

            LIMIT @PageSize
            OFFSET @Offset;
            """;

        var parameters = new
        {
            Search = string.IsNullOrWhiteSpace(request.Search)
                ? null
                : request.Search.Trim(),

            Role = string.IsNullOrWhiteSpace(request.Role)
                ? null
                : request.Role.Trim(),

            request.IsActive,

            request.PageSize,

            Offset = ((long)request.PageNumber - 1)
                     * request.PageSize
        };

        await using var connection =
            await _dataSource.OpenConnectionAsync(
                cancellationToken
            );

        await using var transaction =
            await connection.BeginTransactionAsync(
                IsolationLevel.RepeatableRead,
                cancellationToken
            );

        long totalCount;
        List<UserResponse> items;

        using (var reader = await connection.QueryMultipleAsync(
            new CommandDefinition(
                sql,
                parameters,
                transaction,
                cancellationToken: cancellationToken
            )))
        {
            totalCount = await reader.ReadSingleAsync<long>();

            items = (await reader.ReadAsync<UserResponse>())
                .ToList();
        }

        await transaction.CommitAsync(cancellationToken);

        return new PagedResult<UserResponse>(
            items,
            request.PageNumber,
            request.PageSize,
            totalCount
        );
    }

    public async Task<Role?> GetRoleByNameAsync(
        string roleName,
        CancellationToken cancellationToken = default)
    {
        return await _context.Roles
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Name == roleName,
                cancellationToken
            );
    }

    public async Task UpdateAsync(
        Guid id,
        string fullName,
        string email,
        Guid roleId,
        Guid actorId,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken
            );

        var user = await LockUsersAsync(
            actorId,
            id,
            cancellationToken
        );

        var roleChanged = user.RoleId != roleId;
        var emailChanged = user.Email != email;


        if (roleChanged && await _context.Technicians.AnyAsync(
            x => x.UserId == user.Id,
            cancellationToken))
        {
            throw new ConflictException(
                "The role of a user linked to a technician " +
                "profile cannot be changed."
            );
        }

        user.FullName = fullName;
        user.Email = email;
        user.RoleId = roleId;
        user.UpdatedAt = DateTime.UtcNow;

        await SaveUserChangesAsync(cancellationToken);

        // Revoke existing sessions when security-related
        // user information changes.
        if (roleChanged || emailChanged)
        {
            await RevokeUserSessionsAsync(
                user.Id,
                cancellationToken
            );
        }

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task UpdateStatusAsync(
        Guid id,
        bool isActive,
        Guid actorId,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken
            );

        var user = await LockUsersAsync(
            actorId,
            id,
            cancellationToken
        );

        var statusChanged = user.IsActive != isActive;

        if (statusChanged)
        {
            user.IsActive = isActive;
            user.UpdatedAt = DateTime.UtcNow;

            await SaveUserChangesAsync(cancellationToken);
        }

        if (statusChanged || !isActive)
        {
            await RevokeUserSessionsAsync(
                user.Id,
                cancellationToken
            );
        }

        await transaction.CommitAsync(cancellationToken);
    }

    private async Task<User> LockUsersAsync(
        Guid actorId,
        Guid targetId,
        CancellationToken cancellationToken)
    {

        var users = await _context.Users
            .FromSqlInterpolated($"""
                SELECT u.*
                FROM public.users u
                WHERE u.id = {actorId}
                    OR u.id = {targetId}
                ORDER BY u.id
                FOR UPDATE
                """)
            .AsTracking()
            .ToListAsync(cancellationToken);

        var actor = users.SingleOrDefault(
            x => x.Id == actorId
        );

        var adminRole = await _context.Roles
            .AsNoTracking()
            .SingleAsync(
                x => x.Name == RoleNames.Admin,
                cancellationToken
            );

        if (actor is null ||
            !actor.IsActive ||
            actor.RoleId != adminRole.Id)
        {
            throw new ForbiddenException(
                "Administrator permission is required."
            );
        }

        var target = users.SingleOrDefault(
            x => x.Id == targetId
        );

        return target ?? throw new NotFoundException(
            "User was not found."
        );
    }

    private async Task RevokeUserSessionsAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        await _context.Database
            .ExecuteSqlInterpolatedAsync($"""
                UPDATE public.refresh_tokens rt

                SET revoked_at =
                    GREATEST(clock_timestamp(), rt.created_at)

                WHERE rt.user_id = {userId}
                    AND rt.revoked_at IS NULL
                """, cancellationToken);
    }

    private async Task SaveUserChangesAsync(
        CancellationToken cancellationToken)
    {
        try
        {
            await _context.SaveChangesAsync(
                cancellationToken
            );
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation,
                ConstraintName: "IX_users_email"
            })
        {
            throw new ConflictException(
                "A user with this email already exists."
            );
        }
    }
}