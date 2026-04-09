using SymfoniaApplication.Application.DTOs;
using SymfoniaApplication.Application.Helpers;
using SymfoniaApplication.Application.Interfaces;
using SymfoniaApplication.Domain.Entities;

namespace SymfoniaApplication.Application.Extensions;

public static class WeatherMappingExtensions
{
    public static WeatherResponseDto ToDto(
        this WeatherRecord record,
        IReadOnlyList<ForecastDayDto>? forecast = null) =>
        new(
            record.Id,
            record.City,
            record.Country,
            record.Latitude,
            record.Longitude,
            record.Temperature,
            record.RelativeHumidity,
            record.WindSpeed,
            record.WeatherDescription,
            record.FetchedAt,
            forecast ?? []);

    public static ForecastDayDto ToDto(this ForecastDayResult result) =>
        new(
            result.Date,
            result.MaxTemperature,
            result.MinTemperature,
            WeatherDescriptionHelper.GetDescription(result.WeatherCode),
            result.PrecipitationSum);

    public static WeatherStatsDto ToStatsDto(this IReadOnlyList<WeatherRecord> records)
    {
        var mostQueried = records
            .GroupBy(r => r.City)
            .OrderByDescending(g => g.Count())
            .First().Key;

        return new WeatherStatsDto(
            records.Count,
            mostQueried,
            Math.Round(records.Average(r => r.Temperature), 1),
            records.Min(r => r.Temperature),
            records.Max(r => r.Temperature));
    }
}
