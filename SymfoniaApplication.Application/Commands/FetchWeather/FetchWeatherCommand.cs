using MediatR;
using SymfoniaApplication.Application.DTOs;

namespace SymfoniaApplication.Application.Commands.FetchWeather;

public record FetchWeatherCommand(string City) : IRequest<WeatherResponseDto?>;
