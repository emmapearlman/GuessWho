using GuessWho.Application;
using Microsoft.Extensions.DependencyInjection;

namespace GuessWho.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddGuessWhoInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IGameRepository, InMemoryGameRepository>();
        services.AddSingleton<IRandomIndexProvider, CryptoRandomIndexProvider>();
        services.AddSingleton<ICharacterSelector, RandomCharacterSelector>();
        services.AddScoped<GameApplicationService>();
        return services;
    }
}
