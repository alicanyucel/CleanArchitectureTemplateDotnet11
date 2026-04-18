using CleanArchitecture.Domain.Entities;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace CleanArchitecture.Infrastructure.Messaging.Consumers;

public sealed class ProductCreatedConsumer(ILogger<ProductCreatedConsumer> logger)
    : IConsumer<ProductCreatedDomainEvent>
{
    public Task Consume(ConsumeContext<ProductCreatedDomainEvent> context)
    {
        logger.LogInformation("Product created event received: {ProductId} - {ProductName}",
            context.Message.ProductId, context.Message.ProductName);

        // Buraya bildirim, e-posta, başka servis tetikleme vb. eklenebilir
        return Task.CompletedTask;
    }
}
