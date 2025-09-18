// Domain/ValueObjects/PropertyFilters.cs
using million_property_domain.ValueObjects;

namespace million_property_domain.ValueObjects;

public sealed record PropertyFilters(
    string? NameContains = null,
    string? AddressContains = null,
    string? CodeInternal = null,
    int? YearFrom = null,
    int? YearTo = null,
    decimal? PriceMin = null,
    decimal? PriceMax = null,
    OwnerId? OwnerId = null);
