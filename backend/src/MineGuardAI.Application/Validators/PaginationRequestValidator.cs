using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using MineGuardAI.Application.Common;

namespace MineGuardAI.Application.Validators
{
    public class PaginationRequestValidator<T> : AbstractValidator<T> where 
        T: PaginationRequest
    {
        protected PaginationRequestValidator()
        {
            RuleFor(x => x.PageNumber)
                .InclusiveBetween(1, 1_000_000)
                .WithMessage("Page number must be between 1 and 1000000");
            
            RuleFor(x => x.PageSize)
                .InclusiveBetween(1,100)
                .WithMessage("Page size must be between 1 and 100");
        }   
    }
}