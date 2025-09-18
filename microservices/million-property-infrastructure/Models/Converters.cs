using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using million_property_domain.ValueObjects;

namespace million_property_infrastructure.Models;

internal static class ValueObjectConverters
{
    public static readonly ValueConverter<OwnerId, Guid> OwnerIdConverter =
        new(v => v.Value, v => new OwnerId(v));

    public static readonly ValueConverter<PropertyId, Guid> PropertyIdConverter =
        new(v => v.Value, v => new PropertyId(v));

    public static readonly ValueConverter<PropertyImageId, Guid> PropertyImageIdConverter =
        new(v => v.Value, v => new PropertyImageId(v));

    public static readonly ValueConverter<PropertyTraceId, Guid> PropertyTraceIdConverter =
        new(v => v.Value, v => new PropertyTraceId(v));

    // Money <-> decimal (solo Amount). Currency se restaura como "USD".
    public static readonly ValueConverter<Money, decimal> MoneyAmountConverter =
        new(v => v.Amount, v => new Money(v, "USD"));
}
