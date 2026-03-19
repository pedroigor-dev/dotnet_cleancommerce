using CleanCommerce.Application.Common.Exceptions;
using CleanCommerce.Domain.Interfaces;
using MediatR;

namespace CleanCommerce.Application.Features.Products.Commands.UpdateProduct;

public class UpdateProductCommandHandler(
    IProductRepository productRepository,
    IUnitOfWork unitOfWork,
    ICacheService cache) : IRequestHandler<UpdateProductCommand>
{
    public async Task Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await productRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Product), request.Id);

        product.Update(request.Name, request.Description, request.Price, request.Stock, request.Category);

        productRepository.Update(product);
        await unitOfWork.CommitAsync(cancellationToken);

        await cache.RemoveAsync($"products:{request.Id}", cancellationToken);
        await cache.RemoveByPrefixAsync("products:list", cancellationToken);
    }
}
