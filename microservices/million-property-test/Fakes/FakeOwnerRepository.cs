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

public class FakeOwnerRepository : IOwnerRepository
{
    private readonly Dictionary<OwnerId, Owner> _owners = new();

    public Owner AddNew(string name, string address, DateOnly birthday)
    {
        var o = new Owner(OwnerId.New(), name, address, birthday);
        _owners[o.Id] = o;
        return o;
    }

    public Task AddAsync(Owner owner, CancellationToken ct = default)
    {
        _owners[owner.Id] = owner;
        return Task.CompletedTask;
    }

    public Task<bool> ExistsAsync(OwnerId id, CancellationToken ct = default)
        => Task.FromResult(_owners.ContainsKey(id));

    public Task<Owner?> GetByIdAsync(OwnerId id, CancellationToken ct = default)
    {
        _owners.TryGetValue(id, out var o);
        return Task.FromResult(o);
    }

    public Task UpdateAsync(Owner owner, CancellationToken ct = default)
    {
        _owners[owner.Id] = owner;
        return Task.CompletedTask;
    }
}