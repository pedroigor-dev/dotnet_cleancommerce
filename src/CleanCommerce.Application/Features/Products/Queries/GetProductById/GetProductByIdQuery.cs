using CleanCommerce.Application.DTOs.Product;
using MediatR;

namespace CleanCommerce.Application.Features.Products.Queries.GetProductById;

public record GetProductByIdQuery(Guid Id) : IRequest<ProductDto>;
