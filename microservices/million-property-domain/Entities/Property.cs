// Entities/Property.cs
using million_property_domain.Common;
using million_property_domain.ValueObjects;

namespace million_property_domain.Entities;

/// <summary>
/// Aggregate Root: Property
/// Hijas: PropertyImage, PropertyTrace
/// </summary>
public sealed class Property : IAggregateRoot
{
    public PropertyId Id { get; private set; }
    public string Name { get; private set; } = default!;
    public string Address { get; private set; } = default!;
    public Money Price { get; private set; }
    public string CodeInternal { get; private set; } = default!;
    public int Year { get; private set; }
    public OwnerId OwnerId { get; private set; }

    private readonly List<PropertyImage> _images = new();
    private readonly List<PropertyTrace> _traces = new();
    public IReadOnlyCollection<PropertyImage> Images => _images.AsReadOnly();
    public IReadOnlyCollection<PropertyTrace> Traces => _traces.AsReadOnly();

    public Property(
        PropertyId id,
        string name,
        string address,
        Money price,
        string codeInternal,
        int year,
        OwnerId ownerId)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Property.Name requerido.");
        if (string.IsNullOrWhiteSpace(address)) throw new DomainException("Property.Address requerido.");
        if (string.IsNullOrWhiteSpace(codeInternal)) throw new DomainException("Property.CodeInternal requerido.");
        if (year < 1800 || year > DateTime.UtcNow.Year + 1) throw new DomainException("Property.Year inválido.");

        Id = id;
        Name = name.Trim();
        Address = address.Trim();
        Price = price.EnsureNonNegative();
        CodeInternal = codeInternal.Trim();
        Year = year;
        OwnerId = ownerId;
    }

    private Property() { }

    // Reglas/operaciones de negocio
    public void UpdatePrice(Money newPrice) => Price = newPrice.EnsureNonNegative();

    public PropertyImage AddImage(string file, bool enabled = true)
    {
        var image = new PropertyImage(PropertyImageId.New(), Id, file, enabled);
        _images.Add(image);
        return image;
    }

    public void EnableOnlyImage(PropertyImageId imageId)
    {
        foreach (var img in _images) img.SetEnabled(img.Id.Equals(imageId));
    }

    public PropertyTrace RecordSale(string name, Money value, decimal tax, DateOnly dateSale)
    {
        var trace = new PropertyTrace(PropertyTraceId.New(), Id, dateSale, name, value, tax);
        _traces.Add(trace);
        return trace;
    }

    public void UpdateDetails(string? name, string? address, int? year, OwnerId? newOwnerId, string? codeInternal)
    {
        if (!string.IsNullOrWhiteSpace(name)) Name = name.Trim();
        if (!string.IsNullOrWhiteSpace(address)) Address = address.Trim();
        if (year.HasValue)
        {
            if (year.Value < 1800 || year.Value > DateTime.UtcNow.Year + 1)
                throw new DomainException("Property.Year inválido.");
            Year = year.Value;
        }
        if (newOwnerId is OwnerId oid) OwnerId = oid;
        if (!string.IsNullOrWhiteSpace(codeInternal)) CodeInternal = codeInternal.Trim();
    }
}
