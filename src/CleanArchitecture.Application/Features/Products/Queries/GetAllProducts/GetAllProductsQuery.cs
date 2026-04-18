using CleanArchitecture.Application.Abstractions.Messaging;
using CleanArchitecture.Application.Features.Products.Dtos;

namespace CleanArchitecture.Application.Features.Products.Queries.GetAllProducts;

public sealed record GetAllProductsQuery : IQuery<IEnumerable<ProductDto>>;
