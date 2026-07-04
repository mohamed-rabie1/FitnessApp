using FitnessApp.FitnessCalculation.Api.Features.ServiceInfo;
using FitnessApp.FitnessCalculation.Api.Features.TemplateCommand;

namespace FitnessApp.FitnessCalculation.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddFitnessCalculationModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<GetServiceInfo.Handler>();
        services.AddScoped<CreateTemplateCommand.Handler>();

        return services;
    }
}
