namespace AzureCloudWebApp.Models;

/// <summary>Describes the running application.</summary>
public sealed record AppInfoResponse(
    string Name,
    string Environment,
    DateTimeOffset ServerTimeUtc);
