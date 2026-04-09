using MediatR;
using SymfoniaApplication.Application.DTOs;
using SymfoniaApplication.Application.Extensions;
using SymfoniaApplication.Domain.Interfaces;

namespace SymfoniaApplication.Application.Queries.GetHistory;

public class GetHistoryQueryHandler : IRequestHandler<GetHistoryQuery, IEnumerable<WeatherResponseDto>>
{
    private readonly IWeatherRepository _repository;

    public GetHistoryQueryHandler(IWeatherRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<WeatherResponseDto>> Handle(GetHistoryQuery request, CancellationToken cancellationToken)
    {
        var records = await _repository.GetAllAsync(request.CityFilter);
        return records.Select(r => r.ToDto());
    }
}
