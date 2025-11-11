# Configure Application Insights

## Step 1 - Install NuGet packages

```powershell
Install-Package Microsoft.ApplicationInsights.AspNetCore
```

## Step 2 - Configure Application Insights

In `Program.cs`:

```csharp
builder.Services.AddApplicationInsightsTelemetry();
```

In `settings.json`:

```json
{
  ...

  "ApplicationInsights": {
    "ConnectionString": "..."
  }
}
```

Note:

- You can find the connection string on the Overview pane of the Application Insights resource in Azure Portal.

## Step 3 - Create trace messages

### Use `ILogger`

Inject `ILogger` and use it to create log messages. They will be automatically sent to Application Insights.

```csharp
public class DemoController : ControllerBase
{
    private readonly ILogger<DemoController> logger;

    public DemoController(ILogger<DemoController> logger)
    {
        this.logger = logger;
    }

    [HttpGet]
    public IEnumerable<string> Get()
    {
        logger.LogInformation("[Logger] Information message");

        return ...
    }
}
```

### Use `TelemetryClient`

Inject a `TelemetryClient` instance and use it to create messages.

```csharp
public class DemoController : ControllerBase
{
    private readonly TelemetryClient telemetryClient;

    public DemoController(TelemetryClient telemetryClient)
    {
        this.telemetryClient = telemetryClient;
    }

    [HttpGet]
    public IEnumerable<string> Get()
    {
        telemetryClient.TrackTrace("Information message", SeverityLevel.Information);

        return ...
    }
}
```

**Note**

Using `TelemetryClient` other type of messages can be created:

- Requests
- Dependencies
- Exceptions
- Performance counters
- Traces (Logs)
- Heartbeats
- Custom events & metrics *(requires manual instrumentation)*
- Page views *(requires JavaScript SDK for webpages)*
- Availability tests

## References

- https://learn.microsoft.com/en-us/azure/azure-monitor/app/dotnet?tabs=net%2Cnet-1%2Cserver%2Cportal%2Ccsharp%2Cprocess%2Capi-net