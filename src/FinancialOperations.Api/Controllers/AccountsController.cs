using FinancialOperations.Application.Accounts;
using FinancialOperations.Domain.Shared;
using Microsoft.AspNetCore.Mvc;

namespace FinancialOperations.Api.Controllers;

public sealed record OpenAccountRequest(Guid CustomerId, Currency Currency);

[ApiController]
[Route("api/accounts")]
public sealed class AccountsController : ControllerBase
{
    private readonly OpenAccount _openAccount;

    public AccountsController(OpenAccount openAccount)
    {
        _openAccount = openAccount;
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
}