using FluentValidation;
using MineGuardAI.Application.DTOs.Equipment;

namespace MineGuardAI.Application.Validators.Equipment;

public class UpdateEquipmentStatusRequestValidator
    : AbstractValidator<UpdateEquipmentStatusRequest>
{
    public UpdateEquipmentStatusRequestValidator()
    {
        RuleFor(x => x.Status)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("Equipment status is required.")
            .Must(value =>
                value.HasValue
                && Enum.IsDefined(value.Value))
            .WithMessage("Invalid equipment status.");
    }
}