using MediatR;
using Microsoft.AspNetCore.Mvc;
using SymfoniaApplication.Application.Commands.DeleteWeatherRecord;
using SymfoniaApplication.Application.Commands.FetchWeather;
using SymfoniaApplication.Application.Queries.GetHistory;
using SymfoniaApplication.Application.Queries.GetStats;

namespace SymfoniaApplication.Controllers;

[ApiController]
[Route("api/weather")]
public class WeatherController : ControllerBase
{
    private readonly IMediator _mediator;

    public WeatherController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("current")]
    public async Task<IActionResult> GetCurrent([FromQuery] string city)
    {
        if (string.IsNullOrWhiteSpace(city))
            return BadRequest(new { error = "City name is required." });

        var result = await _mediator.Send(new FetchWeatherCommand(city));
        return result is null
            ? NotFound(new { error = $"City '{city}' not found or weather data is unavailable." })
            : Ok(result);
    }

    [HttpGet("history")]
    public async Task<IActionResult> GetHistory([FromQuery] string? city = null)
    {
        var history = await _mediator.Send(new GetHistoryQuery(city));
        return Ok(history);
    }

    [HttpDelete("history/{id:int}")]
    public async Task<IActionResult> DeleteRecord(int id)
    {
        var deleted = await _mediator.Send(new DeleteWeatherRecordCommand(id));
        return deleted ? NoContent() : NotFound(new { error = $"Record {id} not found." });
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var stats = await _mediator.Send(new GetStatsQuery());
        return stats is null
            ? Ok(new { message = "No data available yet. Search for some cities first!" })
            : Ok(stats);
    }
}
