using FluentAssertions;
using SubscriptionBilling.Domain.Common;
using SubscriptionBilling.Domain.Customers;
using SubscriptionBilling.Domain.Customers.Events;

namespace SubscriptionBilling.Tests.Customers;

public sealed class CustomerTests
{
    [Fact]
    public void Create_ValidData_ShouldCreateCustomer()
    {
        var customer = Customer.Create("Mark", "mark@email.com");

        customer.Name.Should().Be("Mark");
        customer.Email.Value.Should().Be("mark@email.com");
        customer.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void Create_EmptyName_ShouldThrowDomainException()
    {
        var act = () => Customer.Create("", "mark@email.com");
        act.Should().Throw<DomainException>().WithMessage("*name*");
    }

    [Fact]
    public void Create_InvalidEmail_ShouldThrowDomainException()
    {
        var act = () => Customer.Create("Mark", "invalidemail");
        act.Should().Throw<DomainException>().WithMessage("*email*");
    }

    [Fact]
    public void Create_ShouldRaiseCustomerCreatedEvent()
    {
        var customer = Customer.Create("Mark", "mark@email.com");
        customer.DomainEvents.Should().ContainSingle(e => e is CustomerCreated);
    }
}