using FitnessApp.ProgressTracking.Api.Features.ServiceInfo;
using FitnessApp.ProgressTracking.Api.Features.TemplateCommand;

namespace FitnessApp.ProgressTracking.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddProgressTrackingModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<GetServiceInfo.Handler>();
        services.AddScoped<CreateTemplateCommand.Handler>();

        return services;
    }
}
