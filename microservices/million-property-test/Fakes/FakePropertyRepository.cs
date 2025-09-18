using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using million_property_domain.Common;
using million_property_domain.Entities;
using million_property_domain.IRepositories;
using million_property_domain.Services;
using million_property_domain.ValueObjects;
using NUnit.Framework;

namespace million_property_test.Fakes;

public class FakePropertyRepository : IPropertyRepository
{
    public List<Property> Items { get; } = new();

    public Task AddAsync(Property property, CancellationToken ct = default)
    {
        Items.Add(property);
        return Task.CompletedTask;
    }

    public Task<bool> CodeInternalExistsAsync(string codeInternal, CancellationToken ct = default)
        => Task.FromResult(Items.Any(p => string.Equals(p.CodeInternal, codeInternal, StringComparison.OrdinalIgnoreCase)));

    public Task<Property?> GetByIdAsync(PropertyId id, CancellationToken ct = default)
        => Task.FromResult(Items.FirstOrDefault(p => p.Id.Equals(id)));

    public Task<IReadOnlyList<Property>> ListByOwnerAsync(OwnerId ownerId, CancellationToken ct = default)
        => Task.FromResult((IReadOnlyList<Property>)Items.Where(p => p.OwnerId.Equals(ownerId)).ToList());

    public Task<IReadOnlyList<Property>> SearchAsync(PropertyFilters filters, int? skip = null, int? take = null, CancellationToken ct = default)
    {
        IEnumerable<Property> q = Items;
        if (!string.IsNullOrWhiteSpace(filters.NameContains))
            q = q.Where(p => p.Name.Contains(filters.NameContains, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(filters.AddressContains))
            q = q.Where(p => p.Address.Contains(filters.AddressContains, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(filters.CodeInternal))
            q = q.Where(p => p.CodeInternal.Equals(filters.CodeInternal, StringComparison.OrdinalIgnoreCase));
        if (filters.YearFrom.HasValue)
            q = q.Where(p => p.Year >= filters.YearFrom.Value);
        if (filters.YearTo.HasValue)
            q = q.Where(p => p.Year <= filters.YearTo.Value);
        if (filters.PriceMin.HasValue)
            q = q.Where(p => p.Price.Amount >= filters.PriceMin.Value);
        if (filters.PriceMax.HasValue)
            q = q.Where(p => p.Price.Amount <= filters.PriceMax.Value);
        if (filters.OwnerId is OwnerId oid)
            q = q.Where(p => p.OwnerId.Equals(oid));

        if (skip.HasValue) q = q.Skip(skip.Value);
        if (take.HasValue) q = q.Take(take.Value);

        return Task.FromResult((IReadOnlyList<Property>)q.ToList());
    }

    public Task UpdateAsync(Property property, CancellationToken ct = default)
    {
        var idx = Items.FindIndex(p => p.Id.Equals(property.Id));
        if (idx >= 0) Items[idx] = property;
        return Task.CompletedTask;
    }
}