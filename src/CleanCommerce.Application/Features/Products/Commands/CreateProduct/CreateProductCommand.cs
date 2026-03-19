using MediatR;

namespace CleanCommerce.Application.Features.Products.Commands.CreateProduct;

public record CreateProductCommand(
    string Name,
    string Description,
    decimal Price,
    int Stock,
    string Category) : IRequest<Guid>;
