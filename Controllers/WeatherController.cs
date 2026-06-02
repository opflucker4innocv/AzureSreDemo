using Microsoft.AspNetCore.Mvc;
using AzureSreDemo.Services;

namespace AzureSreDemo.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherController : ControllerBase
    {
        private readonly AemetService _aemetService;

        public WeatherController(AemetService aemetService)
        {
            _aemetService = aemetService;
        }

        [HttpGet("current/{postalCode}")]
        public async Task<IActionResult> GetCurrentWeather(string postalCode)
        {
            if (string.IsNullOrWhiteSpace(postalCode) || postalCode.Length != 5)
            {
                return BadRequest(new { error = "Postal code must be a valid 5-digit Spanish postal code" });
            }

            var result = await _aemetService.GetCurrentWeatherByPostalCodeAsync(postalCode);
            return Ok(result);
        }
    }
}
