using MediatR;
using SymfoniaApplication.Application.DTOs;

namespace SymfoniaApplication.Application.Queries.GetHistory;

public record GetHistoryQuery(string? CityFilter) : IRequest<IEnumerable<WeatherResponseDto>>;
