// Ports/Outgoing/IPropertyRepository.cs
using million_property_domain.Entities;
using million_property_domain.ValueObjects;

namespace million_property_domain.IRepositories;

public interface IPropertyRepository
{
    Task<Property?> GetByIdAsync(PropertyId id, CancellationToken ct = default);
    Task AddAsync(Property property, CancellationToken ct = default);
    Task UpdateAsync(Property property, CancellationToken ct = default);
    Task<IReadOnlyList<Property>> ListByOwnerAsync(OwnerId ownerId, CancellationToken ct = default);
    Task<bool> CodeInternalExistsAsync(string codeInternal, CancellationToken ct = default);
    Task<IReadOnlyList<Property>> SearchAsync(PropertyFilters filters, int? skip = null, int? take = null, CancellationToken ct = default);
}
