using MineGuardAI.Application.Common;
using MineGuardAI.Application.DTOs.Equipment;

namespace MineGuardAI.Application.Interfaces.Services;

public interface IEquipmentService
{
    Task<PagedResult<EquipmentListItemResponse>>
        GetPagedAsync(
            EquipmentFilterRequest request,
            CancellationToken cancellationToken = default);

    Task<EquipmentResponse> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<EquipmentResponse> CreateAsync(
        CreateEquipmentRequest request,
        Guid actorId,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        Guid id,
        UpdateEquipmentRequest request,
        Guid actorId,
        CancellationToken cancellationToken = default);

    Task UpdateStatusAsync(
        Guid id,
        UpdateEquipmentStatusRequest request,
        Guid actorId,
        CancellationToken cancellationToken = default);

    Task<EquipmentSpecificationResponse>
        GetSpecificationAsync(
            Guid equipmentId,
            CancellationToken cancellationToken = default);

    Task UpsertSpecificationAsync(
        Guid equipmentId,
        UpsertEquipmentSpecificationRequest request,
        Guid actorId,
        CancellationToken cancellationToken = default);
}