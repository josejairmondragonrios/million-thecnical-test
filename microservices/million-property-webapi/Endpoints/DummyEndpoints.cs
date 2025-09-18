using Microsoft.AspNetCore.Http.HttpResults;

namespace million_property_webapi.Endpoints;

public static class DummyEndpoints
{
    public static IEndpointRouteBuilder MapDummyEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/dummy").WithTags("Dummy");

        group.MapGet("/", () => TypedResults.Ok(new { message = "Dummy OK" }))
             .WithName("GetDummy")
             .WithOpenApi();

        return routes;
    }
}

