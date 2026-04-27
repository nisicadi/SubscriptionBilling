using SubscriptionBilling.Domain.Common;

namespace SubscriptionBilling.Domain.ValueObjects;

public sealed record Email
{
    public string Value { get; }

    public Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !value.Contains('@'))
            throw new DomainException("Invalid email address.");
        Value = value.ToLowerInvariant();
    }
}
