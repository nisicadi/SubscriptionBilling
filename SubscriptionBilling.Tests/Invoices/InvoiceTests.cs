using FluentAssertions;
using SubscriptionBilling.Domain.Common;
using SubscriptionBilling.Domain.Invoices;
using SubscriptionBilling.Domain.Invoices.Events;
using SubscriptionBilling.Domain.Subscriptions;
using SubscriptionBilling.Domain.ValueObjects;

namespace SubscriptionBilling.Tests.Invoices;

public sealed class InvoiceTests
{
    private static Subscription CreateActiveSubscription()
    {
        var sub = Subscription.Create(Guid.NewGuid(), Guid.NewGuid(), new Money(9.99m, "USD"), BillingCycle.Monthly);
        sub.Activate();
        return sub;
    }

    [Fact]
    public void GenerateFor_ActiveSubscription_ShouldCreateInvoice()
    {
        var sub = CreateActiveSubscription();
        var invoice = Invoice.GenerateFor(sub);
        invoice.Should().NotBeNull();
        invoice.Status.Should().Be(InvoiceStatus.Pending);
    }

    [Fact]
    public void GenerateFor_ShouldCopyAmountFromSubscription()
    {
        var sub = CreateActiveSubscription();
        var invoice = Invoice.GenerateFor(sub);
        invoice.Amount.Amount.Should().Be(9.99m);
        invoice.Amount.Currency.Should().Be("USD");
    }

    [Fact]
    public void GenerateFor_ShouldRaiseInvoiceGeneratedEvent()
    {
        var sub = CreateActiveSubscription();
        var invoice = Invoice.GenerateFor(sub);
        invoice.DomainEvents.Should().ContainSingle(e => e is InvoiceGenerated);
    }

    [Fact]
    public void GenerateFor_InactiveSubscription_ShouldThrowDomainException()
    {
        var sub = Subscription.Create(Guid.NewGuid(), Guid.NewGuid(), new Money(9.99m, "USD"), BillingCycle.Monthly);
        var act = () => Invoice.GenerateFor(sub);
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Pay_ShouldSetStatusToPaid()
    {
        var invoice = Invoice.GenerateFor(CreateActiveSubscription());
        invoice.Pay();
        invoice.Status.Should().Be(InvoiceStatus.Paid);
    }

    [Fact]
    public void Pay_ShouldSetPaidAt()
    {
        var invoice = Invoice.GenerateFor(CreateActiveSubscription());
        invoice.Pay();
        invoice.PaidAt.Should().NotBeNull();
    }

    [Fact]
    public void Pay_ShouldRaisePaymentReceivedEvent()
    {
        var invoice = Invoice.GenerateFor(CreateActiveSubscription());
        invoice.Pay();
        invoice.DomainEvents.Should().Contain(e => e is PaymentReceived);
    }

    [Fact]
    public void Pay_WhenAlreadyPaid_ShouldThrowDomainException()
    {
        var invoice = Invoice.GenerateFor(CreateActiveSubscription());
        invoice.Pay();
        var act = () => invoice.Pay();
        act.Should().Throw<DomainException>().WithMessage("*already been paid*");
    }
}