using FitnessApp.Authentication.Api.Features.ServiceInfo;
using FitnessApp.Authentication.Api.Features.TemplateCommand;

namespace FitnessApp.Authentication.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddAuthenticationModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<GetServiceInfo.Handler>();
        services.AddScoped<CreateTemplateCommand.Handler>();

        return services;
    }
}
