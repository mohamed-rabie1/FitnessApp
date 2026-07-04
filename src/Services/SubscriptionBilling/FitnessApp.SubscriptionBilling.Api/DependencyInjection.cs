using FitnessApp.SubscriptionBilling.Api.Features.ServiceInfo;
using FitnessApp.SubscriptionBilling.Api.Features.TemplateCommand;

namespace FitnessApp.SubscriptionBilling.Api;

public static class DependencyInjection
{
    public static IServiceCollection AddSubscriptionBillingModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<GetServiceInfo.Handler>();
        services.AddScoped<CreateTemplateCommand.Handler>();

        return services;
    }
}
