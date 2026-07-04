using FitnessApp.Shared.Cqrs;

namespace FitnessApp.Authentication.Api.Features.ServiceInfo;

public static class GetServiceInfo
{
    public sealed record Query : IQuery<Response>;

    public sealed record Response(string Name, string RoutePrefix, string Architecture, string[] PlannedCapabilities);

    public sealed class Handler : IQueryHandler<Query, Response>
    {
        public Task<Response> HandleAsync(Query query, CancellationToken cancellationToken = default)
        {
            var response = new Response(
                "Authentication Service",
                "/api/authentication",
                "ASP.NET Core 8 Web API, CQRS, vertical slices, microservice-ready",
                ["Commands", "Queries", "SQL Server persistence", "Cache port", "RabbitMQ message bus port"]);

            return Task.FromResult(response);
        }
    }

    public static IEndpointRouteBuilder MapGetServiceInfoEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/authentication/service-info", async (Handler handler, CancellationToken cancellationToken) =>
            Results.Ok(await handler.HandleAsync(new Query(), cancellationToken)))
            .WithName("GetAuthenticationServiceInfo")
            .WithTags("Service Info");

        return endpoints;
    }
}
