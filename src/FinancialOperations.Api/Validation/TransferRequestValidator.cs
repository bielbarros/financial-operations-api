using FinancialOperations.Api.Controllers;
using FinancialOperations.Domain.Ledger;
using FluentValidation;

namespace FinancialOperations.Api.Validation;

public sealed class TransferRequestValidator : AbstractValidator<TransferRequest>
{
    public TransferRequestValidator()
    {
        RuleFor(request => request.SourceAccountId).NotEmpty();
        RuleFor(request => request.DestinationAccountId).NotEmpty();

        RuleFor(request => request.Amount)
            .GreaterThan(0)
            .Must(amount => decimal.Round(amount, 2) == amount)
            .WithMessage("Amount must have at most 2 decimal places.");

        RuleFor(request => request.Currency).IsInEnum();

        RuleFor(request => request.Description)
            .NotEmpty()
            .MaximumLength(LedgerEntry.DescriptionMaxLength);
    }
}