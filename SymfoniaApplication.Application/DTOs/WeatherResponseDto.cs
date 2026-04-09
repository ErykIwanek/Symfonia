namespace SymfoniaApplication.Application.DTOs;

public record WeatherResponseDto(
    int Id,
    string City,
    string Country,
    double Latitude,
    double Longitude,
    double Temperature,
    int RelativeHumidity,
    double WindSpeed,
    string WeatherDescription,
    DateTime FetchedAt,
    IReadOnlyList<ForecastDayDto> Forecast);
