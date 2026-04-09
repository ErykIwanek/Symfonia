using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SymfoniaApplication.Application.Interfaces;
using SymfoniaApplication.Infrastructure.Options;

namespace SymfoniaApplication.Infrastructure.Services;

public class GeocodingService : IGeocodingService
{
    private readonly HttpClient _httpClient;
    private readonly OpenMeteoOptions _options;
    private readonly ILogger<GeocodingService> _logger;

    public GeocodingService(
        HttpClient httpClient,
        IOptions<OpenMeteoOptions> options,
        ILogger<GeocodingService> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<GeocodingResult?> SearchCityAsync(string city)
    {
        try
        {
            var url = $"{_options.GeocodingBaseUrl}?name={Uri.EscapeDataString(city)}&count=1&language=en&format=json";
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

            if (!doc.RootElement.TryGetProperty("results", out var results) || results.GetArrayLength() == 0)
                return null;

            var first = results[0];
            return new GeocodingResult(
                first.GetProperty("name").GetString()!,
                first.GetProperty("country").GetString()!,
                first.GetProperty("latitude").GetDouble(),
                first.GetProperty("longitude").GetDouble());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Geocoding failed for city: {City}", city);
            return null;
        }
    }
}
