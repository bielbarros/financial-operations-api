using FinancialOperations.Application.Accounts;
using FinancialOperations.Domain.Shared;
using Microsoft.AspNetCore.Mvc;

namespace FinancialOperations.Api.Controllers;

public sealed record OpenAccountRequest(Guid CustomerId, Currency Currency);

public sealed record CreditAccountRequest(decimal Amount, Currency Currency, string Description);

[ApiController]
[Route("api/accounts")]
public sealed class AccountsController : ControllerBase
{
    private readonly OpenAccount _openAccount;
    private readonly CreditAccount _creditAccount;

    public AccountsController(OpenAccount openAccount, CreditAccount creditAccount)
    {
        _openAccount = openAccount;
        _creditAccount = creditAccount;
    }

    [HttpPost]
    public async Task<ActionResult<AccountOpened>> Open(
        OpenAccountRequest request,
        CancellationToken cancellationToken)
    {
        var command = new OpenAccountCommand(
            request.CustomerId,
            request.Currency,
            DateTimeOffset.UtcNow);

        var result = await _openAccount.ExecuteAsync(command, cancellationToken);
        return Created($"/api/accounts/{result.Id}", result);
    }

    [HttpPost("{id:guid}/credits")]
    public async Task<ActionResult<AccountCredited>> Credit(
        Guid id,
        CreditAccountRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreditAccountCommand(
            id,
            request.Amount,
            request.Currency,
            DateTimeOffset.UtcNow,
            request.Description);

        var result = await _creditAccount.ExecuteAsync(command, cancellationToken);
        return Ok(result);
    }
}