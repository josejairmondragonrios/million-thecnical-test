// ValueObjects/Money.cs
namespace million_property_domain.ValueObjects;

public readonly record struct Money(decimal Amount, string Currency)
{
    public static Money Zero(string currency = "USD") => new(0m, currency);
    public Money EnsureNonNegative()
        => Amount < 0 ? throw new ArgumentOutOfRangeException(nameof(Amount)) : this;
}
