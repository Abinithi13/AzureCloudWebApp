using AzureCloudWebApp.Configuration;
using AzureCloudWebApp.Models;
using Microsoft.Extensions.Options;

namespace AzureCloudWebApp.Services;

public sealed class AppInfoService(
    IOptions<AppOptions> options,
    IHostEnvironment environment,
    ILogger<AppInfoService> logger) : IAppInfoService
{
    public Task<AppInfoResponse> GetAppInfoAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        logger.LogInformation(
            "Application information requested for {ApplicationName} in {Environment}",
            options.Value.Name,
            environment.EnvironmentName);

        return Task.FromResult(new AppInfoResponse(
            options.Value.Name,
            environment.EnvironmentName,
            DateTimeOffset.UtcNow));
    }
}
