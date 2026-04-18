using CleanArchitecture.Domain.Abstractions;

namespace CleanArchitecture.Domain.Entities;

public sealed record ProductCreatedDomainEvent(Guid ProductId, string ProductName) : DomainEvent;
