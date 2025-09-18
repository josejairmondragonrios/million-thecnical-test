using Microsoft.EntityFrameworkCore;
using million_property_domain.Entities;
using million_property_domain.IRepositories;
using million_property_domain.ValueObjects;
using million_property_infrastructure.Contexts;

namespace million_property_infrastructure.Repositories;

public sealed class PropertyRepository : IPropertyRepository
{
    private readonly MillionContext _db;
    public PropertyRepository(MillionContext? db = null) {
      _db = db ?? new MillionContext();
    }

    public Task<Property?> GetByIdAsync(PropertyId id, CancellationToken ct = default) =>
        _db.Properties
            .Include(p => p.Images)
            .Include(p => p.Traces)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task AddAsync(Property property, CancellationToken ct = default)
    {
        await _db.Properties.AddAsync(property, ct);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Property property, CancellationToken ct = default)
    {
        _db.Properties.Update(property);
        await _db.SaveChangesAsync(ct);
    }

    public Task<IReadOnlyList<Property>> ListByOwnerAsync(OwnerId ownerId, CancellationToken ct = default) {
        return _db.Properties.AsNoTracking()
            .Where(p => p.OwnerId == ownerId)
            .Include(p => p.Images)
            .OrderBy(p => p.Name)
            .ToListAsync(ct)
            .ContinueWith(t => (IReadOnlyList<Property>)t.Result, ct);
    }

    public Task<bool> CodeInternalExistsAsync(string codeInternal, CancellationToken ct = default) =>
        _db.Properties.AsNoTracking()
            .AnyAsync(p => p.CodeInternal.ToLower() == codeInternal.ToLower(), ct);

    public async Task<IReadOnlyList<Property>> SearchAsync(
        PropertyFilters filters,
        int? skip = null,
        int? take = null,
        CancellationToken ct = default)
    {
        var q = _db.Properties.AsNoTracking()
            .Include(p => p.Images) // imágenes para listado
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filters.NameContains))
            q = q.Where(p => EF.Functions.Like(p.Name, $"%{filters.NameContains}%"));

        if (!string.IsNullOrWhiteSpace(filters.AddressContains))
            q = q.Where(p => EF.Functions.Like(p.Address, $"%{filters.AddressContains}%"));

        if (!string.IsNullOrWhiteSpace(filters.CodeInternal))
            q = q.Where(p => p.CodeInternal == filters.CodeInternal);

        if (filters.YearFrom.HasValue)
            q = q.Where(p => p.Year >= filters.YearFrom.Value);

        if (filters.YearTo.HasValue)
            q = q.Where(p => p.Year <= filters.YearTo.Value);

        if (filters.PriceMin.HasValue)
            q = q.Where(p => p.Price.Amount >= filters.PriceMin.Value);

        if (filters.PriceMax.HasValue)
            q = q.Where(p => p.Price.Amount <= filters.PriceMax.Value);

        if (filters.OwnerId is OwnerId oid)
            q = q.Where(p => p.OwnerId == oid);

        q = q.OrderBy(p => p.Name).ThenBy(p => p.CodeInternal);

        if (skip.HasValue) q = q.Skip(skip.Value);
        if (take.HasValue) q = q.Take(take.Value);

        var list = await q.ToListAsync(ct);
        return list;
    }
}
