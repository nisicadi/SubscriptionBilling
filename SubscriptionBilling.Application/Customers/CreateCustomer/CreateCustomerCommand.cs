using MediatR;

namespace SubscriptionBilling.Application.Customers.CreateCustomer;

public sealed record CreateCustomerCommand(
    string Name,
    string Email,
    Guid? IdempotencyKey = null) : IRequest<Guid>;
