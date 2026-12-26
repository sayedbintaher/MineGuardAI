using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using MineGuardAI.Application.DTOs.Auth;

namespace MineGuardAI.Application.Validators.Auth
{
    public class LoginRequestValidator : AbstractValidator<LoginRequest>
    {
        public LoginRequestValidator()
        {
            RuleFor(x => x.Email)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Email is required.")
                .MaximumLength(254)
                .WithMessage("Email cannot exceed 254 characters.")
                .EmailAddress()
                .WithMessage("A valid email address is required.");
            
            RuleFor(x => x.Password)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("Password is required.")
                .MaximumLength(128)
                .WithMessage("Password cannot exceed 128 characters.");
        }
    }
}