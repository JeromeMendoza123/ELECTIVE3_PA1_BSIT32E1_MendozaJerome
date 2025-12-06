using Microsoft.AspNetCore.Mvc;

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

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet(Name = "GetWeatherForecast")]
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

        [HttpDelete("hello")]
        public IActionResult Hello(int id) => BadRequest(new {id = id, message = "Id not found." });

        [HttpGet("hello/{name}")]
        public IActionResult Hello(string name) => Ok(new { value = "hello" + name });

        [HttpGet("hello")]
        public IActionResult HelloAgain([FromQuery] string name) => Ok(new { value = "hello again" + name }

        [HttpPost("hello")]

        public IActionResult HelloPost([FromBody] HelloPostrequest greeting) => Ok(new { value = greeting });

       
    }


    public class HelloPostrequest
    {
        public string Greetings { get; set; }
        public required string lastname { get; set; }
    }
    public class HelloPutRequest
    {
        public required string Greetings { get; set; }
    }
}

