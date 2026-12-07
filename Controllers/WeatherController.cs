using System.Reflection;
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

        var version = typeof(WeatherController).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion ?? "unknown";

        return new WeatherResponse(
            Place: current.Place,
            Temperature: current.Temperature,
            Unit: current.Unit,
            Conditions: current.Conditions,
            Source: current.Source,
            Version: version
        );

    }
}