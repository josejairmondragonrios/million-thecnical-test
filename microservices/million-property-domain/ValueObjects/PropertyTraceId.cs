// ValueObjects/PropertyTraceId.cs
namespace million_property_domain.ValueObjects;
public readonly record struct PropertyTraceId(Guid Value)
{
    public static PropertyTraceId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}
