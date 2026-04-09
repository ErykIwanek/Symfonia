using MediatR;
using SymfoniaApplication.Domain.Interfaces;

namespace SymfoniaApplication.Application.Commands.DeleteWeatherRecord;

public class DeleteWeatherRecordCommandHandler : IRequestHandler<DeleteWeatherRecordCommand, bool>
{
    private readonly IWeatherRepository _repository;

    public DeleteWeatherRecordCommandHandler(IWeatherRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteWeatherRecordCommand request, CancellationToken cancellationToken)
    {
        var record = await _repository.GetByIdAsync(request.Id);
        if (record is null)
            return false;

        await _repository.DeleteAsync(record);
        await _repository.SaveChangesAsync();
        return true;
    }
}
