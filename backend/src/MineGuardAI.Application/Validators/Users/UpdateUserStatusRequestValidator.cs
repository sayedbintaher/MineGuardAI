using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using MineGuardAI.Application.DTOs.Users;

namespace MineGuardAI.Application.Validators.Users
{
    public class UpdateUserStatusRequestValidator : AbstractValidator<UpdateUserStatusRequest>
    {
        public UpdateUserStatusRequestValidator()
        {
            RuleFor(x => x.IsActive)
                .NotNull()
                .WithMessage("Account status is required.");
        }
        
    }
}