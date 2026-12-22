using FinancialOperations.Application.Accounts;
using FinancialOperations.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FinancialOperations.Api.Errors;

public sealed record ApiError(int Status, string Title);

public sealed class ApiExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var error = Map(exception);

        httpContext.Response.StatusCode = error.Status;
        await httpContext.Response.WriteAsJsonAsync(error, cancellationToken);
        return true;
    }

    private static ApiError Map(Exception exception)
    {
        return exception switch
        {
            CustomerNotFoundException => new ApiError(StatusCodes.Status404NotFound, exception.Message),
            AccountNotFoundException => new ApiError(StatusCodes.Status404NotFound, exception.Message),
            InsufficientBalanceException => new ApiError(StatusCodes.Status422UnprocessableEntity, exception.Message),
            InactiveAccountException => new ApiError(StatusCodes.Status422UnprocessableEntity, exception.Message),
            InactiveCustomerException => new ApiError(StatusCodes.Status422UnprocessableEntity, exception.Message),
            SameAccountTransferException => new ApiError(StatusCodes.Status422UnprocessableEntity, exception.Message),
            DomainException => new ApiError(StatusCodes.Status422UnprocessableEntity, exception.Message),
            ArgumentException => new ApiError(StatusCodes.Status400BadRequest, exception.Message),
            DbUpdateException dbUpdate when IsUniqueViolation(dbUpdate) =>
                new ApiError(StatusCodes.Status409Conflict, "A unique value is already in use."),
            _ => new ApiError(StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
        };
    }

    private static bool IsUniqueViolation(DbUpdateException exception)
    {
        return exception.InnerException is SqlException sql && (sql.Number == 2601 || sql.Number == 2627);
    }
}