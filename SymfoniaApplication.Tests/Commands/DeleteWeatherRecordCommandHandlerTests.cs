using Moq;
using SymfoniaApplication.Application.Commands.DeleteWeatherRecord;
using SymfoniaApplication.Domain.Entities;
using SymfoniaApplication.Domain.Interfaces;

namespace SymfoniaApplication.Tests.Commands;

public class DeleteWeatherRecordCommandHandlerTests
{
    private readonly Mock<IWeatherRepository> _repoMock = new();
    private readonly DeleteWeatherRecordCommandHandler _handler;

    public DeleteWeatherRecordCommandHandlerTests()
    {
        _handler = new DeleteWeatherRecordCommandHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_WhenRecordExists_DeletesAndReturnsTrue()
    {
        var record = new WeatherRecord { Id = 1, City = "Warsaw" };
        _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(record);
        _repoMock.Setup(r => r.DeleteAsync(record)).Returns(Task.CompletedTask);
        _repoMock.Setup(r => r.SaveChangesAsync()).Returns(Task.CompletedTask);

        var result = await _handler.Handle(new DeleteWeatherRecordCommand(1), CancellationToken.None);

        Assert.True(result);
        _repoMock.Verify(r => r.DeleteAsync(record), Times.Once);
        _repoMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenRecordNotFound_ReturnsFalse()
    {
        _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((WeatherRecord?)null);

        var result = await _handler.Handle(new DeleteWeatherRecordCommand(99), CancellationToken.None);

        Assert.False(result);
        _repoMock.Verify(r => r.DeleteAsync(It.IsAny<WeatherRecord>()), Times.Never);
    }
}
