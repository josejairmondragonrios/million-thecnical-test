// Entities/PropertyTrace.cs
using million_property_domain.Common;
using million_property_domain.ValueObjects;

namespace million_property_domain.Entities;

public sealed class PropertyTrace
{
    public PropertyTraceId Id { get; private set; }
    public PropertyId PropertyId { get; private set; }
    public DateOnly DateSale { get; private set; }
    public string Name { get; private set; } = default!;
    public Money Value { get; private set; }
    public decimal Tax { get; private set; } // porcentaje o valor absoluto según regla de negocio

    public PropertyTrace(PropertyTraceId id, PropertyId propertyId, DateOnly dateSale, string name, Money value, decimal tax)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("PropertyTrace.Name requerido.");
        if (tax < 0) throw new DomainException("PropertyTrace.Tax no puede ser negativo.");

        Id = id;
        PropertyId = propertyId;
        DateSale = dateSale;
        Name = name.Trim();
        Value = value.EnsureNonNegative();
        Tax = tax;
    }

    private PropertyTrace() { }
}
