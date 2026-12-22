using FinancialOperations.Api.Errors;
using FinancialOperations.Application.Accounts;
using FinancialOperations.Domain.Ledger;
using FinancialOperations.Domain.Shared;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace FinancialOperations.Api.Controllers;

public sealed record OpenAccountRequest(Guid CustomerId, Currency Currency);

public sealed record CreditAccountRequest(decimal Amount, Currency Currency, string Description);

public sealed record DebitAccountRequest(decimal Amount, Currency Currency, string Description);

[ApiController]
[Route("api/accounts")]
public sealed class AccountsController : ControllerBase
{
    private readonly OpenAccount _openAccount;
    private readonly CreditAccount _creditAccount;
    private readonly DebitAccount _debitAccount;
    private readonly GetAccountStatement _getAccountStatement;
    private readonly IValidator<OpenAccountRequest> _openAccountValidator;
    private readonly IValidator<CreditAccountRequest> _creditAccountValidator;
    private readonly IValidator<DebitAccountRequest> _debitAccountValidator;
    private readonly IValidator<StatementQuery> _statementQueryValidator;

    public AccountsController(
        OpenAccount openAccount,
        CreditAccount creditAccount,
        DebitAccount debitAccount,
        GetAccountStatement getAccountStatement,
        IValidator<OpenAccountRequest> openAccountValidator,
        IValidator<CreditAccountRequest> creditAccountValidator,
        IValidator<DebitAccountRequest> debitAccountValidator,
        IValidator<StatementQuery> statementQueryValidator)
    {
        _openAccount = openAccount;
        _creditAccount = creditAccount;
        _debitAccount = debitAccount;
        _getAccountStatement = getAccountStatement;
        _openAccountValidator = openAccountValidator;
        _creditAccountValidator = creditAccountValidator;
        _debitAccountValidator = debitAccountValidator;
        _statementQueryValidator = statementQueryValidator;
    }

    [HttpPost]
    public async Task<ActionResult<AccountOpened>> Open(
        OpenAccountRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await _openAccountValidator.ValidateAsync(request, cancellationToken);

        if (!validation.IsValid)
        {
            return BadRequest(new ApiError(
                StatusCodes.Status400BadRequest,
                validation.Errors[0].ErrorMessage));
        }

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
        var validation = await _creditAccountValidator.ValidateAsync(request, cancellationToken);

        if (!validation.IsValid)
        {
            return BadRequest(new ApiError(
                StatusCodes.Status400BadRequest,
                validation.Errors[0].ErrorMessage));
        }

        var command = new CreditAccountCommand(
            id,
            request.Amount,
            request.Currency,
            DateTimeOffset.UtcNow,
            request.Description);

        var result = await _creditAccount.ExecuteAsync(command, cancellationToken);
        return Ok(result);
    }

    [HttpPost("{id:guid}/debits")]
    public async Task<ActionResult<AccountDebited>> Debit(
        Guid id,
        DebitAccountRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await _debitAccountValidator.ValidateAsync(request, cancellationToken);

        if (!validation.IsValid)
        {
            return BadRequest(new ApiError(
                StatusCodes.Status400BadRequest,
                validation.Errors[0].ErrorMessage));
        }

        var command = new DebitAccountCommand(
            id,
            request.Amount,
            request.Currency,
            DateTimeOffset.UtcNow,
            request.Description);

        var result = await _debitAccount.ExecuteAsync(command, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}/statement")]
    public async Task<ActionResult<AccountStatement>> Statement(
        Guid id,
        CancellationToken cancellationToken,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] DateTimeOffset? from = null,
        [FromQuery] DateTimeOffset? to = null,
        [FromQuery] EntryDirection? direction = null)
    {
        var query = new StatementQuery(id, page, pageSize, from, to, direction);
        var validation = await _statementQueryValidator.ValidateAsync(query, cancellationToken);

        if (!validation.IsValid)
        {
            return BadRequest(new ApiError(
                StatusCodes.Status400BadRequest,
                validation.Errors[0].ErrorMessage));
        }

        var result = await _getAccountStatement.ExecuteAsync(query, cancellationToken);
        return Ok(result);
    }
}