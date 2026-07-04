using FitnessApp.Shared.Caching;
using FitnessApp.Shared.Cqrs;
using FitnessApp.Shared.Messaging;

namespace FitnessApp.FitnessCalculation.Api.Features.TemplateCommand;

public static class CreateTemplateCommand
{
    public sealed record Command(string Name) : ICommand<Response>;

    public sealed record Response(Guid Id, string Service, string Message);

    public sealed record TemplateCommandRequestedEvent(Guid EventId, DateTimeOffset OccurredAtUtc, Guid Id, string Name) : IIntegrationEvent;

    public sealed class Handler(ICacheService cache, IMessageBus messageBus) : ICommandHandler<Command, Response>
    {
        public async Task<Response> HandleAsync(Command command, CancellationToken cancellationToken = default)
        {
            var id = Guid.NewGuid();
            var response = new Response(id, "Fitness Calculation Engine", $"Template command accepted for '{command.Name}'.");

            await cache.SetAsync($"fitness-calculations:template:{id}", response, TimeSpan.FromMinutes(5), cancellationToken);
            await messageBus.PublishAsync(new TemplateCommandRequestedEvent(Guid.NewGuid(), DateTimeOffset.UtcNow, id, command.Name), cancellationToken);

            return response;
        }
    }

    public static IEndpointRouteBuilder MapCreateTemplateCommandEndpoint(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/fitness-calculations/template-command", async (Command command, Handler handler, CancellationToken cancellationToken) =>
        {
            var response = await handler.HandleAsync(command, cancellationToken);
            return Results.Accepted($"/api/fitness-calculations/template-command/{response.Id}", response);
        })
            .WithName("CreateFitnessCalculationTemplateCommand")
            .WithTags("Template Commands");

        return endpoints;
    }
}
