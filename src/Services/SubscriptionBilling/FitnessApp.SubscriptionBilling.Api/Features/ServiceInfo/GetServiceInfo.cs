using FitnessApp.Shared.Cqrs;

namespace FitnessApp.SubscriptionBilling.Api.Features.ServiceInfo;

public static class GetServiceInfo
{
    public sealed record Query : IQuery<Response>;

    public sealed record Response(string Name, string RoutePrefix, string Architecture, string[] PlannedCapabilities);

    public sealed class Handler : IQueryHandler<Query, Response>
    {
        public Task<Response> HandleAsync(Query query, CancellationToken cancellationToken = default)
        {
            var response = new Response(
                "Subscription & Billing Service",
                "/api/subscriptions",
                "ASP.NET Core 8 Web API, CQRS, vertical slices, microservice-ready",
                ["Commands", "Queries", "SQL Server persistence", "Cache port", "RabbitMQ message bus port"]);

            return Task.FromResult(response);
        }
    }

    public static IEndpointRouteBuilder MapGetServiceInfoEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/subscriptions/service-info", async (Handler handler, CancellationToken cancellationToken) =>
            Results.Ok(await handler.HandleAsync(new Query(), cancellationToken)))
            .WithName("GetSubscriptionBillingServiceInfo")
            .WithTags("Service Info");

        return endpoints;
    }
}
