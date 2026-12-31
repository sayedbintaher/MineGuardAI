using FluentValidation;
using MineGuardAI.Application.DTOs.Equipment;

namespace MineGuardAI.Application.Validators.Equipment;

public class EquipmentFilterRequestValidator
    : PaginationRequestValidator<EquipmentFilterRequest>
{
    public EquipmentFilterRequestValidator()
    {
        RuleFor(x => x.Search)
            .MaximumLength(150);

        RuleFor(x => x.CategoryId)
            .Must(value =>
                !value.HasValue
                || value.Value != Guid.Empty)
            .WithMessage("Invalid category ID.");

        RuleFor(x => x.Status)
            .Must(value =>
                !value.HasValue
                || Enum.IsDefined(value.Value))
            .WithMessage("Invalid equipment status.");

        RuleFor(x => x.SortBy)
            .NotEmpty()
            .Must(value => new[]
            {
                "name",
                "assetCode",
                "categoryName",
                "status",
                "operatingHours",
                "createdAt"
            }.Contains(
                value,
                StringComparer.OrdinalIgnoreCase))
            .WithMessage("Invalid sorting column.");

        RuleFor(x => x.SortDirection)
            .NotEmpty()
            .Must(value =>
                string.Equals(
                    value,
                    "asc",
                    StringComparison.OrdinalIgnoreCase)
                || string.Equals(
                    value,
                    "desc",
                    StringComparison.OrdinalIgnoreCase))
            .WithMessage(
                "Sort direction must be asc or desc.");
    }
}