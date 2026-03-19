using CleanCommerce.Application.Common.Exceptions;
using CleanCommerce.Domain.Entities;
using CleanCommerce.Domain.Interfaces;
using MediatR;

namespace CleanCommerce.Application.Features.Cart.Commands.AddToCart;

public class AddToCartCommandHandler(
    ICartRepository cartRepository,
    IProductRepository productRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<AddToCartCommand>
{
    public async Task Handle(AddToCartCommand request, CancellationToken cancellationToken)
    {
        var product = await productRepository.GetByIdAsync(request.ProductId, cancellationToken)
            ?? throw new NotFoundException(nameof(Product), request.ProductId);

        if (!product.IsActive || product.Stock < request.Quantity)
            throw new InvalidOperationException("Product is unavailable or has insufficient stock.");

        var existingItem = await cartRepository.GetByUserAndProductAsync(
            request.UserId, request.ProductId, cancellationToken);

        if (existingItem is not null)
        {
            existingItem.UpdateQuantity(existingItem.Quantity + request.Quantity);
            cartRepository.Update(existingItem);
        }
        else
        {
            var cartItem = CartItem.Create(request.UserId, request.ProductId, request.Quantity);
            await cartRepository.AddAsync(cartItem, cancellationToken);
        }

        await unitOfWork.CommitAsync(cancellationToken);
    }
}
