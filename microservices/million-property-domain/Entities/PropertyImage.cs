// Entities/PropertyImage.cs
using million_property_domain.Common;
using million_property_domain.ValueObjects;

namespace million_property_domain.Entities;

public sealed class PropertyImage
{
    public PropertyImageId Id { get; private set; }
    public PropertyId PropertyId { get; private set; }
    public string File { get; private set; } = default!;
    public bool Enabled { get; private set; }

    public PropertyImage(PropertyImageId id, PropertyId propertyId, string file, bool enabled = true)
    {
        if (string.IsNullOrWhiteSpace(file)) throw new DomainException("PropertyImage.File requerido.");
        Id = id;
        PropertyId = propertyId;
        File = file.Trim();
        Enabled = enabled;
    }

    private PropertyImage() { }

    public void SetEnabled(bool enabled) => Enabled = enabled;
}
