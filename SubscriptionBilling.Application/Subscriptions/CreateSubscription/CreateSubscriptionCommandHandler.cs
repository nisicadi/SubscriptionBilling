using MediatR;
using SubscriptionBilling.Application.Common;
using SubscriptionBilling.Application.Common.Exceptions;
using SubscriptionBilling.Application.Repositories;
using SubscriptionBilling.Domain.Common;
using SubscriptionBilling.Domain.Invoices;
using SubscriptionBilling.Domain.Subscriptions;

namespace SubscriptionBilling.Application.Subscriptions.CreateSubscription;

public sealed class CreateSubscriptionCommandHandler : IRequestHandler<CreateSubscriptionCommand, Guid>
{
    private readonly ICustomerRepository _customers;
    private readonly IPlanRepository _plans;
    private readonly ISubscriptionRepository _subscriptions;
    private readonly IInvoiceRepository _invoices;
    private readonly IIdempotencyRepository _idempotency;
    private readonly IUnitOfWork _unitOfWork;

    public CreateSubscriptionCommandHandler(
        ICustomerRepository customers,
        IPlanRepository plans,
        ISubscriptionRepository subscriptions,
        IInvoiceRepository invoices,
        IIdempotencyRepository idempotency,
        IUnitOfWork unitOfWork)
    {
        _customers = customers;
        _plans = plans;
        _subscriptions = subscriptions;
        _invoices = invoices;
        _idempotency = idempotency;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateSubscriptionCommand command, CancellationToken cancellationToken)
    {
        if (command.IdempotencyKey.HasValue)
        {
            var existing = await _idempotency.GetResultAsync(command.IdempotencyKey.Value, cancellationToken);
            if (existing.HasValue)
                return existing.Value;
        }

        var customer = await _customers.GetByIdAsync(command.CustomerId, cancellationToken)
                       ?? throw new NotFoundException($"Customer {command.CustomerId} not found.");

        var plan = await _plans.GetByIdAsync(command.PlanId, cancellationToken)
                   ?? throw new NotFoundException($"Plan {command.PlanId} not found.");

        if (!plan.IsActive)
            throw new DomainException("Cannot subscribe to an inactive plan.");

        var subscription = Subscription.Create(customer.Id, plan.Id, plan.Price, plan.BillingCycle);
        subscription.Activate();

        var invoice = Invoice.GenerateFor(subscription);

        await _subscriptions.AddAsync(subscription, cancellationToken);
        await _invoices.AddAsync(invoice, cancellationToken);

        if (command.IdempotencyKey.HasValue)
            await _idempotency.MarkProcessedAsync(command.IdempotencyKey.Value, subscription.Id, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return subscription.Id;
    }
}
