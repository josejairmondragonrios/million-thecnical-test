// DTOs/PropertyDTO.cs
namespace million_property_applications.DTO;

public sealed record PropertyDTO(
    Guid Id,
    string Name,
    string Address,
    decimal Price,
    string Currency,
    string CodeInternal,
    int Year,
    Guid OwnerId,
    IReadOnlyList<PropertyImageDTO> Images);
