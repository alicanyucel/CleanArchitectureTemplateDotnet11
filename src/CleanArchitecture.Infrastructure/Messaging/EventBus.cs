using CleanArchitecture.Application.Abstractions.Messaging;
using MassTransit;

namespace CleanArchitecture.Infrastructure.Messaging;

internal sealed class EventBus(IBus bus) : IEventBus
{
    public async Task PublishAsync<T>(T message, CancellationToken cancellationToken = default) where T : class
        => await bus.Publish(message, cancellationToken);
}
