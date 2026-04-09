using Moq;
using SymfoniaApplication.Application.Queries.GetStats;
using SymfoniaApplication.Domain.Entities;
using SymfoniaApplication.Domain.Interfaces;

namespace SymfoniaApplication.Tests.Queries;

public class GetStatsQueryHandlerTests
{
    private readonly Mock<IWeatherRepository> _repoMock = new();
    private readonly GetStatsQueryHandler _handler;

    public GetStatsQueryHandlerTests()
    {
        _handler = new GetStatsQueryHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_WhenNoRecords_ReturnsNull()
    {
        _repoMock.Setup(r => r.GetAllForStatsAsync()).ReturnsAsync([]);

        var result = await _handler.Handle(new GetStatsQuery(), CancellationToken.None);

        Assert.Null(result);
    }

    [Fact]
    public async Task Handle_WithSingleRecord_ReturnsCorrectStats()
    {
        _repoMock.Setup(r => r.GetAllForStatsAsync()).ReturnsAsync([
            new WeatherRecord { City = "Warsaw", Temperature = 10.0 }
        ]);

        var result = await _handler.Handle(new GetStatsQuery(), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(1, result.TotalQueries);
        Assert.Equal("Warsaw", result.MostQueriedCity);
        Assert.Equal(10.0, result.AverageTemperature);
        Assert.Equal(10.0, result.MinTemperature);
        Assert.Equal(10.0, result.MaxTemperature);
    }

    [Fact]
    public async Task Handle_WithMultipleRecords_ReturnsCorrectAggregates()
    {
        _repoMock.Setup(r => r.GetAllForStatsAsync()).ReturnsAsync([
            new WeatherRecord { City = "Warsaw", Temperature = 10.0 },
            new WeatherRecord { City = "Warsaw", Temperature = 20.0 },
            new WeatherRecord { City = "Berlin", Temperature = 15.0 }
        ]);

        var result = await _handler.Handle(new GetStatsQuery(), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(3, result.TotalQueries);
        Assert.Equal("Warsaw", result.MostQueriedCity);
        Assert.Equal(15.0, result.AverageTemperature);
        Assert.Equal(10.0, result.MinTemperature);
        Assert.Equal(20.0, result.MaxTemperature);
    }

    [Fact]
    public async Task Handle_MostQueriedCity_IsTheCityWithMostEntries()
    {
        _repoMock.Setup(r => r.GetAllForStatsAsync()).ReturnsAsync([
            new WeatherRecord { City = "Berlin", Temperature = 12.0 },
            new WeatherRecord { City = "Paris",  Temperature = 18.0 },
            new WeatherRecord { City = "Paris",  Temperature = 19.0 },
            new WeatherRecord { City = "Paris",  Temperature = 20.0 }
        ]);

        var result = await _handler.Handle(new GetStatsQuery(), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("Paris", result.MostQueriedCity);
    }
}
