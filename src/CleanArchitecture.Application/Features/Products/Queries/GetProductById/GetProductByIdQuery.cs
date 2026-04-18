using CleanArchitecture.Application.Abstractions.Messaging;
using CleanArchitecture.Application.Features.Products.Dtos;

namespace CleanArchitecture.Application.Features.Products.Queries.GetProductById;

public sealed record GetProductByIdQuery(Guid Id) : IQuery<ProductDto>;
