using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using FluentValidation;
using MineGuardAI.Application.DTOs.Categories;

namespace MineGuardAI.Application.Validators.Categories
{
    public class CategoryFilterRequestValidator : AbstractValidator<CategoryFilterRequest>
    {
        public CategoryFilterRequestValidator()
        {
            RuleFor(x => x.Search)
                .MaximumLength(100);
        }
        
    }
}