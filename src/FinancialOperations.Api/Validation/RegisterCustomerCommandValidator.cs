using FinancialOperations.Application.Customers;
using FluentValidation;

namespace FinancialOperations.Api.Validation;

public sealed class RegisterCustomerCommandValidator : AbstractValidator<RegisterCustomerCommand>
{
    public RegisterCustomerCommandValidator()
    {
        RuleFor(command => command.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(command => command.Document)
            .NotEmpty()
            .Length(11)
            .Matches("^[0-9]{11}$");

        RuleFor(command => command.Email)
            .NotEmpty()
            .EmailAddress();
    }
}