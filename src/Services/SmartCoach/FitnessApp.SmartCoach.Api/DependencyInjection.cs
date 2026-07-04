using FitnessApp.SmartCoach.Api.Features.ServiceInfo;
using FitnessApp.SmartCoach.Api.Features.TemplateCommand;

namespace FitnessApp.SmartCoach.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddSmartCoachModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<GetServiceInfo.Handler>();
        services.AddScoped<CreateTemplateCommand.Handler>();

        return services;
    }
}
