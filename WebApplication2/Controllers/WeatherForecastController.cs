using Microsoft.AspNetCore.Mvc;
using WebApplication2.Repository;
//業務邏輯可以寫在Service層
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
        private readonly IRepo<Product> _Productrepo;


        private readonly IBaseRepo<Product> _ProductBaseRepo;


        public WeatherForecastController(ILogger<WeatherForecastController> logger, 
            IEnumerable<IRepo<Students>> repoCollect, IEnumerable<IRepo<Product>> ProductRepo,
            IBaseRepo<Product> productBaseRepo)
        {
            _logger = logger;
            _repo = repoCollect.ToList()[0];
            _repo2 = repoCollect.ToList()[1];
            _Productrepo = ProductRepo.ToList()[0];
            _ProductBaseRepo = productBaseRepo;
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
        [HttpGet("FakeGetAllProduct")]
        public IActionResult FakeGetAllProduct()
        {
            var r = _Productrepo.GetAll();
            return Ok(r);
        }

        [HttpGet("GetAllProduct")]
        public IActionResult GetAllProduct()
        {
            _ProductBaseRepo.Add(new Product()
            {
                Id = 1,
                Name = "BaseRepoProduct",
                Price = 20
            });
            _ProductBaseRepo.Add(new Product()
            {
                Id = 2,
                Name = "BaseRepoProduct",
                Price = 100
            });
            _ProductBaseRepo.Add(new Product()
            {
                Id = 3,
                Name = "BaseRepoProduct",
                Price = 100
            });
            var r = _ProductBaseRepo.GetAll();
            return Ok(r);
        }
    }
}
