namespace SymfoniaApplication.Application.DTOs;

public record WeatherStatsDto(
    int TotalQueries,
    string MostQueriedCity,
    double AverageTemperature,
    double MinTemperature,
    double MaxTemperature);
