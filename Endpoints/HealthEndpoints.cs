using AzureCloudWebApp.Models;
using Microsoft.AspNetCore.Http.HttpResults;

namespace AzureCloudWebApp.Endpoints;

public static class HealthEndpoints
{
    public static void MapHealthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/health", (CancellationToken cancellationToken) =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            return TypedResults.Ok(new HealthResponse("Healthy", DateTimeOffset.UtcNow));
        })
            .WithName("GetHealth")
            .WithSummary("Gets the application health status")
            .Produces<HealthResponse>(StatusCodes.Status200OK);
    }
}
