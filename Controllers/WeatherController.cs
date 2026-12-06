using Microsoft.AspNetCore.Mvc;
using WeatherService.Models;
using WeatherService.Services;

namespace WeatherService.Controllers;

[ApiController]

[Route("weather")]

public class WeatherController : ControllerBase
{
    private readonly IWeatherProvider _provider;

    public WeatherController(IWeatherProvider provider)
    {
        _provider = provider;
    }


[HttpGet]
public async Task<ActionResult<WeatherResponse>> Get([FromQuery] string city)
    {
        var current = await _provider.GetCurrentAsync(city);

        if (current is null)
        {
            return NotFound();
        }

        return Ok(current);
    }

}