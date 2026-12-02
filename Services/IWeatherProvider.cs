using WeatherService.Models;

namespace WeatherService.Services;

public interface IWeatherProvider
{
    Task<CurrentWeather?> GetCurrentAsync(string city);
}