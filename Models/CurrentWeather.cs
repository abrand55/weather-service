namespace WeatherService.Models;

public record CurrentWeather(
    string Place,
    double Temperature,
    string Unit,
    string Conditions,
    string Source
);