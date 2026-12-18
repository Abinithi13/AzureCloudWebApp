namespace AzureCloudWebApp.Configuration;

public sealed class AppOptions
{
    public const string SectionName = "App";

    public string Name { get; set; } = "AzureCloudWebApp";
}
