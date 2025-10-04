using Microsoft.AspNetCore.Mvc;
using WebApplication2.Repository;

namespace WebApplication2.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;
        private readonly IRepo<Students> _repo;
        private readonly IRepo<Students> _repo2;

        public WeatherForecastController(ILogger<WeatherForecastController> logger, IEnumerable<IRepo<Students>> repoCollect)
        {
            _logger = logger;
            _repo = repoCollect.ToList()[0];
            _repo2 = repoCollect.ToList()[1];
        }

        [HttpGet]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }

        [HttpGet("FakeGetAll")]
        public IActionResult FakeGetAll()
        {   
            var r = _repo.GetAll();
            return Ok(r.Select(c=>new { c.Name }));
        }


        [HttpGet("FakeGetAll2")]
        public IActionResult FakeGetAll2()
        {
            var r = _repo2.GetAll();
            return Ok(r.Select(c => new { c.Name }));
        }
    }
}
