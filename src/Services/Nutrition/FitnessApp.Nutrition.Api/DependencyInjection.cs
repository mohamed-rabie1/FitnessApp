using FitnessApp.Nutrition.Api.Features.ServiceInfo;
using FitnessApp.Nutrition.Api.Features.TemplateCommand;

namespace FitnessApp.Nutrition.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddNutritionModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<GetServiceInfo.Handler>();
        services.AddScoped<CreateTemplateCommand.Handler>();

        return services;
    }
}
