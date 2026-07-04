namespace FitnessApp.Shared.Messaging;

internal sealed class NoOpMessageBus : IMessageBus
{
    public Task PublishAsync<TEvent>(TEvent integrationEvent, CancellationToken cancellationToken = default)
        where TEvent : IIntegrationEvent
    {
        return Task.CompletedTask;
    }
}
