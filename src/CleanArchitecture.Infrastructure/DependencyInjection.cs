using CleanArchitecture.Application.Abstractions.Cache;
using CleanArchitecture.Application.Abstractions.Messaging;
using CleanArchitecture.Application.Abstractions.MultiTenancy;
using CleanArchitecture.Domain.Abstractions;
using CleanArchitecture.Domain.Repositories;
using CleanArchitecture.Infrastructure.Cache;
using CleanArchitecture.Infrastructure.Messaging;
using CleanArchitecture.Infrastructure.Messaging.Consumers;
using CleanArchitecture.Infrastructure.Messaging.Sagas;
using CleanArchitecture.Infrastructure.MultiTenancy;
using CleanArchitecture.Infrastructure.Persistence;
using CleanArchitecture.Infrastructure.Repositories;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace CleanArchitecture.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // EF Core
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("SqlServer")));

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());

        // Repositories
        services.AddScoped<IProductRepository, ProductRepository>();

        // Multi-Tenancy
        services.AddHttpContextAccessor();
        services.AddScoped<ITenantService, TenantService>();

        // Redis Cache
        services.AddSingleton<IConnectionMultiplexer>(_ =>
            ConnectionMultiplexer.Connect(configuration.GetConnectionString("Redis")!));
        services.AddScoped<ICacheService, RedisCacheService>();

        // MassTransit + RabbitMQ + Saga
        services.AddMassTransit(x =>
        {
            x.AddConsumer<ProductCreatedConsumer>();

            x.AddSagaStateMachine<OrderStateMachine, OrderState>()
                .InMemoryRepository();

            x.UsingRabbitMq((ctx, cfg) =>
            {
                cfg.Host(configuration.GetConnectionString("RabbitMQ"));

                cfg.ReceiveEndpoint("product-created", e =>
                    e.ConfigureConsumer<ProductCreatedConsumer>(ctx));

                cfg.ReceiveEndpoint("order-saga", e =>
                    e.ConfigureSaga<OrderState>(ctx));
            });
        });

        services.AddScoped<IEventBus, EventBus>();

        return services;
    }
}
