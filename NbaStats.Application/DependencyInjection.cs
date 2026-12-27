using Microsoft.Extensions.DependencyInjection;
using NbaStats.Application.Abstractions;
using NbaStats.Application.Chat;
using NbaStats.Application.Services;

namespace NbaStats.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IComparisonService, ComparisonService>();
        services.AddScoped<NbaChatTools>();
        return services;
    }
}