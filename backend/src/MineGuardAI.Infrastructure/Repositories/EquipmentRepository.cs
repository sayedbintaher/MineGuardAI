using System.Data;
using Dapper;
using Microsoft.EntityFrameworkCore;
using MineGuardAI.Application.Common;
using MineGuardAI.Application.DTOs.Equipment;
using MineGuardAI.Application.Exceptions;
using MineGuardAI.Application.Interfaces.Repositories;
using MineGuardAI.Domain.Entities;
using MineGuardAI.Domain.Enums;
using MineGuardAI.Infrastructure.Database;
using Npgsql;

namespace MineGuardAI.Infrastructure.Repositories;

public class EquipmentRepository : IEquipmentRepository
{
    private readonly MineGuardDbContext _context;

    private readonly NpgsqlDataSource _dataSource;

    public EquipmentRepository(
        MineGuardDbContext context,
        NpgsqlDataSource dataSource)
    {
        _context = context;
        _dataSource = dataSource;
    }

    // --------------------------------------------------
    // Paginated equipment listing
    // --------------------------------------------------

    public async Task<PagedResult<EquipmentListItemResponse>>
        GetPagedAsync(
            EquipmentFilterRequest request,
            CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT COUNT(*)
            FROM public.equipment e
            INNER JOIN public.equipment_categories c
                ON c.id = e.category_id
            WHERE
            (
                CAST(@Search AS TEXT) IS NULL

                OR strpos(
                    lower(concat_ws(
                        ' ',
                        e.name,
                        e.asset_code,
                        e.serial_number,
                        e.manufacturer,
                        e.model,
                        c.name
                    )),
                    lower(CAST(@Search AS TEXT))
                ) > 0
            )
            AND
            (
                CAST(@CategoryId AS UUID) IS NULL
                OR e.category_id = @CategoryId
            )
            AND
            (
                CAST(@Status AS INTEGER) IS NULL
                OR e.status = @Status
            );

            SELECT *
            FROM public.fn_get_equipment_paged(
                CAST(@Search AS TEXT),
                CAST(@CategoryId AS UUID),
                CAST(@Status AS INTEGER),
                CAST(@SortBy AS TEXT),
                CAST(@SortDirection AS TEXT),
                @PageSize,
                @Offset
            );
            """;

        var parameters = new
        {
            Search = string.IsNullOrWhiteSpace(
                request.Search)
                    ? null
                    : request.Search.Trim(),

            request.CategoryId,

            Status = request.Status.HasValue
                ? (int?)request.Status.Value
                : null,

            request.SortBy,

            request.SortDirection,

            request.PageSize,

            Offset =
                ((long)request.PageNumber - 1)
                * request.PageSize
        };

        await using var connection =
            await _dataSource.OpenConnectionAsync(
                cancellationToken);

        await using var transaction =
            await connection.BeginTransactionAsync(
                IsolationLevel.RepeatableRead,
                cancellationToken);

        long totalCount;

        List<EquipmentListItemResponse> items;

        using (var reader =
            await connection.QueryMultipleAsync(
                new CommandDefinition(
                    sql,
                    parameters,
                    transaction,
                    cancellationToken:
                        cancellationToken)))
        {
            totalCount =
                await reader.ReadSingleAsync<long>();

            items = (
                await reader
                    .ReadAsync<EquipmentListItemResponse>())
                .ToList();
        }

        await transaction.CommitAsync(
            cancellationToken);

        return new PagedResult<EquipmentListItemResponse>(
            items,
            request.PageNumber,
            request.PageSize,
            totalCount);
    }

    // --------------------------------------------------
    // Equipment details
    // --------------------------------------------------

    public async Task<Equipment?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Equipment
            .AsNoTracking()
            .Include(x => x.Category)
            .Include(x => x.Specification)
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);
    }

    // --------------------------------------------------
    // Create equipment
    // --------------------------------------------------

    public async Task CreateAsync(
        Equipment equipment,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        await EnsureActiveCategoryAsync(
            equipment.CategoryId,
            cancellationToken);

        _context.Equipment.Add(equipment);

        await SaveEquipmentChangesAsync(
            cancellationToken);

        await transaction.CommitAsync(
            cancellationToken);
    }

    // --------------------------------------------------
    // Update equipment
    // --------------------------------------------------

    public async Task UpdateAsync(
        Equipment equipment,
        Guid actorId,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        var existing = await GetLockedEquipmentAsync(
            equipment.Id,
            cancellationToken);

        EnsureNotRetired(existing);

        if (existing.CategoryId != equipment.CategoryId)
        {
            await EnsureActiveCategoryAsync(
                equipment.CategoryId,
                cancellationToken);
        }

        if (equipment.OperatingHours
            < existing.OperatingHours)
        {
            throw new ConflictException(
                "Operating hours cannot be decreased.");
        }

        existing.CategoryId = equipment.CategoryId;

        existing.AssetCode = equipment.AssetCode;

        existing.Name = equipment.Name;

        existing.SerialNumber = equipment.SerialNumber;

        existing.Manufacturer = equipment.Manufacturer;

        existing.Model = equipment.Model;

        existing.PurchaseDate = equipment.PurchaseDate;

        existing.PurchaseCost = equipment.PurchaseCost;

        existing.OperatingHours = equipment.OperatingHours;

        existing.UpdatedAt = DateTime.UtcNow;

        existing.UpdatedBy = actorId;

        await SaveEquipmentChangesAsync(
            cancellationToken);

        await transaction.CommitAsync(
            cancellationToken);
    }

    // --------------------------------------------------
    // Equipment status transition
    // --------------------------------------------------

    public async Task UpdateStatusAsync(
        Guid id,
        EquipmentStatus status,
        Guid actorId,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync(
                cancellationToken);

        var equipment = await GetLockedEquipmentAsync(
            id,
            cancellationToken);

        // Repeating the same status is an idempotent operation.
        if (equipment.Status == status)
        {
            await transaction.CommitAsync(
                cancellationToken);

            return;
        }

        EnsureNotRetired(equipment);

        if (!IsAllowedTransition(
                equipment.Status,
                status))
        {
            throw new ConflictException(
                $"Cannot change equipment status from " +
                $"{equipment.Status} to {status}.");
        }

        if (status == EquipmentStatus.Retired)
        {
            var hasActiveWorkOrders =
                await _context.WorkOrders.AnyAsync(
                    x => x.EquipmentId == id
                         && (x.Status == WorkOrderStatus.Pending
                             || x.Status == WorkOrderStatus.Assigned
                             || x.Status == WorkOrderStatus.InProgress),
                    cancellationToken);

            if (hasActiveWorkOrders)
            {
                throw new ConflictException(
                    "Equipment with active work orders " +
                    "cannot be retired.");
            }
        }

        if (status == EquipmentStatus.Operational)
        {
            var hasActiveCorrectiveWorkOrders =
                await _context.WorkOrders.AnyAsync(
                    x => x.EquipmentId == id

                         && x.Type == WorkOrderType.Corrective

                         && (x.Status == WorkOrderStatus.Pending
                             || x.Status == WorkOrderStatus.Assigned
                             || x.Status == WorkOrderStatus.InProgress),

                    cancellationToken);

            if (hasActiveCorrectiveWorkOrders)
            {
                throw new ConflictException(
                    "Equipment has unresolved corrective " +
                    "maintenance work orders.");
            }
        }

        equipment.Status = status;

        equipment.UpdatedAt = DateTime.UtcNow;

        equipment.UpdatedBy = actorId;

        await SaveEquipmentChangesAsync(
            cancellationToken);

        await transaction.CommitAsync(
            cancellationToken);
    }

    // --------------------------------------------------
    // Retrieve specifications
    // --------------------------------------------------

    public async Task<EquipmentSpecification?>
        GetSpecificationAsync(
            Guid equipmentId,
            CancellationToken cancellationToken = default)
    {
        return await _context.EquipmentSpecifications
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.EquipmentId == equipmentId,
                cancellationToken);
    }

    // --------------------------------------------------
    // Create or update specifications using Dapper
    // --------------------------------------------------

    public async Task UpsertSpecificationAsync(
        EquipmentSpecification specification,
        Guid actorId,
        CancellationToken cancellationToken = default)
    {
        await using var connection =
            await _dataSource.OpenConnectionAsync(
                cancellationToken);

        await using var transaction =
            await connection.BeginTransactionAsync(
                cancellationToken);

        const string lockSql = """
            SELECT e.status
            FROM public.equipment e
            WHERE e.id = @EquipmentId
            FOR UPDATE;
            """;

        var equipmentStatus =
            await connection.QuerySingleOrDefaultAsync<int?>(
                new CommandDefinition(
                    lockSql,
                    new
                    {
                        specification.EquipmentId
                    },
                    transaction,
                    cancellationToken:
                        cancellationToken));

        if (!equipmentStatus.HasValue)
        {
            throw new NotFoundException(
                "Equipment was not found.");
        }

        if (equipmentStatus.Value
            == (int)EquipmentStatus.Retired)
        {
            throw new ConflictException(
                "Specifications of retired equipment " +
                "cannot be modified.");
        }

        const string upsertSql = """
            INSERT INTO public.equipment_specifications
            (
                id,
                equipment_id,
                engine_type,
                power_rating,
                fuel_type,
                weight,
                max_operating_temperature,
                additional_notes
            )
            VALUES
            (
                @Id,
                @EquipmentId,
                @EngineType,
                @PowerRating,
                @FuelType,
                @Weight,
                @MaxOperatingTemperature,
                @AdditionalNotes
            )
            ON CONFLICT (equipment_id)
            DO UPDATE SET
                engine_type = EXCLUDED.engine_type,
                power_rating = EXCLUDED.power_rating,
                fuel_type = EXCLUDED.fuel_type,
                weight = EXCLUDED.weight,
                max_operating_temperature =
                    EXCLUDED.max_operating_temperature,
                additional_notes =
                    EXCLUDED.additional_notes;
            """;

        await connection.ExecuteAsync(
            new CommandDefinition(
                upsertSql,
                new
                {
                    specification.Id,

                    specification.EquipmentId,

                    specification.EngineType,

                    specification.PowerRating,

                    FuelType =
                        specification.FuelType.HasValue
                            ? (int?)specification.FuelType.Value
                            : null,

                    specification.Weight,

                    specification.MaxOperatingTemperature,

                    specification.AdditionalNotes
                },
                transaction,
                cancellationToken:
                    cancellationToken));

        const string updateEquipmentSql = """
            UPDATE public.equipment
            SET
                updated_at = clock_timestamp(),
                updated_by = @ActorId
            WHERE id = @EquipmentId;
            """;

        await connection.ExecuteAsync(
            new CommandDefinition(
                updateEquipmentSql,
                new
                {
                    specification.EquipmentId,

                    ActorId = actorId
                },
                transaction,
                cancellationToken:
                    cancellationToken));

        await transaction.CommitAsync(
            cancellationToken);
    }

    // --------------------------------------------------
    // Private helpers
    // --------------------------------------------------

    private async Task<Equipment> GetLockedEquipmentAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var records = await _context.Equipment
            .FromSqlInterpolated($"""
                SELECT e.*
                FROM public.equipment e
                WHERE e.id = {id}
                FOR UPDATE
                """)
            .AsTracking()
            .ToListAsync(cancellationToken);

        return records.SingleOrDefault()
            ?? throw new NotFoundException(
                "Equipment was not found.");
    }

    private async Task EnsureActiveCategoryAsync(
        Guid categoryId,
        CancellationToken cancellationToken)
    {
        var categories =
            await _context.EquipmentCategories
                .FromSqlInterpolated($"""
                    SELECT c.*
                    FROM public.equipment_categories c
                    WHERE c.id = {categoryId}
                    FOR SHARE
                    """)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

        var category = categories.SingleOrDefault();

        if (category is null)
        {
            throw new NotFoundException(
                "Equipment category was not found.");
        }

        if (!category.IsActive)
        {
            throw new ConflictException(
                "Equipment cannot be assigned " +
                "to an inactive category.");
        }
    }

    private static void EnsureNotRetired(
        Equipment equipment)
    {
        if (equipment.Status == EquipmentStatus.Retired)
        {
            throw new ConflictException(
                "Retired equipment cannot be modified.");
        }
    }

    private static bool IsAllowedTransition(
        EquipmentStatus currentStatus,
        EquipmentStatus newStatus)
    {
        return currentStatus switch
        {
            EquipmentStatus.Operational =>
                newStatus is
                    EquipmentStatus.UnderMaintenance
                    or EquipmentStatus.OutOfService,

            EquipmentStatus.UnderMaintenance =>
                newStatus is
                    EquipmentStatus.Operational
                    or EquipmentStatus.OutOfService
                    or EquipmentStatus.Retired,

            EquipmentStatus.OutOfService =>
                newStatus is
                    EquipmentStatus.Operational
                    or EquipmentStatus.UnderMaintenance
                    or EquipmentStatus.Retired,

            _ => false
        };
    }

    private async Task SaveEquipmentChangesAsync(
        CancellationToken cancellationToken)
    {
        try
        {
            await _context.SaveChangesAsync(
                cancellationToken);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException
                is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation,

                ConstraintName: "IX_equipment_asset_code"
            })
        {
            throw new ConflictException(
                "Equipment with this asset code already exists.");
        }
        catch (DbUpdateException exception)
            when (exception.InnerException
                is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation,

                ConstraintName: "IX_equipment_serial_number"
            })
        {
            throw new ConflictException(
                "Equipment with this serial number already exists.");
        }
    }
}