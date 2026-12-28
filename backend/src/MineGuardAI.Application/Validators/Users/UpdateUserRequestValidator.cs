using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using MineGuardAI.Application.DTOs.Users;
using MineGuardAI.Domain.Common;

namespace MineGuardAI.Application.Validators.Users
{
    public class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
    {
        public UpdateUserRequestValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty()
                .MaximumLength(150);
            
            RuleFor(x => x.Email)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .MaximumLength(254)
                .EmailAddress();
            
            RuleFor(x => x.Role)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .Must(role => role is RoleNames.Admin 
                                or RoleNames.Supervisor 
                                or RoleNames.Technician)
                .WithMessage("Role must be Admin, Supervisor or Technician");
        }
        
    }
}