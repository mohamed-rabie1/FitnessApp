using FitnessApp.Shared.Caching;
using FitnessApp.Shared.Messaging;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessApp.Shared.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddFitnessAppBuildingBlocks(this IServiceCollection services)
    {
        services.AddSingleton<ICacheService, InMemoryCacheService>();
        services.AddSingleton<IMessageBus, NoOpMessageBus>();

        return services;
    }
}
