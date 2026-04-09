using SymfoniaApplication.Domain.Entities;

namespace SymfoniaApplication.Domain.Interfaces;

public interface IWeatherRepository
{
    Task AddAsync(WeatherRecord record);
    Task<IEnumerable<WeatherRecord>> GetAllAsync(string? cityFilter = null);
    Task<WeatherRecord?> GetByIdAsync(int id);
    Task DeleteAsync(WeatherRecord record);
    Task<IEnumerable<WeatherRecord>> GetAllForStatsAsync();
    Task SaveChangesAsync();
}
