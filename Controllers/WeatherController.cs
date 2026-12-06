using Microsoft.AspNetCore.Mvc;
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
}