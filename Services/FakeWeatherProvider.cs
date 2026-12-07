using Microsoft.Extensions.Options;
using WeatherService.Models;

namespace WeatherService.Services;

public class FakeWeatherProvider : IWeatherProvider
{
    private readonly WeatherOptions _options;

    public FakeWeatherProvider(IOptions<WeatherOptions> options)
    {
        _options = options.Value;
    }
    public Task<CurrentWeather?> GetCurrentAsync(string city)
    {
        if (city.Equals("Nowhere",StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult<CurrentWeather?>(null);
        }

        var temperature = 20.5;
        var unit = "celsius";

        if (_options.TemperatureUnit.Equals("fahrenheit",StringComparison.OrdinalIgnoreCase))
        {
            temperature = Math.Round(temperature * 9/5 + 32, 1);
            unit = "fahrenheit";
        }

        var weather = new CurrentWeather(
            Place: city,
            Temperature: temperature,
            Unit: unit,
            Conditions: "Partly cloudy",
            Source: "Fake");
        
        return Task.FromResult<CurrentWeather?>(weather);
    }
}