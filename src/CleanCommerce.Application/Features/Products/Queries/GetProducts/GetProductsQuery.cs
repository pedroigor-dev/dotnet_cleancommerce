using CleanCommerce.Application.DTOs.Product;
using MediatR;

namespace CleanCommerce.Application.Features.Products.Queries.GetProducts;

public record GetProductsQuery(string? Category = null) : IRequest<IEnumerable<ProductDto>>;
