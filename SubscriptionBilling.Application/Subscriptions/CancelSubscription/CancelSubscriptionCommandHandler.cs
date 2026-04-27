using MediatR;
using SubscriptionBilling.Application.Common;
using SubscriptionBilling.Application.Common.Exceptions;
using SubscriptionBilling.Application.Repositories;

namespace SubscriptionBilling.Application.Subscriptions.CancelSubscription;

public sealed class CancelSubscriptionCommandHandler : IRequestHandler<CancelSubscriptionCommand>
{
    private readonly ISubscriptionRepository _subscriptions;
    private readonly IUnitOfWork _unitOfWork;

    public CancelSubscriptionCommandHandler(ISubscriptionRepository subscriptions, IUnitOfWork unitOfWork)
    {
        _subscriptions = subscriptions;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(CancelSubscriptionCommand command, CancellationToken cancellationToken)
    {
        var subscription = await _subscriptions.GetByIdAsync(command.SubscriptionId, cancellationToken)
                           ?? throw new NotFoundException($"Subscription {command.SubscriptionId} not found.");

        subscription.Cancel();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
