# AzureCloudWebApp

AzureCloudWebApp is a beginner-friendly ASP.NET Core minimal API that demonstrates a clean, cloud-ready starting point for Azure App Service.

## What it includes

- Minimal API endpoints at `/health` and `/api/info`
- Environment-specific configuration
- Dependency injection and a small application-information service
- Structured logging with ASP.NET Core logging
- Application Insights telemetry
- Global exception handling with RFC 7807 Problem Details
- Built-in OpenAPI support in development

## Prerequisites

- .NET 10 SDK

## Run locally

From the project folder:

```powershell
dotnet restore
dotnet run
```

The HTTP launch profile is configured for `http://localhost:5236`. Open:

- `http://localhost:5236/health`
- `http://localhost:5236/api/info`
- `http://localhost:5236/openapi/v1.json` in Development

## Configuration

ASP.NET Core configuration loads `appsettings.json`, environment-specific settings such as `appsettings.Development.json`, environment variables, and command-line settings. Environment variables override matching configuration keys.

Non-secret application settings are stored in `appsettings.json`. For example:

```json
{
  "App": {
    "Name": "AzureCloudWebApp"
  }
}
```

To override the application name as an environment variable:

```powershell
$env:App__Name = "My Student App"
dotnet run
```

### Application Insights

Set the Application Insights connection string through the `APPLICATIONINSIGHTS_CONNECTION_STRING` environment variable. The application reads this variable; it should not be added to source code or committed configuration.

PowerShell:

```powershell
$env:APPLICATIONINSIGHTS_CONNECTION_STRING = "<your connection string>"
dotnet run
```

If the variable is not set, the application starts normally and Application Insights telemetry is not registered. This keeps local development working without a secret.

### Secure configuration

Do not commit passwords, API keys, connection strings, certificates, or other secrets. For local development, use user secrets or machine/user environment variables. In Azure App Service, configure secrets as application settings or use a managed identity and a secret store such as Azure Key Vault. If a secret is exposed, rotate it immediately.

## Logging

The application uses ASP.NET Core's built-in `ILogger` and logging configuration. Structured log properties are written in templates, for example `{ApplicationName}` and `{Environment}`, rather than by string concatenation.

## Error handling

Unhandled exceptions are handled centrally and returned as safe RFC 7807 Problem Details responses. Internal exception details are logged but are not exposed to API consumers.

## Future Azure App Service deployment

This project is not deployed and no Azure resources are created. Before deployment, choose an Azure subscription/resource group and App Service plan appropriate for the course. A typical later flow would:

1. Publish the application or use a CI/CD pipeline.
2. Create an App Service and configure it to run .NET 10.
3. Set `ASPNETCORE_ENVIRONMENT=Production`.
4. Configure `APPLICATIONINSIGHTS_CONNECTION_STRING` in App Service configuration (or connect Application Insights during resource setup).
5. Add non-secret application settings through App Service configuration.
6. Use managed identity and Key Vault references for secrets where appropriate.
7. Configure HTTPS-only access, health monitoring, logs, scaling, and deployment slots according to the project requirements.
