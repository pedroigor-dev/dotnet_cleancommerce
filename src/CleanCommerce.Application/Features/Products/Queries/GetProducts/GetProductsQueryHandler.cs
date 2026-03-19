using CleanCommerce.Application.DTOs.Product;
using CleanCommerce.Domain.Interfaces;
using MediatR;

namespace CleanCommerce.Application.Features.Products.Queries.GetProducts;

public class GetProductsQueryHandler(
    IProductRepository productRepository,
    ICacheService cache) : IRequestHandler<GetProductsQuery, IEnumerable<ProductDto>>
{
    public async Task<IEnumerable<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = $"products:list:{request.Category ?? "all"}";

        var cached = await cache.GetAsync<IEnumerable<ProductDto>>(cacheKey, cancellationToken);
        if (cached is not null)
            return cached;

        var products = string.IsNullOrWhiteSpace(request.Category)
            ? await productRepository.GetActivesAsync(cancellationToken)
            : await productRepository.GetByCategoryAsync(request.Category, cancellationToken);

        var result = products.Select(p => new ProductDto(
            p.Id, p.Name, p.Description, p.Price, p.Stock, p.Category, p.IsActive, p.CreatedAt));

        await cache.SetAsync(cacheKey, result, TimeSpan.FromMinutes(5), cancellationToken);

        return result;
    }
}
