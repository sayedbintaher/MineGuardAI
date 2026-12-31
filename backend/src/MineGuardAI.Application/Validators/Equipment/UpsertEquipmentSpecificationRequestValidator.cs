using FluentValidation;
using MineGuardAI.Application.DTOs.Equipment;

namespace MineGuardAI.Application.Validators.Equipment;

public class UpsertEquipmentSpecificationRequestValidator
    : AbstractValidator<UpsertEquipmentSpecificationRequest>
{
    public UpsertEquipmentSpecificationRequestValidator()
    {
        RuleFor(x => x.EngineType)
            .MaximumLength(100);

        RuleFor(x => x.PowerRating)
            .Must(value => IsValidPositiveMeasurement(value))
            .WithMessage(
                "Power rating must be positive " +
                "and fit numeric(12,2).");

        RuleFor(x => x.Weight)
            .Must(value => IsValidPositiveMeasurement(value))
            .WithMessage(
                "Weight must be positive " +
                "and fit numeric(12,2).");

        RuleFor(x => x.FuelType)
            .Must(value =>
                !value.HasValue
                || Enum.IsDefined(value.Value))
            .WithMessage("Invalid fuel type.");

        RuleFor(x => x.MaxOperatingTemperature)
            .Must(value =>
                !value.HasValue
                || (value.Value >= -99_999.99m
                    && value.Value <= 99_999.99m
                    && decimal.Round(
                        value.Value, 2) == value.Value))
            .WithMessage(
                "Temperature must fit numeric(7,2).");

        RuleFor(x => x.AdditionalNotes)
            .MaximumLength(2000);
    }

    private static bool IsValidPositiveMeasurement(
        decimal? value)
    {
        return !value.HasValue
            || (value.Value > 0
                && value.Value <= 9_999_999_999.99m
                && decimal.Round(
                    value.Value, 2) == value.Value);
    }
}