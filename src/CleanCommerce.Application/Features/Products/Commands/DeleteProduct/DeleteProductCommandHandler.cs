using CleanCommerce.Application.Common.Exceptions;
using CleanCommerce.Domain.Interfaces;
using MediatR;

namespace CleanCommerce.Application.Features.Products.Commands.DeleteProduct;

public class DeleteProductCommandHandler(
    IProductRepository productRepository,
    IUnitOfWork unitOfWork,
    ICacheService cache) : IRequestHandler<DeleteProductCommand>
{
    public async Task Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await productRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.Product), request.Id);

        product.Deactivate();
        productRepository.Update(product);
        await unitOfWork.CommitAsync(cancellationToken);

        await cache.RemoveAsync($"products:{request.Id}", cancellationToken);
        await cache.RemoveByPrefixAsync("products:list", cancellationToken);
    }
}
