// ValueObjects/PropertyImageId.cs
namespace million_property_domain.ValueObjects;
public readonly record struct PropertyImageId(Guid Value)
{
    public static PropertyImageId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}
