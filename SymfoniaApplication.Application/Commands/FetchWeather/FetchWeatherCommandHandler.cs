using MediatR;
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

    public FetchWeatherCommandHandler(
        IGeocodingService geocoding,
        IWeatherFetchService weatherFetch,
        IWeatherRepository repository)
    {
        _geocoding = geocoding;
        _weatherFetch = weatherFetch;
        _repository = repository;
    }

    public async Task<WeatherResponseDto?> Handle(FetchWeatherCommand request, CancellationToken cancellationToken)
    {
        var location = await _geocoding.SearchCityAsync(request.City);
        if (location is null)
            return null;

        var weatherData = await _weatherFetch.FetchCurrentAndForecastAsync(location.Latitude, location.Longitude);
        if (weatherData is null)
            return null;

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
