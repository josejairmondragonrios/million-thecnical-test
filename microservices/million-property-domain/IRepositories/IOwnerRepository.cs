// Ports/Outgoing/IOwnerRepository.cs
using million_property_domain.Entities;
using million_property_domain.ValueObjects;

namespace million_property_domain.IRepositories;

public interface IOwnerRepository
{
    Task<Owner?> GetByIdAsync(OwnerId id, CancellationToken ct = default);
    Task AddAsync(Owner owner, CancellationToken ct = default);
    Task UpdateAsync(Owner owner, CancellationToken ct = default);
    Task<bool> ExistsAsync(OwnerId id, CancellationToken ct = default);
}
