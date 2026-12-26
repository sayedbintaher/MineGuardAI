using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace MineGuardAI.API.Filters
{
    public class ValidationFilter : IAsyncActionFilter
    {
        private readonly ProblemDetailsFactory _problemDetailsFactory;

        public ValidationFilter(ProblemDetailsFactory problemDetailsFactory)
        {
            _problemDetailsFactory = problemDetailsFactory;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var validationFailures = new List<ValidationFailure>();

            var serviceProvider = context.HttpContext.RequestServices;

            var cancellationToken = context.HttpContext.RequestAborted;

            foreach (var argument in context.ActionArguments.Values)
            {
                if (argument is null)
                {
                    continue;
                }
                var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());

                var validators = serviceProvider
    .GetServices(validatorType)
    .OfType<IValidator>()
    .ToList();

                Console.WriteLine($"Argument type: {argument.GetType().FullName}");
                Console.WriteLine($"Validator type: {validatorType.FullName}");
                Console.WriteLine($"Validators found: {validators.Count}");

                foreach (var validator in validators)
                {
                    var validationContext = new ValidationContext<object>(argument);

                    var result = await validator.ValidateAsync(validationContext, cancellationToken);

                    Console.WriteLine($"Validation successful: {result.IsValid}");
                    Console.WriteLine($"Validation errors: {result.Errors.Count}");

                    if (!result.IsValid)
                    {
                        validationFailures.AddRange(result.Errors);
                    }
                }
            }

            if (validationFailures.Count > 0)
            {
                foreach (var failure in validationFailures)
                {
                    context.ModelState.AddModelError(failure.PropertyName, failure.ErrorMessage);
                }

                var problemDetails = _problemDetailsFactory.CreateValidationProblemDetails(
                                        context.HttpContext,
                                        context.ModelState,
                                        statusCode: StatusCodes.Status400BadRequest,
                                        title: "One or more validation errors occured.",
                                        instance: context.HttpContext.Request.Path.Value);

                problemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;

                context.Result = new BadRequestObjectResult(problemDetails)
                {
                    ContentTypes =
                    {
                        "application/problem+json"
                    }
                };
                return;
            }
            await next();
        }
    }
}