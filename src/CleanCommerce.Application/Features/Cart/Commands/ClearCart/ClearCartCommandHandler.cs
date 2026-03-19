using CleanCommerce.Domain.Interfaces;
using MediatR;

namespace CleanCommerce.Application.Features.Cart.Commands.ClearCart;

public class ClearCartCommandHandler(
    ICartRepository cartRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<ClearCartCommand>
{
    public async Task Handle(ClearCartCommand request, CancellationToken cancellationToken)
    {
        await cartRepository.ClearCartAsync(request.UserId, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);
    }
}
