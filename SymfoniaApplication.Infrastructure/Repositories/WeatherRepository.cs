using Microsoft.EntityFrameworkCore;
using SymfoniaApplication.Domain.Entities;
using SymfoniaApplication.Domain.Interfaces;
using SymfoniaApplication.Infrastructure.Data;

namespace SymfoniaApplication.Infrastructure.Repositories;

public class WeatherRepository : IWeatherRepository
{
    private readonly WeatherDbContext _dbContext;

    public WeatherRepository(WeatherDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(WeatherRecord record) =>
        await _dbContext.WeatherRecords.AddAsync(record);

    public async Task<IEnumerable<WeatherRecord>> GetAllAsync(string? cityFilter = null)
    {
        var query = _dbContext.WeatherRecords.AsQueryable();

        if (!string.IsNullOrWhiteSpace(cityFilter))
            query = query.Where(r => r.City.ToLower().Contains(cityFilter.ToLower()));

        return await query.OrderByDescending(r => r.FetchedAt).ToListAsync();
    }

    public async Task<WeatherRecord?> GetByIdAsync(int id) =>
        await _dbContext.WeatherRecords.FindAsync(id);

    public Task DeleteAsync(WeatherRecord record)
    {
        _dbContext.WeatherRecords.Remove(record);
        return Task.CompletedTask;
    }

    public async Task<IEnumerable<WeatherRecord>> GetAllForStatsAsync() =>
        await _dbContext.WeatherRecords.ToListAsync();

    public async Task SaveChangesAsync() =>
        await _dbContext.SaveChangesAsync();
}
