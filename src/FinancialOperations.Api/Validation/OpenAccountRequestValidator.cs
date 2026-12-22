using FinancialOperations.Api.Controllers;
using FluentValidation;

namespace FinancialOperations.Api.Validation;

public sealed class OpenAccountRequestValidator : AbstractValidator<OpenAccountRequest>
{
    public OpenAccountRequestValidator()
    {
        RuleFor(request => request.CustomerId).NotEmpty();
        RuleFor(request => request.Currency).IsInEnum();
    }
}