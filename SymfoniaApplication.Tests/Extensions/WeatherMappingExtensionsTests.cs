using SymfoniaApplication.Application.DTOs;
using SymfoniaApplication.Application.Extensions;
using SymfoniaApplication.Application.Interfaces;
using SymfoniaApplication.Domain.Entities;

namespace SymfoniaApplication.Tests.Extensions;

public class WeatherMappingExtensionsTests
{
    private static WeatherRecord BuildRecord(int id = 1, string city = "Warsaw", string country = "Poland",
        double temp = 15.0, int humidity = 60, double wind = 5.0, string description = "Clear sky") =>
        new()
        {
            Id = id,
            City = city,
            Country = country,
            Latitude = 52.23,
            Longitude = 21.01,
            Temperature = temp,
            RelativeHumidity = humidity,
            WindSpeed = wind,
            WeatherDescription = description,
            FetchedAt = new DateTime(2025, 6, 1, 12, 0, 0, DateTimeKind.Utc)
        };

    [Fact]
    public void ToDto_WeatherRecord_MapsAllFields()
    {
        var record = BuildRecord();

        var dto = record.ToDto();

        Assert.Equal(1, dto.Id);
        Assert.Equal("Warsaw", dto.City);
        Assert.Equal("Poland", dto.Country);
        Assert.Equal(52.23, dto.Latitude);
        Assert.Equal(21.01, dto.Longitude);
        Assert.Equal(15.0, dto.Temperature);
        Assert.Equal(60, dto.RelativeHumidity);
        Assert.Equal(5.0, dto.WindSpeed);
        Assert.Equal("Clear sky", dto.WeatherDescription);
        Assert.Empty(dto.Forecast);
    }

    [Fact]
    public void ToDto_WeatherRecord_WithForecast_IncludesForecast()
    {
        var record = BuildRecord();
        IReadOnlyList<ForecastDayDto> forecast = [new ForecastDayDto(DateOnly.FromDateTime(DateTime.Today), 20.0, 10.0, "Sunny", 0.0)];

        var dto = record.ToDto(forecast);

        Assert.Single(dto.Forecast);
        Assert.Equal("Sunny", dto.Forecast[0].WeatherDescription);
    }

    [Fact]
    public void ToDto_ForecastDayResult_MapsAllFields()
    {
        var result = new ForecastDayResult(
            new DateOnly(2025, 6, 2),
            25.0,
            14.0,
            0,
            1.5);

        var dto = result.ToDto();

        Assert.Equal(new DateOnly(2025, 6, 2), dto.Date);
        Assert.Equal(25.0, dto.MaxTemperature);
        Assert.Equal(14.0, dto.MinTemperature);
        Assert.Equal("Clear sky", dto.WeatherDescription);
        Assert.Equal(1.5, dto.PrecipitationSum);
    }

    [Fact]
    public void ToStatsDto_WithRecords_CalculatesCorrectly()
    {
        var records = new List<WeatherRecord>
        {
            BuildRecord(1, "Warsaw", temp: 10.0),
            BuildRecord(2, "Warsaw", temp: 20.0),
            BuildRecord(3, "Berlin", temp: 15.0)
        };

        var stats = records.ToStatsDto();

        Assert.Equal(3, stats.TotalQueries);
        Assert.Equal("Warsaw", stats.MostQueriedCity);
        Assert.Equal(15.0, stats.AverageTemperature);
        Assert.Equal(10.0, stats.MinTemperature);
        Assert.Equal(20.0, stats.MaxTemperature);
    }

    [Fact]
    public void ToStatsDto_SingleRecord_ReturnsIdenticalMinMaxAvg()
    {
        var records = new List<WeatherRecord> { BuildRecord(temp: 7.5) };

        var stats = records.ToStatsDto();

        Assert.Equal(7.5, stats.AverageTemperature);
        Assert.Equal(7.5, stats.MinTemperature);
        Assert.Equal(7.5, stats.MaxTemperature);
    }
}
