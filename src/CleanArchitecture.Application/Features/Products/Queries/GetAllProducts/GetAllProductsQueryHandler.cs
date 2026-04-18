using AutoMapper;
using CleanArchitecture.Application.Abstractions.Cache;
using CleanArchitecture.Application.Abstractions.Messaging;
using CleanArchitecture.Application.Features.Products.Dtos;
using CleanArchitecture.Domain.Abstractions;
using CleanArchitecture.Domain.Repositories;

namespace CleanArchitecture.Application.Features.Products.Queries.GetAllProducts;

internal sealed class GetAllProductsQueryHandler(
    IProductRepository productRepository,
    ICacheService cacheService,
    IMapper mapper) : IQueryHandler<GetAllProductsQuery, IEnumerable<ProductDto>>
{
    private const string CacheKey = "products:all";

    public async Task<Result<IEnumerable<ProductDto>>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        var cached = await cacheService.GetAsync<IEnumerable<ProductDto>>(CacheKey, cancellationToken);
        if (cached is not null)
            return Result.Success(cached);

        var products = await productRepository.GetAllAsync(cancellationToken);
        var dtos = mapper.Map<IEnumerable<ProductDto>>(products);

        await cacheService.SetAsync(CacheKey, dtos, TimeSpan.FromMinutes(5), cancellationToken);

        return Result.Success(dtos);
    }
}
