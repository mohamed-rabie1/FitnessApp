using FitnessApp.Notification.Api.Features.ServiceInfo;
using FitnessApp.Notification.Api.Features.TemplateCommand;

namespace FitnessApp.Notification.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddNotificationModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<GetServiceInfo.Handler>();
        services.AddScoped<CreateTemplateCommand.Handler>();

        return services;
    }
}
