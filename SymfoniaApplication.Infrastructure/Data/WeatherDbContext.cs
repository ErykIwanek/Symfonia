using Microsoft.EntityFrameworkCore;
using SymfoniaApplication.Domain.Entities;

namespace SymfoniaApplication.Infrastructure.Data;

public class WeatherDbContext : DbContext
{
    public WeatherDbContext(DbContextOptions<WeatherDbContext> options) : base(options) { }

    public DbSet<WeatherRecord> WeatherRecords => Set<WeatherRecord>();
}
