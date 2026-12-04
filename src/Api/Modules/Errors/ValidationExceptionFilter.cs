using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Api.Modules.Errors;

public class ValidationExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is not ValidationException exception)
            return;

        context.Result = new BadRequestObjectResult(exception.Errors.ToValidationProblemDetails());
        context.ExceptionHandled = true;
    }
}

public static class ValidationProblemDetailsExtensions
{
    public static ValidationProblemDetails ToValidationProblemDetails(this IEnumerable<ValidationFailure> failures)
    {
        var errors = failures
            .GroupBy(x => x.PropertyName)
            .ToDictionary(x => x.Key, x => x.Select(e => e.ErrorMessage).ToArray());

        return new ValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest
        };
    }
}
