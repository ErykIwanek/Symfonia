using MediatR;
using SymfoniaApplication.Application.DTOs;
using SymfoniaApplication.Application.Extensions;
using SymfoniaApplication.Domain.Interfaces;

namespace SymfoniaApplication.Application.Queries.GetStats;

public class GetStatsQueryHandler : IRequestHandler<GetStatsQuery, WeatherStatsDto?>
{
    private readonly IWeatherRepository _repository;

    public GetStatsQueryHandler(IWeatherRepository repository)
    {
        _repository = repository;
    }

    public async Task<WeatherStatsDto?> Handle(GetStatsQuery request, CancellationToken cancellationToken)
    {
        var records = (await _repository.GetAllForStatsAsync()).ToList();
        return records.Count == 0 ? null : records.ToStatsDto();
    }
}
