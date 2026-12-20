using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Woodshed.Application.Exceptions;
using Woodshed.Application.Models.Response.Common;
using Woodshed.Domain.Exceptions;

namespace Woodshed.API.ExceptionHandlers;

public class ExpectedExceptionHandler(ILogger<ExpectedExceptionHandler> logger) : IExceptionHandler
{
    private static readonly int[] UniqueConstraintErrorNumbers = [2627, 2601];

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (Map(exception) is not var (statusCode, title, message))
        {
            return false;
        }

        logger.LogWarning(exception, "{Title}: {Message}", title, message);

        var problemDetails = new ApiResponse<object>(title, message, []);

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }

    private static (int StatusCode, string Title, string Message)? Map(Exception exception) => exception switch
    {
        BadRequestException => (StatusCodes.Status400BadRequest, "Bad Request", exception.Message),
        UnauthorizedException => (StatusCodes.Status401Unauthorized, "Unauthorized", exception.Message),
        ForbiddenException => (StatusCodes.Status403Forbidden, "Forbidden", exception.Message),
        NotFoundException => (StatusCodes.Status404NotFound, "Resource Not Found", exception.Message),
        DomainForbiddenException => (StatusCodes.Status403Forbidden, "Forbidden", exception.Message),
        DomainNotFoundException => (StatusCodes.Status404NotFound, "Resource Not Found", exception.Message),
        DomainException => (StatusCodes.Status422UnprocessableEntity, "Unprocessable Content", exception.Message),
        DbUpdateConcurrencyException => (StatusCodes.Status409Conflict, "Conflict", "This record was changed or deleted by another request."),
        DbUpdateException { InnerException: SqlException sqlException } when UniqueConstraintErrorNumbers.Contains(sqlException.Number)
            => (StatusCodes.Status409Conflict, "Conflict", "This record already exists."),
        _ => null,
    };
}
