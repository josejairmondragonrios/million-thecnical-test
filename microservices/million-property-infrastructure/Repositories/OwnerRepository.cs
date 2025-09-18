using Microsoft.EntityFrameworkCore;
using million_property_domain.Entities;
using million_property_domain.IRepositories;
using million_property_domain.ValueObjects;
using million_property_infrastructure.Contexts;

namespace million_property_infrastructure.Repositories;

public sealed class OwnerRepository : IOwnerRepository
{
    private readonly MillionContext _db;
    public OwnerRepository(MillionContext? db = null){
        _db = db ?? new MillionContext();
    }

    public Task<Owner?> GetByIdAsync(OwnerId id, CancellationToken ct = default) =>
        _db.Owners.AsNoTracking().FirstOrDefaultAsync(o => o.Id == id, ct);

    public async Task AddAsync(Owner owner, CancellationToken ct = default)
    {
        await _db.Owners.AddAsync(owner, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Owner owner, CancellationToken ct = default)
    {
        _db.Owners.Update(owner);
        await _db.SaveChangesAsync(ct);
    }

    public Task<bool> ExistsAsync(OwnerId id, CancellationToken ct = default) =>
        _db.Owners.AsNoTracking().AnyAsync(o => o.Id == id, ct);
}
