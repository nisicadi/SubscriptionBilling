using MediatR;
using SubscriptionBilling.Application.Common;
using SubscriptionBilling.Application.Repositories;
using SubscriptionBilling.Domain.Customers;

namespace SubscriptionBilling.Application.Customers.CreateCustomer;

public sealed class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, Guid>
{
    private readonly ICustomerRepository _customers;
    private readonly IIdempotencyRepository _idempotency;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCustomerCommandHandler(
        ICustomerRepository customers,
        IIdempotencyRepository idempotency,
        IUnitOfWork unitOfWork)
    {
        _customers = customers;
        _idempotency = idempotency;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateCustomerCommand command, CancellationToken cancellationToken)
    {
        if (command.IdempotencyKey.HasValue)
        {
            var existing = await _idempotency.GetResultAsync(command.IdempotencyKey.Value, cancellationToken);
            if (existing.HasValue)
                return existing.Value;
        }

        var customer = Customer.Create(command.Name, command.Email);
        await _customers.AddAsync(customer, cancellationToken);

        if (command.IdempotencyKey.HasValue)
            await _idempotency.MarkProcessedAsync(command.IdempotencyKey.Value, customer.Id, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return customer.Id;
    }
}
