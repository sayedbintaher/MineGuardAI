using MineGuardAI.Application.Common;
using MineGuardAI.Application.DTOs.Equipment;
using MineGuardAI.Domain.Entities;
using MineGuardAI.Domain.Enums;

namespace MineGuardAI.Application.Interfaces.Repositories;

public interface IEquipmentRepository
{
    Task<PagedResult<EquipmentListItemResponse>>
        GetPagedAsync(
            EquipmentFilterRequest request,
            CancellationToken cancellationToken = default);

    Task<Equipment?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task CreateAsync(
        Equipment equipment,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        Equipment equipment,
        Guid actorId,
        CancellationToken cancellationToken = default);

    Task UpdateStatusAsync(
        Guid id,
        EquipmentStatus status,
        Guid actorId,
        CancellationToken cancellationToken = default);

    Task<EquipmentSpecification?> GetSpecificationAsync(
        Guid equipmentId,
        CancellationToken cancellationToken = default);

    Task UpsertSpecificationAsync(
        EquipmentSpecification specification,
        Guid actorId,
        CancellationToken cancellationToken = default);
}