using Microsoft.AspNetCore.Mvc;

namespace DustInTheWind.ApplicationInsightsDemo.Controllers
{
    [ApiController]
    [Route("[controller]")]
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
            logger.LogDebug("Debug message");
            logger.LogTrace("Trace message");
            logger.LogInformation("Information message");
            logger.LogWarning("Warning message");
            logger.LogError("Error message");
            logger.LogCritical("Critical message");

            return Enumerable.Range(1, 5)
                .Select(x => Random.Shared.NextInt64(100).ToString())
                .ToArray();
        }
    }
}
