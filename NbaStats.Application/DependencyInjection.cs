using Microsoft.Extensions.DependencyInjection;
using NbaStats.Application.Abstractions;
using NbaStats.Application.Services;

namespace NbaStats.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IComparisonService, ComparisonService>();
        return services;
    }
}