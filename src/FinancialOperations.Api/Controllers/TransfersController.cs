using FinancialOperations.Api.Errors;
using FinancialOperations.Application.Accounts;
using FinancialOperations.Domain.Shared;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace FinancialOperations.Api.Controllers;

public sealed record TransferRequest(
    Guid SourceAccountId,
    Guid DestinationAccountId,
    decimal Amount,
    Currency Currency,
    string Description);

[ApiController]
[Route("api/transfers")]
public sealed class TransfersController : ControllerBase
{
    private readonly TransferBetweenAccounts _transferBetweenAccounts;
    private readonly IValidator<TransferRequest> _validator;

    public TransfersController(
        TransferBetweenAccounts transferBetweenAccounts,
        IValidator<TransferRequest> validator)
    {
        _transferBetweenAccounts = transferBetweenAccounts;
        _validator = validator;
    }

    [HttpPost]
    public async Task<ActionResult<TransferCompleted>> Transfer(
        TransferRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await _validator.ValidateAsync(request, cancellationToken);

        if (!validation.IsValid)
        {
            return BadRequest(new ApiError(
                StatusCodes.Status400BadRequest,
                validation.Errors[0].ErrorMessage));
        }

        var command = new TransferCommand(
            request.SourceAccountId,
            request.DestinationAccountId,
            request.Amount,
            request.Currency,
            DateTimeOffset.UtcNow,
            request.Description);

        var result = await _transferBetweenAccounts.ExecuteAsync(command, cancellationToken);
        return Ok(result);
    }
}