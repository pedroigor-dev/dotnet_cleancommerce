using CleanCommerce.Application.Common.Exceptions;
using CleanCommerce.Application.DTOs.Product;
using CleanCommerce.Domain.Interfaces;
using MediatR;

namespace CleanCommerce.Application.Features.Products.Queries.GetProductById;

public class GetProductByIdQueryHandler(
    IProductRepository productRepository,
    ICacheService cache) : IRequestHandler<GetProductByIdQuery, ProductDto>
{
    public async Task<ProductDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = $"products:{request.Id}";

        var cached = await cache.GetAsync<ProductDto>(cacheKey, cancellationToken);
        if (cached is not null)
            return cached;

        var product = await productRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Product), request.Id);

        var dto = new ProductDto(
            product.Id, product.Name, product.Description, product.Price,
            product.Stock, product.Category, product.IsActive, product.CreatedAt);

        await cache.SetAsync(cacheKey, dto, TimeSpan.FromMinutes(5), cancellationToken);

        return dto;
    }
}
