using Microsoft.ApplicationInsights;
using Microsoft.ApplicationInsights.DataContracts;
using Microsoft.AspNetCore.Mvc;

namespace DustInTheWind.ApplicationInsightsDemo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DemoController : ControllerBase
    {
        private readonly ILogger<DemoController> logger;
        private readonly TelemetryClient telemetryClient;

        public DemoController(ILogger<DemoController> logger, TelemetryClient telemetryClient)
        {
            this.logger = logger;
            this.telemetryClient = telemetryClient;
        }

        [HttpGet("availability")]
        public IEnumerable<string> GetWithAvailibility()
        {
            DateTimeOffset now = DateTimeOffset.Now;

            telemetryClient.TrackAvailability(new AvailabilityTelemetry("Availability Test", now, TimeSpan.FromMilliseconds(123), "http://example.com", true));

            return Enumerable.Range(1, 5)
                .Select(x => Random.Shared.NextInt64(100).ToString())
                .ToArray();
        }

        [HttpGet("dependency")]
        public IEnumerable<string> GetWithDependency()
        {
            DateTimeOffset now = DateTimeOffset.Now;

            telemetryClient.TrackDependency(new DependencyTelemetry("SQL", "SELECT * FROM Users", now, TimeSpan.FromMilliseconds(456), true));

            return Enumerable.Range(1, 5)
                .Select(x => Random.Shared.NextInt64(100).ToString())
                .ToArray();
        }

        [HttpGet("event")]
        public IEnumerable<string> GetWithEvent()
        {
            DateTimeOffset now = DateTimeOffset.Now;

            telemetryClient.TrackEvent(new EventTelemetry("Created")
            {
                Timestamp = now
            });

            return Enumerable.Range(1, 5)
                .Select(x => Random.Shared.NextInt64(100).ToString())
                .ToArray();
        }

        [HttpGet("exception")]
        public IEnumerable<string> GetWithException()
        {
            DateTimeOffset now = DateTimeOffset.Now;

            telemetryClient.TrackException(new ExceptionTelemetry
            {
                Exception = new Exception($"Custom Exception at: {now}"),
                Timestamp = now
            });

            return Enumerable.Range(1, 5)
                .Select(x => Random.Shared.NextInt64(100).ToString())
                .ToArray();
        }

        [HttpGet("throw-exception")]
        public IEnumerable<string> GetWithThrowException()
        {
            DateTimeOffset now = DateTimeOffset.Now;

            throw new Exception($"Custom Exception at: {now}");

            return Enumerable.Range(1, 5)
                .Select(x => Random.Shared.NextInt64(100).ToString())
                .ToArray();
        }

        [HttpGet("metric")]
        public IEnumerable<string> GetWithMetric()
        {
            DateTimeOffset now = DateTimeOffset.Now;

            telemetryClient.TrackMetric("Custom Metric", 42);

            return Enumerable.Range(1, 5)
                .Select(x => Random.Shared.NextInt64(100).ToString())
                .ToArray();
        }

        [HttpGet("page-view")]
        public IEnumerable<string> GetWithPageView()
        {
            telemetryClient.TrackPageView(new PageViewTelemetry("HomePage")
            {
                Duration = TimeSpan.FromMilliseconds(789)
            });

            return Enumerable.Range(1, 5)
                .Select(x => Random.Shared.NextInt64(100).ToString())
                .ToArray();
        }

        [HttpGet("request")]
        public IEnumerable<string> GetWithRequest()
        {
            DateTimeOffset now = DateTimeOffset.Now;

            telemetryClient.TrackRequest(new RequestTelemetry("GET /api/values", now, TimeSpan.FromMilliseconds(321), "200", true));

            return Enumerable.Range(1, 5)
                .Select(x => Random.Shared.NextInt64(100).ToString())
                .ToArray();
        }

        [HttpGet("trace")]
        public IEnumerable<string> GetWithTrace()
        {
            DateTimeOffset now = DateTimeOffset.Now;

            telemetryClient.TrackTrace("[TrackTrace] Critical message at: {time}", SeverityLevel.Critical, new Dictionary<string, string> { { "time", now.ToString() } });
            telemetryClient.TrackTrace("[TrackTrace] Error message at: {time}", SeverityLevel.Error, new Dictionary<string, string> { { "time", now.ToString() } });
            telemetryClient.TrackTrace("[TrackTrace] Warning message at: {time}", SeverityLevel.Warning, new Dictionary<string, string> { { "time", now.ToString() } });
            telemetryClient.TrackTrace("[TrackTrace] Information message at: {time}", SeverityLevel.Information, new Dictionary<string, string> { { "time", now.ToString() } });
            telemetryClient.TrackTrace("[TrackTrace] Verbose message at: {time}", SeverityLevel.Verbose, new Dictionary<string, string> { { "time", now.ToString() } });

            return Enumerable.Range(1, 5)
                .Select(x => Random.Shared.NextInt64(100).ToString())
                .ToArray();
        }

        [HttpGet("logs")]
        public IEnumerable<string> GetWithLogs()
        {
            logger.LogDebug("[Logger] Debug message");
            logger.LogTrace("[Logger] Trace message");
            logger.LogInformation("[Logger] Information message");
            logger.LogWarning("[Logger] Warning message");
            logger.LogError("[Logger] Error message");
            logger.LogCritical("[Logger] Critical message");

            return Enumerable.Range(1, 5)
                .Select(x => Random.Shared.NextInt64(100).ToString())
                .ToArray();
        }
    }
}
