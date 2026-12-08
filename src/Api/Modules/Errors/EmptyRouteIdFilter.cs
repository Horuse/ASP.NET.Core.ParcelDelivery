using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Api.Modules.Errors;

/// <summary>
/// Rejects Guid.Empty in route parameters with 400, so reads behave the same as commands.
/// </summary>
public class EmptyRouteIdFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context)
    {
        var errors = context.ActionArguments
            .Where(x => context.RouteData.Values.ContainsKey(x.Key) && x.Value is Guid id && id == Guid.Empty)
            .ToDictionary(x => x.Key, _ => new[] { "Id must not be empty." });

        if (errors.Count == 0)
            return;

        context.Result = new BadRequestObjectResult(new ValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest
        });
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
    }
}
