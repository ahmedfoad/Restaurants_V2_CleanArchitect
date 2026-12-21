using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Restaurants.Application.Common;

namespace Restaurants.API.Filters;


public sealed class FluentValidationFilter(IServiceProvider services) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var failures = new List<ValidationFailure>();

        foreach (var arg in context.ActionArguments.Values)
        {
            if (arg is null) continue;

            var argumentType = arg.GetType();
            var validatorType = typeof(IValidator<>).MakeGenericType(argumentType);
            var validators = services.GetServices(validatorType).OfType<IValidator>().ToList();

            var validationContext = new ValidationContext<object>(arg);
            foreach (var validator in validators)
            {
                var result = await validator.ValidateAsync(
                    validationContext,
                    context.HttpContext.RequestAborted);

                failures.AddRange(result.Errors);
            }
        }

        if (failures.Count > 0)
        {
            var errors = failures
                .GroupBy(failure => failure.PropertyName)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(failure => failure.ErrorMessage).Distinct().ToArray());

            context.Result = new BadRequestObjectResult(
                new ValidationProblemDetails(errors)
                {
                    Status = StatusCodes.Status400BadRequest
                });

            return;
        }

        await next();
    }
}