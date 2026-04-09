using MediatR;
using SymfoniaApplication.Application.DTOs;

namespace SymfoniaApplication.Application.Queries.GetStats;

public record GetStatsQuery : IRequest<WeatherStatsDto?>;
