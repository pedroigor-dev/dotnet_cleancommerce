using MediatR;

namespace CleanCommerce.Application.Features.Cart.Commands.RemoveFromCart;

public record RemoveFromCartCommand(Guid UserId, Guid CartItemId) : IRequest;
