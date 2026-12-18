namespace AzureCloudWebApp.Models;

/// <summary>Represents application health status.</summary>
public sealed record HealthResponse(
    string Status,
    DateTimeOffset ServerTimeUtc);
