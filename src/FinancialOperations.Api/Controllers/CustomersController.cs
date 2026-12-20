using FinancialOperations.Application.Customers;
using Microsoft.AspNetCore.Mvc;

namespace FinancialOperations.Api.Controllers;

[ApiController]
[Route("api/customers")]
public sealed class CustomersController : ControllerBase
{
    private readonly RegisterCustomer _registerCustomer;

    public CustomersController(RegisterCustomer registerCustomer)
    {
        _registerCustomer = registerCustomer;
    }

    [HttpPost]
    public async Task<ActionResult<CustomerRegistered>> Register(
        RegisterCustomerCommand command,
        CancellationToken cancellationToken)
    {
        var result = await _registerCustomer.ExecuteAsync(command, cancellationToken);
        return Created($"/api/customers/{result.Id}", result);
    }
}