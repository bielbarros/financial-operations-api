using FinancialOperations.Api.Errors;
using FinancialOperations.Api.Logging;
using FinancialOperations.Api.Validation;
using FinancialOperations.Application.Accounts;
using FinancialOperations.Application.Customers;
using FinancialOperations.Infrastructure;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddValidatorsFromAssemblyContaining<RegisterCustomerCommandValidator>();

var connectionString = builder.Configuration.GetConnectionString("FinancialOperations");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Connection string 'FinancialOperations' was not found.");
}

builder.Services.AddInfrastructure(connectionString);
builder.Services.AddScoped<RegisterCustomer>();
builder.Services.AddScoped<OpenAccount>();
builder.Services.AddScoped<CreditAccount>();
builder.Services.AddScoped<DebitAccount>();
builder.Services.AddScoped<TransferBetweenAccounts>();
builder.Services.AddScoped<GetAccountStatement>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseMiddleware<RequestLoggingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Financial Operations API");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();