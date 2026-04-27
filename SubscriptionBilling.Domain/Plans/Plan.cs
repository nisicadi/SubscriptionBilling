using SubscriptionBilling.Domain.Common;
using SubscriptionBilling.Domain.Subscriptions;
using SubscriptionBilling.Domain.ValueObjects;

namespace SubscriptionBilling.Domain.Plans;

public sealed class Plan : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public Money Price { get; private set; } = null!;
    public BillingCycle BillingCycle { get; private set; }
    public bool IsActive { get; private set; }

    private Plan() { } // EF Core

    private Plan(Guid id, string name, Money price, BillingCycle billingCycle) : base(id)
    {
        Name = name;
        Price = price;
        BillingCycle = billingCycle;
        IsActive = true;
    }

    public static Plan Create(string name, Money price, BillingCycle billingCycle)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Plan name is required.");

        return new Plan(Guid.NewGuid(), name, price, billingCycle);
    }

    public void Deactivate()
    {
        if (!IsActive)
            throw new DomainException("Plan is already inactive.");

        IsActive = false;
    }
}
