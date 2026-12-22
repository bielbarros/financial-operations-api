using FinancialOperations.Application.Accounts;
using FluentValidation;

namespace FinancialOperations.Api.Validation;

public sealed class StatementQueryValidator : AbstractValidator<StatementQuery>
{
    public StatementQueryValidator()
    {
        RuleFor(query => query.AccountId).NotEmpty();
        RuleFor(query => query.Page).GreaterThanOrEqualTo(1);
        RuleFor(query => query.PageSize).InclusiveBetween(1, GetAccountStatement.MaxPageSize);
        RuleFor(query => query.Direction).IsInEnum().When(query => query.Direction is not null);
        RuleFor(query => query)
            .Must(query => query.From is null || query.To is null || query.From <= query.To)
            .WithMessage("From must be earlier than or equal to To.");
    }
}