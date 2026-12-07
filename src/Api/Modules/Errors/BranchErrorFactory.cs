using Application.Branches.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class BranchErrorFactory
{
    public static ObjectResult ToObjectResult(this BranchException error)
    {
        return new ObjectResult(error.Message)
        {
            StatusCode = error switch
            {
                BranchAlreadyExistsException or BranchInUseException => StatusCodes.Status409Conflict,
                BranchNotFoundException => StatusCodes.Status404NotFound,
                BranchUnhandledException => StatusCodes.Status500InternalServerError,
                _ => throw new NotImplementedException("Branch error handler is not implemented.")
            }
        };
    }
}
