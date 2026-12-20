using FinancialOperations.Application.Accounts;
using FinancialOperations.Domain.Shared;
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

    public TransfersController(TransferBetweenAccounts transferBetweenAccounts)
    {
        _transferBetweenAccounts = transferBetweenAccounts;
    }

    [HttpPost]
    public async Task<ActionResult<TransferCompleted>> Transfer(
        TransferRequest request,
        CancellationToken cancellationToken)
    {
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