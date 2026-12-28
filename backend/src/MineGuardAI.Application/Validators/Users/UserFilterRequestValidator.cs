using FluentValidation;
using MineGuardAI.Application.DTOs.Users;
using MineGuardAI.Domain.Common;

namespace MineGuardAI.Application.Validators.Users
{
    public class UserFilterRequestValidator : PaginationRequestValidator<UserFilterRequest>
    {
        public UserFilterRequestValidator()
        {
            RuleFor(x => x.Search)
                .MaximumLength(150);

            RuleFor(x => x.Role)
                .Must(role =>
                    role is RoleNames.Admin
                    or RoleNames.Supervisor or RoleNames.Technician)
                .When(x => !string.IsNullOrWhiteSpace(x.Role))
                .WithMessage("Invalid role filter.");

            RuleFor(x => x.SortBy)
                .NotEmpty()
                .Must(value => new[]
                {
                    "fullName",
                    "email",
                    "role",
                    "createdAt",
                    "isActive"
                }.Contains(value, StringComparer.OrdinalIgnoreCase))
                .WithMessage("Invalid sorting column.");

            RuleFor(x => x.SortDirection)
                .NotEmpty()
                .Must(value =>
                    string.Equals(value, "asc", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(value, "desc", StringComparison.OrdinalIgnoreCase))
                .WithMessage("Sort direction must be asc or desc");
        }

    }
}