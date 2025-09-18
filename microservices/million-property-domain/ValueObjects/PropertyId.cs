// ValueObjects/PropertyId.cs
namespace million_property_domain.ValueObjects;
public readonly record struct PropertyId(Guid Value)
{
    public static PropertyId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}
