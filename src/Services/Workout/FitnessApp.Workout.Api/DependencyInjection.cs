using FitnessApp.Workout.Api.Features.ServiceInfo;
using FitnessApp.Workout.Api.Features.TemplateCommand;

namespace FitnessApp.Workout.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddWorkoutModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<GetServiceInfo.Handler>();
        services.AddScoped<CreateTemplateCommand.Handler>();

        return services;
    }
}
