namespace SymfoniaApplication.Application.Interfaces;

public interface IWeatherFetchService
{
    Task<WeatherFetchResult?> FetchCurrentAndForecastAsync(double latitude, double longitude);
}

public record WeatherFetchResult(
    double Temperature,
    int RelativeHumidity,
    double WindSpeed,
    int WeatherCode,
    IReadOnlyList<ForecastDayResult> Forecast);

public record ForecastDayResult(
    DateOnly Date,
    double MaxTemperature,
    double MinTemperature,
    int WeatherCode,
    double PrecipitationSum);
