using MediatR;

namespace SymfoniaApplication.Application.Commands.DeleteWeatherRecord;

public record DeleteWeatherRecordCommand(int Id) : IRequest<bool>;
