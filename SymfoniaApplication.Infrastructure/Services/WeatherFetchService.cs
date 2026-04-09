using System.Globalization;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SymfoniaApplication.Application.Interfaces;
using SymfoniaApplication.Infrastructure.Options;

namespace SymfoniaApplication.Infrastructure.Services;

public class WeatherFetchService : IWeatherFetchService
{
    private readonly HttpClient _httpClient;
    private readonly OpenMeteoOptions _options;
    private readonly ILogger<WeatherFetchService> _logger;

    public WeatherFetchService(
        HttpClient httpClient,
        IOptions<OpenMeteoOptions> options,
        ILogger<WeatherFetchService> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<WeatherFetchResult?> FetchCurrentAndForecastAsync(double latitude, double longitude)
    {
        try
        {
            var lat = latitude.ToString(CultureInfo.InvariantCulture);
            var lon = longitude.ToString(CultureInfo.InvariantCulture);
            var url = $"{_options.ForecastBaseUrl}?latitude={lat}&longitude={lon}" +
                      "&current=temperature_2m,relative_humidity_2m,wind_speed_10m,weather_code" +
                      "&daily=temperature_2m_max,temperature_2m_min,weather_code,precipitation_sum" +
                      "&forecast_days=7&timezone=auto";

            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var current = doc.RootElement.GetProperty("current");
            var daily = doc.RootElement.GetProperty("daily");

            var times = daily.GetProperty("time");
            var maxTemps = daily.GetProperty("temperature_2m_max");
            var minTemps = daily.GetProperty("temperature_2m_min");
            var dayCodes = daily.GetProperty("weather_code");
            var precips = daily.GetProperty("precipitation_sum");

            var forecast = new List<ForecastDayResult>(times.GetArrayLength());
            for (int i = 0; i < times.GetArrayLength(); i++)
            {
                forecast.Add(new ForecastDayResult(
                    DateOnly.Parse(times[i].GetString()!),
                    Math.Round(maxTemps[i].GetDouble(), 1),
                    Math.Round(minTemps[i].GetDouble(), 1),
                    dayCodes[i].GetInt32(),
                    Math.Round(precips[i].GetDouble(), 1)));
            }

            return new WeatherFetchResult(
                current.GetProperty("temperature_2m").GetDouble(),
                current.GetProperty("relative_humidity_2m").GetInt32(),
                current.GetProperty("wind_speed_10m").GetDouble(),
                current.GetProperty("weather_code").GetInt32(),
                forecast);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Weather fetch failed for coordinates: {Lat}, {Lon}", latitude, longitude);
            return null;
        }
    }
}
