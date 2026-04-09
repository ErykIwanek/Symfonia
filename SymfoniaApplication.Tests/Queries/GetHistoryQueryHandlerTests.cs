using Moq;
using SymfoniaApplication.Application.Queries.GetHistory;
using SymfoniaApplication.Domain.Entities;
using SymfoniaApplication.Domain.Interfaces;

namespace SymfoniaApplication.Tests.Queries;

public class GetHistoryQueryHandlerTests
{
    private readonly Mock<IWeatherRepository> _repoMock = new();
    private readonly GetHistoryQueryHandler _handler;

    public GetHistoryQueryHandlerTests()
    {
        _handler = new GetHistoryQueryHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_WhenRecordsExist_ReturnsMappedDtos()
    {
        var records = new List<WeatherRecord>
        {
            new() { Id = 1, City = "Warsaw", Country = "Poland", Temperature = 15.0, WeatherDescription = "Clear sky" },
            new() { Id = 2, City = "Berlin", Country = "Germany", Temperature = 12.0, WeatherDescription = "Overcast" }
        };

        _repoMock.Setup(r => r.GetAllAsync(null)).ReturnsAsync(records);

        var result = (await _handler.Handle(new GetHistoryQuery(null), CancellationToken.None)).ToList();

        Assert.Equal(2, result.Count);
        Assert.Equal("Warsaw", result[0].City);
        Assert.Equal("Berlin", result[1].City);
    }

    [Fact]
    public async Task Handle_WhenNoRecords_ReturnsEmptyCollection()
    {
        _repoMock.Setup(r => r.GetAllAsync(null)).ReturnsAsync([]);

        var result = await _handler.Handle(new GetHistoryQuery(null), CancellationToken.None);

        Assert.Empty(result);
    }

    [Fact]
    public async Task Handle_WithCityFilter_PassesFilterToRepository()
    {
        _repoMock.Setup(r => r.GetAllAsync("Warsaw")).ReturnsAsync([
            new WeatherRecord { Id = 1, City = "Warsaw", Country = "Poland", Temperature = 15.0 }
        ]);

        var result = (await _handler.Handle(new GetHistoryQuery("Warsaw"), CancellationToken.None)).ToList();

        Assert.Single(result);
        Assert.Equal("Warsaw", result[0].City);
        _repoMock.Verify(r => r.GetAllAsync("Warsaw"), Times.Once);
    }

    [Fact]
    public async Task Handle_ReturnsDtoWithCorrectFields()
    {
        var fetchedAt = new DateTime(2025, 6, 1, 12, 0, 0, DateTimeKind.Utc);
        var record = new WeatherRecord
        {
            Id = 7,
            City = "Paris",
            Country = "France",
            Latitude = 48.85,
            Longitude = 2.35,
            Temperature = 20.5,
            RelativeHumidity = 60,
            WindSpeed = 5.0,
            WeatherDescription = "Partly cloudy",
            FetchedAt = fetchedAt
        };

        _repoMock.Setup(r => r.GetAllAsync(null)).ReturnsAsync([record]);

        var result = (await _handler.Handle(new GetHistoryQuery(null), CancellationToken.None)).First();

        Assert.Equal(7, result.Id);
        Assert.Equal("Paris", result.City);
        Assert.Equal("France", result.Country);
        Assert.Equal(20.5, result.Temperature);
        Assert.Equal(60, result.RelativeHumidity);
        Assert.Equal(5.0, result.WindSpeed);
        Assert.Equal("Partly cloudy", result.WeatherDescription);
        Assert.Equal(fetchedAt, result.FetchedAt);
    }
}
