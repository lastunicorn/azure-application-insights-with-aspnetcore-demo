using Microsoft.AspNetCore.Mvc;

namespace DustInTheWind.ApplicationInsightsDemo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DemoController : ControllerBase
    {
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return Enumerable.Range(1, 5)
                .Select(x => Random.Shared.NextInt64(100).ToString())
                .ToArray();
        }
    }
}
