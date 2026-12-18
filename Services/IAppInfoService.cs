using AzureCloudWebApp.Models;

namespace AzureCloudWebApp.Services;

public interface IAppInfoService
{
    Task<AppInfoResponse> GetAppInfoAsync(CancellationToken cancellationToken);
}
