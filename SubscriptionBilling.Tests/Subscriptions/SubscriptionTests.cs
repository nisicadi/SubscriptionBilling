using FluentAssertions;
using SubscriptionBilling.Domain.Common;
using SubscriptionBilling.Domain.Subscriptions;
using SubscriptionBilling.Domain.Subscriptions.Events;
using SubscriptionBilling.Domain.ValueObjects;

namespace SubscriptionBilling.Tests.Subscriptions;

public sealed class SubscriptionTests
{
    private static Subscription CreateSubscription() =>
        Subscription.Create(Guid.NewGuid(), Guid.NewGuid(), new Money(9.99m, "USD"), BillingCycle.Monthly);

    [Fact]
    public void Activate_ShouldSetStatusToActive()
    {
        var sub = CreateSubscription();
        sub.Activate();
        sub.Status.Should().Be(SubscriptionStatus.Active);
    }

    [Fact]
    public void Activate_ShouldSetStartedAt()
    {
        var sub = CreateSubscription();
        sub.Activate();
        sub.StartedAt.Should().NotBeNull();
    }

    [Fact]
    public void Activate_ShouldSetNextBillingDate()
    {
        var sub = CreateSubscription();
        sub.Activate();
        sub.NextBillingDate.Should().BeAfter(DateTime.UtcNow);
    }

    [Fact]
    public void Activate_ShouldRaiseSubscriptionActivatedEvent()
    {
        var sub = CreateSubscription();
        sub.Activate();
        sub.DomainEvents.Should().ContainSingle(e => e is SubscriptionActivated);
    }

    [Fact]
    public void Activate_WhenAlreadyActive_ShouldThrowDomainException()
    {
        var sub = CreateSubscription();
        sub.Activate();
        var act = () => sub.Activate();
        act.Should().Throw<DomainException>().WithMessage("*already active*");
    }

    [Fact]
    public void Activate_WhenCancelled_ShouldThrowDomainException()
    {
        var sub = CreateSubscription();
        sub.Activate();
        sub.Cancel();
        var act = () => sub.Activate();
        act.Should().Throw<DomainException>().WithMessage("*cancelled*");
    }

    [Fact]
    public void Cancel_ShouldSetStatusToCancelled()
    {
        var sub = CreateSubscription();
        sub.Activate();
        sub.Cancel();
        sub.Status.Should().Be(SubscriptionStatus.Cancelled);
    }

    [Fact]
    public void Cancel_ShouldSetCancelledAt()
    {
        var sub = CreateSubscription();
        sub.Activate();
        sub.Cancel();
        sub.CancelledAt.Should().NotBeNull();
    }

    [Fact]
    public void Cancel_ShouldRaiseSubscriptionCancelledEvent()
    {
        var sub = CreateSubscription();
        sub.Activate();
        sub.Cancel();
        sub.DomainEvents.Should().Contain(e => e is SubscriptionCancelled);
    }

    [Fact]
    public void Cancel_WhenAlreadyCancelled_ShouldThrowDomainException()
    {
        var sub = CreateSubscription();
        sub.Activate();
        sub.Cancel();
        var act = () => sub.Cancel();
        act.Should().Throw<DomainException>().WithMessage("*already cancelled*");
    }

    [Fact]
    public void AdvanceBillingDate_Monthly_ShouldAddOneMonth()
    {
        var sub = CreateSubscription();
        sub.Activate();
        var before = sub.NextBillingDate;
        sub.AdvanceBillingDate();
        sub.NextBillingDate.Should().BeCloseTo(before.AddMonths(1), TimeSpan.FromSeconds(1));
    }
}
