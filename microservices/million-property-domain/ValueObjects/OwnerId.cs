// ValueObjects/OwnerId.cs
namespace million_property_domain.ValueObjects;
public readonly record struct OwnerId(Guid Value)
{
    public static OwnerId New() => new(Guid.NewGuid());
    public override string ToString() => Value.ToString();
}
