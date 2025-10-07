using Microsoft.AspNetCore.Mvc;
using WebApplication2.Repository;
using WebApplication2.Models;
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
        //private readonly IRepo<Product> _repoProducts;
        IRepoGeneral _repoGeneral;
        IRepoGeneral _repoGenera2;
        public WeatherForecastController(ILogger<WeatherForecastController> logger, IEnumerable<IRepo<Students>> repoCollect,
        IEnumerable<IRepoGeneral> RepoGeneralCollect)
        {
            _logger = logger;
            _repo = repoCollect.ToList()[0];
            _repo2 = repoCollect.ToList()[1];

            //_repoProducts = repoCollect.ToList()[2];
            //_context = context;

            _repoGeneral = RepoGeneralCollect.ToList()[0];
            _repoGenera2 = RepoGeneralCollect.ToList()[1];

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
            // var r = _repo.GetAll();
            // return Ok(r.Select(c => new { c.Name }));

            var r = _repoGeneral.GetAll();
            return Ok(r);
        }


        [HttpGet("FakeGetAll2")]
        public IActionResult FakeGetAll2()
        {
            var r = _repoGenera2.GetAll();
            return Ok(r);
        }
        
        
        [HttpGet("GETallProducts")]
        public IActionResult GETallProducts()
        {   
           // var r =_context.Products.ToList();

            var r = _repo.GetAll();
            return Ok(r);
        }
    }
}
