// Services/PropertyService.cs
using million_property_domain.Entities;
using million_property_domain.IRepositories;
using million_property_domain.ValueObjects;
using million_property_domain.Common;

namespace million_property_domain.Services;

public sealed class PropertyService
{
    private readonly IPropertyRepository _properties;
    private readonly IOwnerRepository _owners;

    public PropertyService(IPropertyRepository propertyRepository, IOwnerRepository ownerRepository)
    {
        _properties = propertyRepository;
        _owners = ownerRepository;
    }

    // Create Property Building
    public async Task<Property> CreateAsync(
        string name,
        string address,
        Money price,
        string codeInternal,
        int year,
        OwnerId ownerId,
        CancellationToken ct = default)
    {
        if (!await _owners.ExistsAsync(ownerId, ct))
            throw new DomainException("Owner no encontrado.");

        if (await _properties.CodeInternalExistsAsync(codeInternal, ct))
            throw new DomainException("CodeInternal ya existe.");

        var property = new Property(
            PropertyId.New(),
            name,
            address,
            price,
            codeInternal,
            year,
            ownerId);

        await _properties.AddAsync(property, ct);
        return property;
    }

    // Add multiple images to property
    public async Task<Property> AddImagesAsync(
        PropertyId propertyId,
        IEnumerable<(string File, bool Enabled)> images,
        CancellationToken ct = default)
    {
        var property = await _properties.GetByIdAsync(propertyId, ct)
            ?? throw new DomainException("Property no encontrada.");

        foreach (var img in images)
        {
            property.AddImage(img.File, img.Enabled);
        }

        await _properties.UpdateAsync(property, ct);
        return property;
    }

    // Change Price
    public async Task<Property> ChangePriceAsync(
        PropertyId propertyId,
        Money newPrice,
        CancellationToken ct = default)
    {
        var property = await _properties.GetByIdAsync(propertyId, ct)
            ?? throw new DomainException("Property no encontrada.");

        property.UpdatePrice(newPrice);
        await _properties.UpdateAsync(property, ct);
        return property;
    }

    // Update property (datos generales y cambios de owner/codeInternal)
    public async Task<Property> UpdateAsync(
        PropertyId propertyId,
        string? name = null,
        string? address = null,
        int? year = null,
        OwnerId? newOwnerId = null,
        string? codeInternal = null,
        CancellationToken ct = default)
    {
        var property = await _properties.GetByIdAsync(propertyId, ct)
            ?? throw new DomainException("Property no encontrada.");

        // Validaciones de negocio
        if (newOwnerId is OwnerId oid && !await _owners.ExistsAsync(oid, ct))
            throw new DomainException("Owner destino no existe.");

        if (!string.IsNullOrWhiteSpace(codeInternal) &&
            !string.Equals(codeInternal, property.CodeInternal, StringComparison.OrdinalIgnoreCase) &&
            await _properties.CodeInternalExistsAsync(codeInternal!, ct))
            throw new DomainException("CodeInternal ya existe.");

        // Mutaciones del agregado
        property.UpdateDetails(
            name: name,
            address: address,
            year: year,
            newOwnerId: newOwnerId,
            codeInternal: codeInternal);

        await _properties.UpdateAsync(property, ct);
        return property;
    }

    // List property with filters
    public Task<IReadOnlyList<Property>> ListAsync(
        PropertyFilters filters,
        int? skip = null,
        int? take = null,
        CancellationToken ct = default)
        => _properties.SearchAsync(filters, skip, take, ct);

}
