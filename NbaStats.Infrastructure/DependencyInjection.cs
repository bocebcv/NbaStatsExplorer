using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NbaStats.Application.Abstractions;
using NbaStats.Infrastructure.ApiSports;
using NbaStats.Infrastructure.Data;
using NbaStats.Infrastructure.Sync;
using NbaStats.Infrastructure.Services;
using Microsoft.Extensions.AI;
using NbaStats.Infrastructure.Chat;
using OllamaSharp;

namespace NbaStats.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
        services.AddMemoryCache();
        services.AddScoped<IDataSyncService, DataSyncService>();
        services.AddScoped<IPlayerService, PlayerService>();
        services.AddScoped<ITeamService, TeamService>();


        // Local language model through Ollama; UseFunctionInvocation runs the tools the model asks for.
        services.AddChatClient(serviceProvider =>
        {
            var settings = serviceProvider.GetRequiredService<IOptions<OllamaSettings>>().Value;
            return new OllamaApiClient(new Uri(settings.BaseUrl), settings.Model);
        })
            .UseFunctionInvocation();

        services.AddScoped<IChatService, ChatService>();

        services.AddHttpClient<INbaApiClient, ApiSportsClient>((serviceProvider, client) =>
        {
            var settings = serviceProvider.GetRequiredService<IOptions<ApiSportsSettings>>().Value;

            client.BaseAddress = new Uri(settings.BaseUrl);
            client.DefaultRequestHeaders.Add("x-apisports-key", settings.ApiKey);
        })
            .AddStandardResilienceHandler(options =>
            {
                options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(30);
                options.TotalRequestTimeout.Timeout = TimeSpan.FromMinutes(2);
                options.CircuitBreaker.SamplingDuration = TimeSpan.FromSeconds(60);
            });

        return services;
    }
}