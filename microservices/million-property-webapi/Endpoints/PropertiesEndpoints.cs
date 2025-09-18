using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using million_property_applications.DTO;
using million_property_applications.Models;
using million_property_applications.UseCases;

namespace million_property_webapi.Endpoints;

public static class PropertiesEndpoints
{
    public static IEndpointRouteBuilder MapPropertiesEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/properties").WithTags("Properties");

        // Create Property
        group.MapPost("/", async Task<Results<Created<Response<PropertyDTO>>, BadRequest<Response<PropertyDTO>>>> (
            [FromBody] CreatePropertyRequest request,
            PropertyUseCases useCases,
            CancellationToken ct) =>
        {
            var dto = new PropertyDTO(
            Id: Guid.Empty,
            Name: request.Name,
            Address: request.Address,
            Price: request.Price,
            Currency: request.Currency,
            CodeInternal: request.CodeInternal,
            Year: request.Year,
            OwnerId: request.OwnerId,
            Images: new List<PropertyImageDTO>()
            );

            var result = await useCases.CreateAsync(dto, ct);

            if (!result.Succeeded)
            return TypedResults.BadRequest(result);

            var location = $"/api/properties/{result.Data.Id}";
            return TypedResults.Created(location, result);
        })
        .WithName("CreateProperty")
        .WithOpenApi();

        // Get All Properties By Owner
        group.MapGet("/owners/{ownerId}", async Task<Results<Ok<Response<List<PropertyDTO>>>, NotFound, BadRequest<string>>> (
            Guid ownerId,
            PropertyUseCases useCases,
            CancellationToken ct) =>
        {
            var result = await useCases.GetAllByOwnerAsync(ownerId, ct);

            if (result.Succeeded == false)
            return TypedResults.BadRequest(result.Message);

            if (result.Data == null || result.Data.Count == 0)
            return TypedResults.NotFound();

            return TypedResults.Ok(result);
        })
        .WithName("GetAllPropertiesByOwner")
        .WithOpenApi();

        // Add one or many images to Property
        group.MapPost("/{propertyId}/images", async Task<Results<Ok<Response<PropertyDTO>>, NotFound, BadRequest<string>>> (
            Guid propertyId,
            [FromBody] List<PropertyImageDTO> images,
            PropertyUseCases useCases,
            CancellationToken ct) =>
        {
            var result = await useCases.AddImagesAsync(propertyId, images, ct);

            if (!result.Succeeded)
                return TypedResults.BadRequest(result.Message);

            if (result.Data == null)
                return TypedResults.NotFound();

            return TypedResults.Ok(result);
        })
        .WithName("AddImagesToProperty")
        .WithOpenApi();

        // Change price
        group.MapPatch("/{propertyId}/price", async Task<Results<Ok<Response<PropertyDTO>>, BadRequest<string>>> (
            Guid propertyId,
            [FromBody] ChangePriceRequest request,
            PropertyUseCases useCases,
            CancellationToken ct) =>
        {
            var result = await useCases.ChangePriceAsync(propertyId, request.Price, request.Currency, ct);

            if (!result.Succeeded)
                return TypedResults.BadRequest(result.Message);

            return TypedResults.Ok(result);
        })
        .WithName("ChangePropertyPrice")
        .WithOpenApi();

        // Full update (PUT)
        group.MapPut("/{propertyId}", async Task<Results<Ok<Response<PropertyDTO>>, BadRequest<string>>> (
            Guid propertyId,
            [FromBody] UpdatePropertyRequest request,
            PropertyUseCases useCases,
            CancellationToken ct) =>
        {
            var result = await useCases.UpdateAsync(
                propertyId,
                request.Name,
                request.Address,
                request.Year,
                request.OwnerId,
                request.CodeInternal,
                request.Price,
                request.Currency,
                ct);

            if (!result.Succeeded)
                return TypedResults.BadRequest(result.Message);

            return TypedResults.Ok(result);
        })
        .WithName("UpdateProperty")
        .WithOpenApi();

        // Search properties by filters
        group.MapGet("/search", async Task<Results<Ok<Response<List<PropertyDTO>>>, NotFound, BadRequest<string>>>(
            [AsParameters] SearchPropertiesQuery query,
            PropertyUseCases useCases,
            CancellationToken ct) =>
        {
            var result = await useCases.SearchAsync(
                name: query.Name,
                address: query.Address,
                codeInternal: query.CodeInternal,
                year: query.Year,
                yearFrom: query.YearFrom,
                yearTo: query.YearTo,
                priceMin: query.PriceMin,
                priceMax: query.PriceMax,
                ownerId: query.OwnerId,
                skip: query.Skip,
                take: query.Take,
                ct: ct);

            if (!result.Succeeded)
                return TypedResults.BadRequest(result.Message);

            if (result.Data == null || result.Data.Count == 0)
                return TypedResults.NotFound();

            return TypedResults.Ok(result);
        })
        .WithName("SearchProperties")
        .WithOpenApi();

        return routes;
    }

    public sealed record CreatePropertyRequest(
        string Name,
        string Address,
        decimal Price,
        string Currency,
        string CodeInternal,
        int Year,
        Guid OwnerId);

    public sealed record ChangePriceRequest(
        decimal Price,
        string Currency);

    public sealed record UpdatePropertyRequest(
        string? Name,
        string? Address,
        int? Year,
        Guid? OwnerId,
        string? CodeInternal,
        decimal? Price,
        string? Currency);

    public sealed record SearchPropertiesQuery(
        string? Name,
        string? Address,
        string? CodeInternal,
        int? Year,
        int? YearFrom,
        int? YearTo,
        decimal? PriceMin,
        decimal? PriceMax,
        Guid? OwnerId,
        int? Skip,
        int? Take);
}
