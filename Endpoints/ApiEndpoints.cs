using AzureCloudWebApp.Models;
using AzureCloudWebApp.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace AzureCloudWebApp.Endpoints;

public static class ApiEndpoints
{
    public static void MapApiEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/info", async Task<Ok<AppInfoResponse>> (
            IAppInfoService appInfoService,
            CancellationToken cancellationToken) =>
            TypedResults.Ok(await appInfoService.GetAppInfoAsync(cancellationToken)))
            .WithName("GetApplicationInfo")
            .WithSummary("Gets application runtime information");
    }
}
