// Entities/Owner.cs
using million_property_domain.Common;
using million_property_domain.ValueObjects;

namespace million_property_domain.Entities;

public sealed class Owner : IAggregateRoot
{
    public OwnerId Id { get; private set; }
    public string Name { get; private set; } = default!;
    public string Address { get; private set; } = default!;
    public string? Photo { get; private set; }
    public DateOnly Birthday { get; private set; }

    // ctor principal
    public Owner(OwnerId id, string name, string address, DateOnly birthday, string? photo = null)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Owner.Name requerido.");
        if (string.IsNullOrWhiteSpace(address)) throw new DomainException("Owner.Address requerido.");

        Id = id;
        Name = name.Trim();
        Address = address.Trim();
        Birthday = birthday;
        Photo = photo;
    }

    // para persistencia
    private Owner() { }

    public Owner UpdateProfile(string name, string address, string? photo)
    {
        if (!string.IsNullOrWhiteSpace(name)) Name = name.Trim();
        if (!string.IsNullOrWhiteSpace(address)) Address = address.Trim();
        Photo = photo;
        return this;
    }
}
