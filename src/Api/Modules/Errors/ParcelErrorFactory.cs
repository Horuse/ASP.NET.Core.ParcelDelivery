using Application.Parcels.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class ParcelErrorFactory
{
    public static ObjectResult ToObjectResult(this ParcelException error)
    {
        return new ObjectResult(error.Message)
        {
            StatusCode = error switch
            {
                ParcelAlreadyExistsException => StatusCodes.Status409Conflict,
                ParcelNotFoundException or ParcelBranchesNotFoundException => StatusCodes.Status404NotFound,
                ParcelUnhandledException => StatusCodes.Status500InternalServerError,
                _ => throw new NotImplementedException("Parcel error handler is not implemented.")
            }
        };
    }
}
