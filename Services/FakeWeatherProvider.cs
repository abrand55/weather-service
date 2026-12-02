using WeatherService.Models;

namespace WeatherService.Services;

public class FakeWeatherProvider : IWeatherProvider
{
    public Task<CurrentWeather?> GetCurrentAsync(string city)
    {
        if (city.Equals("Nowhere",StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult<CurrentWeather?>(null);
        }

        var weather = new CurrentWeather(
            Place: city,
            Temperature: 20.5,
            Unit: "celsius",
            Conditions: "Partly cloudy",
            Source: "Fake");
        
        return Task.FromResult<CurrentWeather?>(weather);
    }
}