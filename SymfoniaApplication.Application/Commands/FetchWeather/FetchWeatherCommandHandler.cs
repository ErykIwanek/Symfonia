using MediatR;
using Microsoft.Extensions.Logging;
using SymfoniaApplication.Application.DTOs;
using SymfoniaApplication.Application.Extensions;
using SymfoniaApplication.Application.Helpers;
using SymfoniaApplication.Application.Interfaces;
using SymfoniaApplication.Domain.Entities;
using SymfoniaApplication.Domain.Interfaces;

namespace SymfoniaApplication.Application.Commands.FetchWeather;

public class FetchWeatherCommandHandler : IRequestHandler<FetchWeatherCommand, WeatherResponseDto?>
{
    private readonly IGeocodingService _geocoding;
    private readonly IWeatherFetchService _weatherFetch;
    private readonly IWeatherRepository _repository;
    private readonly ILogger<FetchWeatherCommandHandler> _logger;

    public FetchWeatherCommandHandler(
        IGeocodingService geocoding,
        IWeatherFetchService weatherFetch,
        IWeatherRepository repository,
        ILogger<FetchWeatherCommandHandler> logger)
    {
        _geocoding = geocoding;
        _weatherFetch = weatherFetch;
        _repository = repository;
        _logger = logger;
    }

    public async Task<WeatherResponseDto?> Handle(FetchWeatherCommand request, CancellationToken cancellationToken)
    {
        var location = await _geocoding.SearchCityAsync(request.City);
        if (location is null)
        {
            _logger.LogWarning("City not found: {City}", request.City);
            return null;
        }

        var weatherData = await _weatherFetch.FetchCurrentAndForecastAsync(location.Latitude, location.Longitude);
        if (weatherData is null)
        {
            _logger.LogWarning("Weather fetch failed for coordinates: {Lat}, {Lon}", location.Latitude, location.Longitude);
            return null;
        }

        var record = new WeatherRecord
        {
            City = location.Name,
            Country = location.Country,
            Latitude = location.Latitude,
            Longitude = location.Longitude,
            Temperature = weatherData.Temperature,
            RelativeHumidity = weatherData.RelativeHumidity,
            WindSpeed = weatherData.WindSpeed,
            WeatherCode = weatherData.WeatherCode,
            WeatherDescription = WeatherDescriptionHelper.GetDescription(weatherData.WeatherCode),
            FetchedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(record);
        await _repository.SaveChangesAsync();

        var forecastDtos = weatherData.Forecast.Select(f => f.ToDto()).ToList();
        return record.ToDto(forecastDtos);
    }
}
