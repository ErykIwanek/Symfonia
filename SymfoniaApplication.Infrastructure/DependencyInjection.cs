using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SymfoniaApplication.Application.Interfaces;
using SymfoniaApplication.Domain.Interfaces;
using SymfoniaApplication.Infrastructure.Data;
using SymfoniaApplication.Infrastructure.Options;
using SymfoniaApplication.Infrastructure.Repositories;
using SymfoniaApplication.Infrastructure.Services;

namespace SymfoniaApplication.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<OpenMeteoOptions>(configuration.GetSection(OpenMeteoOptions.SectionName));

        services.AddDbContext<WeatherDbContext>(options =>
            options.UseInMemoryDatabase("WeatherDb"));

        services.AddScoped<IWeatherRepository, WeatherRepository>();

        services.AddHttpClient<IGeocodingService, GeocodingService>();
        services.AddHttpClient<IWeatherFetchService, WeatherFetchService>();

        return services;
    }
}
