using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using SymfoniaApplication.Application.Commands.FetchWeather;
using SymfoniaApplication.Application.Interfaces;
using SymfoniaApplication.Domain.Entities;
using SymfoniaApplication.Domain.Interfaces;

namespace SymfoniaApplication.Tests.Commands;

public class FetchWeatherCommandHandlerTests
{
    private readonly Mock<IGeocodingService> _geocodingMock = new();
    private readonly Mock<IWeatherFetchService> _fetchMock = new();
    private readonly Mock<IWeatherRepository> _repoMock = new();
    private readonly FetchWeatherCommandHandler _handler;

    public FetchWeatherCommandHandlerTests()
    {
        _handler = new FetchWeatherCommandHandler(
            _geocodingMock.Object,
            _fetchMock.Object,
            _repoMock.Object,
            NullLogger<FetchWeatherCommandHandler>.Instance);
    }

    [Fact]
    public async Task Handle_WhenCityFoundAndWeatherFetched_ReturnsMappedDto()
    {
        _geocodingMock
            .Setup(s => s.SearchCityAsync("Warsaw"))
            .ReturnsAsync(new GeocodingResult("Warsaw", "Poland", 52.23, 21.01));

        _fetchMock
            .Setup(s => s.FetchCurrentAndForecastAsync(52.23, 21.01))
            .ReturnsAsync(new WeatherFetchResult(15.0, 65, 10.5, 0, []));

        _repoMock.Setup(r => r.AddAsync(It.IsAny<WeatherRecord>())).Returns(Task.CompletedTask);
        _repoMock.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        var result = await _handler.Handle(new FetchWeatherCommand("Warsaw"), CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal("Warsaw", result.City);
        Assert.Equal("Poland", result.Country);
        Assert.Equal(15.0, result.Temperature);
        Assert.Equal("Clear sky", result.WeatherDescription);
    }

    [Fact]
    public async Task Handle_WhenCityNotFound_ReturnsNull()
    {
        _geocodingMock
            .Setup(s => s.SearchCityAsync("UnknownCity"))
            .ReturnsAsync((GeocodingResult?)null);

        var result = await _handler.Handle(new FetchWeatherCommand("UnknownCity"), CancellationToken.None);

        Assert.Null(result);
        _fetchMock.Verify(s => s.FetchCurrentAndForecastAsync(It.IsAny<double>(), It.IsAny<double>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenWeatherFetchFails_ReturnsNull()
    {
        _geocodingMock
            .Setup(s => s.SearchCityAsync("Berlin"))
            .ReturnsAsync(new GeocodingResult("Berlin", "Germany", 52.52, 13.40));

        _fetchMock
            .Setup(s => s.FetchCurrentAndForecastAsync(52.52, 13.40))
            .ReturnsAsync((WeatherFetchResult?)null);

        var result = await _handler.Handle(new FetchWeatherCommand("Berlin"), CancellationToken.None);

        Assert.Null(result);
        _repoMock.Verify(r => r.AddAsync(It.IsAny<WeatherRecord>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenSuccessful_SavesRecordToRepository()
    {
        _geocodingMock
            .Setup(s => s.SearchCityAsync("Paris"))
            .ReturnsAsync(new GeocodingResult("Paris", "France", 48.85, 2.35));

        _fetchMock
            .Setup(s => s.FetchCurrentAndForecastAsync(48.85, 2.35))
            .ReturnsAsync(new WeatherFetchResult(20.0, 50, 5.0, 2, []));

        await _handler.Handle(new FetchWeatherCommand("Paris"), CancellationToken.None);

        _repoMock.Verify(r => r.AddAsync(It.Is<WeatherRecord>(w => w.City == "Paris")), Times.Once);
        _repoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }
}
