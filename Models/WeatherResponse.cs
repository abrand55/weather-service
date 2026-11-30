namespace WeatherService.Models;

public record WeatherResponse(
    string Place,
    double Temperature,
    string Unit,
    string Conditions,
    string Source,
    String Version
);