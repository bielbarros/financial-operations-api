using FinancialOperations.Api.Errors;
using FinancialOperations.Application.Customers;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace FinancialOperations.Api.Controllers;

[ApiController]
[Route("api/customers")]
public sealed class CustomersController : ControllerBase
{
    private readonly RegisterCustomer _registerCustomer;
    private readonly IValidator<RegisterCustomerCommand> _validator;

    public CustomersController(
        RegisterCustomer registerCustomer,
        IValidator<RegisterCustomerCommand> validator)
    {
        _registerCustomer = registerCustomer;
        _validator = validator;
    }

    [HttpPost]
    public async Task<ActionResult<CustomerRegistered>> Register(
        RegisterCustomerCommand command,
        CancellationToken cancellationToken)
    {
        var validation = await _validator.ValidateAsync(command, cancellationToken);

        if (!validation.IsValid)
        {
            return BadRequest(new ApiError(
                StatusCodes.Status400BadRequest,
                validation.Errors[0].ErrorMessage));
        }

        var result = await _registerCustomer.ExecuteAsync(command, cancellationToken);
        return Created($"/api/customers/{result.Id}", result);
    }
}