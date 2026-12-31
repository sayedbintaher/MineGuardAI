using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using FluentValidation;
using MineGuardAI.Application.DTOs.Equipment;

namespace MineGuardAI.Application.Validators.Equipment
{
    public class EquipmentWriteValidator<T> : AbstractValidator<T> where T: CreateEquipmentRequest
    {
        public EquipmentWriteValidator()
        {
            RuleFor(x => x.CategoryId)
                .NotEmpty()
                .WithMessage("Equipment category is required.");
            
            RuleFor(x => x.AssetCode)
                .NotEmpty()
                .MaximumLength(50);
            
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(150);
            
            RuleFor(x => x.SerialNumber)
                .NotEmpty()
                .MaximumLength(100);
            
            RuleFor(x => x.Manufacturer)
                .NotEmpty()
                .MaximumLength(100);
            
            RuleFor(x => x.Model)
                .NotEmpty()
                .MaximumLength(100);
            
            RuleFor(x => x.PurchaseDate)
                .Must(value => !value.HasValue || value.Value <= 
                    DateOnly.FromDateTime(DateTime.UtcNow))
                .WithMessage("Purchase date cannot be in the future");
            
            RuleFor(x => x.PurchaseCost)
                .Must(value => !value.HasValue || IsValidAmount(value.Value))
                .WithMessage("Purchase cost must be a non-negative " +
                "and fit numeric(12,2).");
            
            RuleFor(x => x.OperatingHours)
                .Cascade(CascadeMode.Stop)
                .NotNull()
                .WithMessage("Operating hours are required.")
                .Must(value => value.HasValue && IsValidAmount(value.Value))
                .WithMessage("Operating hours must be non-negative "+
                "and fit numeric(12,2)");
        }

        private static bool IsValidAmount(decimal value)
        {
            return value >= 0 && value <= 9_999_999_999.99m && 
                decimal.Round(value, 2) == value;
        }
        
    }

    public class CreateEquipmentRequestValidator : EquipmentWriteValidator<CreateEquipmentRequest>
    {
        
    }
    public class UpdateEquipmentRequestValidator : EquipmentWriteValidator<UpdateEquipmentRequest>
    {
        
    }

}