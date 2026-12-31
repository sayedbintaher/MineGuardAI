using MineGuardAI.Application.Common;
using MineGuardAI.Application.DTOs.Equipment;
using MineGuardAI.Application.Exceptions;
using MineGuardAI.Application.Interfaces.Repositories;
using MineGuardAI.Application.Interfaces.Services;
using MineGuardAI.Domain.Entities;
using MineGuardAI.Domain.Enums;

namespace MineGuardAI.Application.Services;

public class EquipmentService : IEquipmentService
{
    private readonly IEquipmentRepository
        _equipmentRepository;

    private readonly ICategoryRepository
        _categoryRepository;

    public EquipmentService(
        IEquipmentRepository equipmentRepository,
        ICategoryRepository categoryRepository)
    {
        _equipmentRepository = equipmentRepository;

        _categoryRepository = categoryRepository;
    }

    public async Task<PagedResult<EquipmentListItemResponse>>
        GetPagedAsync(
            EquipmentFilterRequest request,
            CancellationToken cancellationToken = default)
    {
        return await _equipmentRepository.GetPagedAsync(
            request,
            cancellationToken);
    }

    public async Task<EquipmentResponse> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var equipment =
            await _equipmentRepository.GetByIdAsync(
                id,
                cancellationToken);

        if (equipment is null)
        {
            throw new NotFoundException(
                "Equipment was not found.");
        }

        return MapEquipment(equipment);
    }

    public async Task<EquipmentResponse> CreateAsync(
        CreateEquipmentRequest request,
        Guid actorId,
        CancellationToken cancellationToken = default)
    {
        await ValidateCategoryAsync(
            request.CategoryId,
            requireActive: true,
            cancellationToken: cancellationToken);

        var equipment = MapRequest(request);

        equipment.Status = EquipmentStatus.Operational;

        equipment.CreatedAt = DateTime.UtcNow;

        equipment.CreatedBy = actorId;

        await _equipmentRepository.CreateAsync(
            equipment,
            cancellationToken);

        return await GetByIdAsync(
            equipment.Id,
            cancellationToken);
    }

    public async Task UpdateAsync(
        Guid id,
        UpdateEquipmentRequest request,
        Guid actorId,
        CancellationToken cancellationToken = default)
    {
        await ValidateCategoryAsync(
            request.CategoryId,
            requireActive: false,
            cancellationToken: cancellationToken);

        var equipment = MapRequest(request);

        equipment.Id = id;

        await _equipmentRepository.UpdateAsync(
            equipment,
            actorId,
            cancellationToken);
    }

    public async Task UpdateStatusAsync(
        Guid id,
        UpdateEquipmentStatusRequest request,
        Guid actorId,
        CancellationToken cancellationToken = default)
    {
        await _equipmentRepository.UpdateStatusAsync(
            id,
            request.Status!.Value,
            actorId,
            cancellationToken);
    }

    public async Task<EquipmentSpecificationResponse>
        GetSpecificationAsync(
            Guid equipmentId,
            CancellationToken cancellationToken = default)
    {
        var specification =
            await _equipmentRepository.GetSpecificationAsync(
                equipmentId,
                cancellationToken);

        if (specification is null)
        {
            var equipment =
                await _equipmentRepository.GetByIdAsync(
                    equipmentId,
                    cancellationToken);

            if (equipment is null)
            {
                throw new NotFoundException(
                    "Equipment was not found.");
            }

            throw new NotFoundException(
                "Equipment specifications have not been created.");
        }

        return MapSpecification(specification);
    }

    public async Task UpsertSpecificationAsync(
        Guid equipmentId,
        UpsertEquipmentSpecificationRequest request,
        Guid actorId,
        CancellationToken cancellationToken = default)
    {
        var specification = new EquipmentSpecification
        {
            EquipmentId = equipmentId,

            EngineType =
                NormalizeOptionalString(
                    request.EngineType),

            PowerRating = request.PowerRating,

            FuelType = request.FuelType,

            Weight = request.Weight,

            MaxOperatingTemperature =
                request.MaxOperatingTemperature,

            AdditionalNotes =
                NormalizeOptionalString(
                    request.AdditionalNotes)
        };

        await _equipmentRepository.UpsertSpecificationAsync(
            specification,
            actorId,
            cancellationToken);
    }

    // --------------------------------------------------
    // Private helpers
    // --------------------------------------------------

    private async Task ValidateCategoryAsync(
        Guid categoryId,
        bool requireActive,
        CancellationToken cancellationToken)
    {
        var category =
            await _categoryRepository.GetByIdAsync(
                categoryId,
                cancellationToken);

        if (category is null)
        {
            throw new NotFoundException(
                "Equipment category was not found.");
        }

        if (requireActive && !category.IsActive)
        {
            throw new ConflictException(
                "Equipment cannot be assigned " +
                "to an inactive category.");
        }
    }

    private static Equipment MapRequest(
        CreateEquipmentRequest request)
    {
        return new Equipment
        {
            CategoryId = request.CategoryId,

            AssetCode = request.AssetCode.Trim(),

            Name = request.Name.Trim(),

            SerialNumber = request.SerialNumber.Trim(),

            Manufacturer = request.Manufacturer.Trim(),

            Model = request.Model.Trim(),

            PurchaseDate = request.PurchaseDate,

            PurchaseCost = request.PurchaseCost,

            OperatingHours = request.OperatingHours!.Value
        };
    }

    private static EquipmentResponse MapEquipment(
        Equipment equipment)
    {
        return new EquipmentResponse
        {
            Id = equipment.Id,

            CategoryId = equipment.CategoryId,

            CategoryName = equipment.Category.Name,

            AssetCode = equipment.AssetCode,

            Name = equipment.Name,

            SerialNumber = equipment.SerialNumber,

            Manufacturer = equipment.Manufacturer,

            Model = equipment.Model,

            Status = equipment.Status,

            PurchaseDate = equipment.PurchaseDate,

            PurchaseCost = equipment.PurchaseCost,

            OperatingHours = equipment.OperatingHours,

            HasSpecification =
                equipment.Specification is not null,

            CreatedAt = equipment.CreatedAt,

            CreatedBy = equipment.CreatedBy,

            UpdatedAt = equipment.UpdatedAt,

            UpdatedBy = equipment.UpdatedBy
        };
    }

    private static EquipmentSpecificationResponse
        MapSpecification(
            EquipmentSpecification specification)
    {
        return new EquipmentSpecificationResponse
        {
            Id = specification.Id,

            EquipmentId = specification.EquipmentId,

            EngineType = specification.EngineType,

            PowerRating = specification.PowerRating,

            FuelType = specification.FuelType,

            Weight = specification.Weight,

            MaxOperatingTemperature =
                specification.MaxOperatingTemperature,

            AdditionalNotes =
                specification.AdditionalNotes
        };
    }

    private static string? NormalizeOptionalString(
        string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}