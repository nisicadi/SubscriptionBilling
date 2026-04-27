using SubscriptionBilling.Domain.Plans;
using SubscriptionBilling.Domain.Subscriptions;
using SubscriptionBilling.Domain.ValueObjects;

namespace SubscriptionBilling.Infrastructure.Persistence;

public static class DataSeeder
{
    public static void Seed(AppDbContext context)
    {
        if (context.Plans.Any()) return;

        context.Plans.AddRange(
            Plan.Create("Basic Monthly",  new Money(9.99m,   "USD"), BillingCycle.Monthly),
            Plan.Create("Pro Monthly",    new Money(29.99m,  "USD"), BillingCycle.Monthly),
            Plan.Create("Basic Yearly",   new Money(99.99m,  "USD"), BillingCycle.Yearly),
            Plan.Create("Pro Yearly",     new Money(299.99m, "USD"), BillingCycle.Yearly)
        );

        context.SaveChanges();
    }
}
