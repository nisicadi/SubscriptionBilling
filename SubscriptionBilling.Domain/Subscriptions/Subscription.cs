using SubscriptionBilling.Domain.Common;
using SubscriptionBilling.Domain.Subscriptions.Events;
using SubscriptionBilling.Domain.ValueObjects;

namespace SubscriptionBilling.Domain.Subscriptions;

public sealed class Subscription : AggregateRoot
{
    public Guid CustomerId { get; private set; }
    public Guid PlanId { get; private set; }
    public Money Price { get; private set; } = null!;
    public BillingCycle BillingCycle { get; private set; }
    public SubscriptionStatus Status { get; private set; }
    public DateTime? StartedAt { get; private set; }
    public DateTime? CancelledAt { get; private set; }
    public DateTime NextBillingDate { get; private set; }

    private Subscription() { } // EF Core

    private Subscription(Guid id, Guid customerId, Guid planId, Money price, BillingCycle cycle) : base(id)
    {
        CustomerId = customerId;
        PlanId = planId;
        Price = price;
        BillingCycle = cycle;
        Status = SubscriptionStatus.Pending;
    }

    public static Subscription Create(Guid customerId, Guid planId, Money price, BillingCycle cycle)
    {
        if (customerId == Guid.Empty)
            throw new DomainException("CustomerId is required.");

        return new Subscription(Guid.NewGuid(), customerId, planId, price, cycle);
    }

    public void Activate()
    {
        if (Status == SubscriptionStatus.Active)
            throw new DomainException("Subscription is already active.");
        if (Status == SubscriptionStatus.Cancelled)
            throw new DomainException("Cannot activate a cancelled subscription.");

        Status = SubscriptionStatus.Active;
        StartedAt = DateTime.UtcNow;
        NextBillingDate = BillingCycle == BillingCycle.Monthly
            ? DateTime.UtcNow.AddMonths(1)
            : DateTime.UtcNow.AddYears(1);

        AddDomainEvent(new SubscriptionActivated(Id, CustomerId, StartedAt.Value));
    }

    public void Cancel()
    {
        if (Status == SubscriptionStatus.Cancelled)
            throw new DomainException("Subscription is already cancelled.");

        Status = SubscriptionStatus.Cancelled;
        CancelledAt = DateTime.UtcNow;

        AddDomainEvent(new SubscriptionCancelled(Id, CustomerId, CancelledAt.Value));
    }

    public void AdvanceBillingDate()
    {
        NextBillingDate = BillingCycle == BillingCycle.Monthly
            ? NextBillingDate.AddMonths(1)
            : NextBillingDate.AddYears(1);
    }
}
