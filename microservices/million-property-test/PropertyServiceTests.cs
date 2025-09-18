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
using million_property_test.Fakes;
using NUnit.Framework;

namespace million_property_test;

[TestFixture]
public class PropertyServiceTests
{
    private FakePropertyRepository _properties = default!;
    private FakeOwnerRepository _owners = default!;
    private PropertyService _service = default!;

    [SetUp]
    public void Setup()
    {
        _properties = new FakePropertyRepository();
        _owners = new FakeOwnerRepository();
        _service = new PropertyService(_properties, _owners);
    }

    [Test]
    public void CreateAsync_Throws_WhenOwnerNotFound()
    {
        var ex = Assert.ThrowsAsync<DomainException>(async () =>
            await _service.CreateAsync(
                name: "Casa",
                address: "Calle 123",
                price: new Money(100000, "USD"),
                codeInternal: "A-1",
                year: 2020,
                ownerId: new OwnerId(Guid.NewGuid())));

        Assert.That(ex!.Message, Does.Contain("Owner no encontrado"));
    }

    [Test]
    public async Task CreateAsync_Throws_WhenCodeInternalExists()
    {
        var owner = _owners.AddNew("Juan", "Dir", new DateOnly(1990, 1, 1));

        // Seed existing property with same code
        await _service.CreateAsync("Casa", "X", new Money(1, "USD"), "DUP", 2020, owner.Id);

        var ex = Assert.ThrowsAsync<DomainException>(async () =>
            await _service.CreateAsync("Casa 2", "Y", new Money(2, "USD"), "DUP", 2021, owner.Id));

        Assert.That(ex!.Message, Does.Contain("CodeInternal ya existe"));
    }

    [Test]
    public async Task CreateAsync_Succeeds_AndAddsProperty()
    {
        var owner = _owners.AddNew("Ana", "Dir 2", new DateOnly(1985, 5, 5));

        var p = await _service.CreateAsync("Casa A", "Av 1", new Money(150000, "USD"), "C-1", 2022, owner.Id);

        Assert.That(p.Id.Value, Is.Not.EqualTo(Guid.Empty));
        Assert.That(_properties.Items.Any(x => x.Id.Equals(p.Id)), Is.True);
    }

    [Test]
    public async Task ChangePriceAsync_UpdatesPrice()
    {
        var owner = _owners.AddNew("Ana", "Dir 2", new DateOnly(1985, 5, 5));
        var p = await _service.CreateAsync("Casa A", "Av 1", new Money(100, "USD"), "CP-1", 2022, owner.Id);

        var updated = await _service.ChangePriceAsync(p.Id, new Money(200, "USD"));
        Assert.That(updated.Price.Amount, Is.EqualTo(200));
    }

    [Test]
    public async Task AddImagesAsync_AddsMultipleImages()
    {
        var owner = _owners.AddNew("Ana", "Dir 2", new DateOnly(1985, 5, 5));
        var p = await _service.CreateAsync("Casa A", "Av 1", new Money(100, "USD"), "IMG-1", 2022, owner.Id);

        var after = await _service.AddImagesAsync(p.Id, new[] { ("a.jpg", true), ("b.jpg", true) });

        Assert.That(after.Images.Count, Is.EqualTo(2));
        Assert.That(after.Images.Any(i => i.File == "a.jpg"), Is.True);
        Assert.That(after.Images.Any(i => i.File == "b.jpg"), Is.True);
        Assert.That(after.Images.Count(i => i.Enabled), Is.EqualTo(2));
    }

}
