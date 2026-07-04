using FitnessApp.UserProfile.Api.Features.ServiceInfo;
using FitnessApp.UserProfile.Api.Features.TemplateCommand;

namespace FitnessApp.UserProfile.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddUserProfileModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<GetServiceInfo.Handler>();
        services.AddScoped<CreateTemplateCommand.Handler>();

        return services;
    }
}
