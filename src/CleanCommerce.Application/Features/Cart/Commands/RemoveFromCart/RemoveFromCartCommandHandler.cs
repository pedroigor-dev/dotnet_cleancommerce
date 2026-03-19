using CleanCommerce.Application.Common.Exceptions;
using CleanCommerce.Domain.Interfaces;
using MediatR;

namespace CleanCommerce.Application.Features.Cart.Commands.RemoveFromCart;

public class RemoveFromCartCommandHandler(
    ICartRepository cartRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<RemoveFromCartCommand>
{
    public async Task Handle(RemoveFromCartCommand request, CancellationToken cancellationToken)
    {
        var item = await cartRepository.GetByIdAsync(request.CartItemId, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.CartItem), request.CartItemId);

        if (item.UserId != request.UserId)
            throw new UnauthorizedAccessException("Access denied.");

        cartRepository.Remove(item);
        await unitOfWork.CommitAsync(cancellationToken);
    }
}
